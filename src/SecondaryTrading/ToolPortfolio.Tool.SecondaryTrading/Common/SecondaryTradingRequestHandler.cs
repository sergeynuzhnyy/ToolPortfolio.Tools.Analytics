using System.Diagnostics;
using System.Reflection;
using ClosedXML.Excel;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Attributes;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Shared.Comparers;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.SecondaryTrading.Models;

namespace ToolPortfolio.Tool.SecondaryTrading.Common;

public class SecondaryTradingRequestHandler : IRequestHandler<SecondaryTradingRequest>
{
    private const string Prefix = "[SECONDARY TRADING HANDLER]";
    private const string TemplateLog = "{Prefix} {Message}";

    private readonly IExcelHelperService _excelHelperService;
    private readonly ILogger<SecondaryTradingRequestHandler> _logger;

    public SecondaryTradingRequestHandler(
        IExcelHelperService excelHelperService,
        ILogger<SecondaryTradingRequestHandler> logger)
    {
        _excelHelperService = excelHelperService;
        _logger = logger;
    }

    private void Log(string message)
    {
        _logger.LogInformation(TemplateLog, Prefix, message);
    }

    public Task Handle(SecondaryTradingRequest request, CancellationToken cancellationToken)
    {
        return Task.Run(() => Run(request, cancellationToken), cancellationToken);
    }

    private void Run(SecondaryTradingRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sw = Stopwatch.StartNew();
        Log("Start");

        if (request.FilesToolFolder.FolderPath.IsNullOrWhiteSpace()
            || request.ResultToolFolder.FolderPath.IsNullOrWhiteSpace())
        {
            throw new ArgumentException("Files and result folder must be specified.");
        }

        Log("Load files");
        request.ProgressStatus?.Report("Loading files...");
        var tradings = LoadTradings(request, cancellationToken);
        Log($"Data loaded: {tradings.Count}");

        Log("Prepare data");
        request.ProgressStatus?.Report("Removing duplicate items...");
        tradings = tradings.Distinct(new ReflectionEqualityComparer<TradingDataTable>()).ToList();

        request.ProgressStatus?.Report("Get 'YIELD' items...");
        var yieldTradings =
            tradings.Where(t =>
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    return t.PxSprYld!.EqualsIgnoreCase("YIELD");
                })
                .Where(t => !t.Deal.IsNullOrWhiteSpace())
                .GroupBy(t => new { t.Date, t.Deal, t.PxSprYld })
                .Select(g => g.MaxBy(t => t.Value))
                .OfType<TradingDataTable>()
                .Select(t => new TradingDataTable(t)
                {
                    Quote = t.Value.ToString(),
                    Flag = true
                })
                .ToList();


        request.ProgressStatus?.Report("Get not 'YIELD' items...");
        var notYieldTradings = tradings
            .Where(t =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return !t.PxSprYld!.EqualsIgnoreCase("YIELD");
            })
            .ToList();


        request.ProgressStatus?.Report("Join 'YIELD' and not 'YIELD' items...");
        yieldTradings = yieldTradings.Join(
                notYieldTradings.Where(nyt => !nyt.Deal.IsNullOrWhiteSpace()),
                yt => new { yt.Date, yt.Deal },
                nyt => new { nyt.Date, nyt.Deal },
                (yt, nyt) => new TradingDataTable(nyt)
                {
                    Flag = yt.Flag,
                    PxSprYld = yt.PxSprYld,
                    Value = yt.Value,
                    Quote = yt.Quote
                })
            .Where(t =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return !typeof(TradingDataTable)
                    .GetProperties()
                    .Where(p => p.GetCustomAttribute<ToolIgnoreAttribute>() is null)
                    .Any(p => p.GetValue(t) is null);
            })
            .Distinct(new ReflectionEqualityComparer<TradingDataTable>())
            .ToList();


        request.ProgressStatus?.Report("Get Trading items...");
        var tradingsResult = tradings.Concat(yieldTradings)
            .Where(t =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return !(t.OFace == null && t.Type.EqualsIgnoreCase("OFFER") && !t.Flag);
            })
            .Select(t => new TradingResult(t))
            .Distinct(new ReflectionEqualityComparer<TradingResult>())
            .ToArray();
        Log($"Data prepared: {tradingsResult.Length}");

        Log("Create Workbook");
        request.ProgressStatus?.Report("Save Excel file...");
        using XLWorkbook wb = new();
        _excelHelperService.InsertData(wb, "Result", tradingsResult, null);

        cancellationToken.ThrowIfCancellationRequested();

        wb.SaveAs(Path.Combine(request.ResultToolFolder.FolderPath,
            $"SecondaryTrading-{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"));

        sw.Stop();
        Log($"Done in {sw.Elapsed.TotalSeconds:F1} seconds");
    }


    private List<TradingDataTable> LoadTradings(SecondaryTradingRequest request,
        CancellationToken cancellationToken = default)
    {
        var files = Directory.GetFiles(request.FilesToolFolder.FolderPath!, "*.xlsx", SearchOption.TopDirectoryOnly);

        var allFiles = files.Length;
        var current = 0;
        List<TradingDataTable> tradings = [];
        object gate = new();

        Parallel.ForEach(files, new ParallelOptions
        {
            MaxDegreeOfParallelism = 8,
            CancellationToken = cancellationToken
        }, file =>
        {
            XLWorkbook? wbTemp = null;
            try
            {
                wbTemp = new XLWorkbook(file);
                var tempTradings = _excelHelperService.GetData<TradingDataTable>(wbTemp)
                    .Where(t => t.Date is not null
                                && !string.IsNullOrWhiteSpace(t.PxSprYld)
                                && !t.SpeedCurve.EqualsIgnoreCase("PSA"))
                    .Select(t =>
                    {
                        t.Date = t.Date!.Value.Round(DateTimeRound.Minute,
                            DateTimeRoundType.Mathematical);
                        return t;
                    })
                    .ToArray();

                lock (gate)
                {
                    request.ProgressStatus?.Report($"Loaded file {++current}/{allFiles}");
                    tradings.AddRange(tempTradings);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{prefix} {message} {file}", Prefix, ex.Message, file);
                throw;
            }
            finally
            {
                wbTemp?.Dispose();
            }
        });

        return tradings;
    }
}