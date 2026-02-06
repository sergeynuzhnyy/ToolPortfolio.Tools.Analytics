using System.Diagnostics;
using System.Reflection;
using ClosedXML.Excel;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Attributes;
using ToolPortfolio.Contracts.Common;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.AsfToPortfolio.Models;

namespace ToolPortfolio.Tool.AsfToPortfolio.Common;

public partial class AsfToPortfolioRequestHandler : IRequestHandler<AsfToPortfolioRequest>
{
    private const string Prefix = "[ASF TO PORTFOLIO HANDLER]";
    private const string TemplateLog = "{Prefix} {Message}";
    
    private readonly IFileHelperService _fileHelperService;
    private readonly IExcelHelperService _excelHelperService;
    private readonly ILogger<AsfToPortfolioRequestHandler> _logger;
    
    private HashSet<string> _states = null!;
    private HashSet<string> _msa = null!;
    private HashSet<string> _documentLevels = null!;

    public AsfToPortfolioRequestHandler(
        IFileHelperService fileHelperService,
        IExcelHelperService excelHelperService,
        ILogger<AsfToPortfolioRequestHandler> logger)
    {
        _fileHelperService = fileHelperService;
        _excelHelperService = excelHelperService;
        _logger = logger;
    }

    private void Log(string message)
    {
        _logger.LogInformation(TemplateLog, Prefix, message);
    }
    
    public Task Handle(AsfToPortfolioRequest request, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => Run(request, cancellationToken), cancellationToken);
    }

    private async Task Run(AsfToPortfolioRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var sw = Stopwatch.StartNew();
        Log("Start");
        
        const string resourceName = "geomap.min.json.zip";
        
        if (request.AsfToolFile.FilePath.IsNullOrWhiteSpace()
            || request.ResultToolFolder.FolderPath.IsNullOrWhiteSpace())
        {
            throw new ArgumentException("ASF and result folder must be specified.");
        }

        _states = [];
        _msa = [];
        _documentLevels = [];
        var dateReport = request.DateReport ?? DateTime.Now;
        Dictionary<string, LoanAsf> loansAsf;
        Dictionary<string, LoanSup> loansSup;
        Dictionary<string, LoanValuation> loansValuation = [];
        HashSet<string> providers;

        Log("Open File ASF Tape");
        request.ProgressStatus?.Report("Open ASF Tape...");
        using (XLWorkbook wbAsfSupBp = _excelHelperService.OpenFile(
                   request.AsfToolFile.FilePath!,
                   request.AsfToolFile.HasPassword ? request.AsfToolFile.Password : null))
        {
            request.ProgressStatus?.Report("Loading ASF Loans...");
            loansAsf = _excelHelperService.GetData<LoanAsf>(wbAsfSupBp).ToDictionary(l => l.LoanId);
            Log($"ASF Loans loaded: {loansAsf.Count}");

            request.ProgressStatus?.Report("Loading SUP Loans...");
            loansSup = _excelHelperService.GetData<LoanSup>(wbAsfSupBp).ToDictionary(l => l.LoanId);
            Log($"Sup Loans loaded: {loansSup.Count}");
        }
        
        providers = loansAsf.Select(loan => loan.Value.TprProvider)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (!request.MaxwellToolFile.FilePath.IsNullOrWhiteSpace()
            && providers.Contains(Providers.Maxwell))
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Maxwell Tape");
            request.ProgressStatus?.Report("Open Maxwell Tape...");
            using XLWorkbook wbMaxwell = _excelHelperService.OpenFile(
                request.MaxwellToolFile.FilePath!,
                request.MaxwellToolFile.HasPassword ? request.MaxwellToolFile.Password : null);
            request.ProgressStatus?.Report("Loading Maxwell Valuation Loans...");
            var loans = _excelHelperService.GetData<LoanValuation>(wbMaxwell).ToDictionary(l => l.LoanId);
            Log($"Maxwell valuation loans loaded: {loans.Count}");

            foreach (var loan in loans)
            {
                loansValuation.TryAdd(loan.Key, loan.Value);
            }
        }
        
        if (!request.MissionToolFile.FilePath.IsNullOrWhiteSpace()
            && providers.Contains(Providers.Mission))
        {
            cancellationToken.ThrowIfCancellationRequested();
        
            Log("Open Mission Tape");
            request.ProgressStatus?.Report("Open Mission Tape...");
            using XLWorkbook wbMission = _excelHelperService.OpenFile(
                request.MissionToolFile.FilePath!,
                request.MissionToolFile.HasPassword ? request.MissionToolFile.Password : null);
            request.ProgressStatus?.Report("Loading Mission Valuation Loans...");
            var loans = _excelHelperService.GetData<LoanValuation>(wbMission).ToDictionary(l => l.LoanId);
            Log($"Mission valuation loans loaded: {loans.Count}");

            foreach (var loan in loans)
            {
                loansValuation.TryAdd(loan.Key, loan.Value);
            }
        }
        
        if (!request.OpusToolFile.FilePath.IsNullOrWhiteSpace()
            && providers.Contains(Providers.Opus))
        {
            cancellationToken.ThrowIfCancellationRequested();
        
            Log("Open Opus Tape");
            request.ProgressStatus?.Report("Open Opus Tape...");
            using XLWorkbook wbOpus = _excelHelperService.OpenFile(
                request.OpusToolFile.FilePath!,
                request.OpusToolFile.HasPassword ? request.OpusToolFile.Password : null);
            request.ProgressStatus?.Report("Loading Opus Valuation Loans...");
            var loans = _excelHelperService.GetData<LoanValuation>(wbOpus).ToDictionary(l => l.LoanId);
            Log($"Opus valuation loans loaded: {loans.Count}");

            foreach (var loan in loans)
            {
                loansValuation.TryAdd(loan.Key, loan.Value);
            }
        }
        
        if (!request.ClarifiiToolFile.FilePath.IsNullOrWhiteSpace()
            && providers.Contains(Providers.Clarifii))
        {
            cancellationToken.ThrowIfCancellationRequested();
        
            Log("Open Clarifii Tape");
            request.ProgressStatus?.Report("Open Clarifii Tape...");
            using XLWorkbook wbClarifii = _excelHelperService.OpenFile(
                request.ClarifiiToolFile.FilePath!,
                request.ClarifiiToolFile.HasPassword ? request.ClarifiiToolFile.Password : null);
            request.ProgressStatus?.Report("Loading Clarifii Valuation Loans...");
            var loans = _excelHelperService.GetData<LoanClarifiiValuation>(wbClarifii).ToDictionary(l => l.LoanId);
            Log($"Clarifii valuation loans loaded: {loans.Count}");

            foreach (var loan in loans)
            {
                loansValuation.TryAdd(loan.Key, new LoanValuation
                {
                    LoanId = loan.Value.LoanId, 
                    ValueForLtv = loan.Value.ValueForLtv
                });
            }
        }
        
        Log("Open and loading Geomap data");
        request.ProgressStatus?.Report("Open and loading Geomap data...");
        byte[] bytesGeomap;
        if (request.GeomapToolFile.FilePath.IsNullOrWhiteSpace())
        {
            var assembly = Assembly.GetExecutingAssembly();
            var fileBytes = await _fileHelperService.GetEmbeddedResourceAsync(assembly, resourceName, cancellationToken)
                .ConfigureAwait(false);
            bytesGeomap = await _fileHelperService.UnzipOneFileAsync(fileBytes, cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            bytesGeomap = await _fileHelperService.OpenFileAsync(request.GeomapToolFile.FilePath!, cancellationToken)
                .ConfigureAwait(false);
        }
        
        var geomapHashSet = Geomap
            .GetLocations(bytesGeomap)
            .Distinct()
            .ToHashSet();
        Log($"Geomap data: {geomapHashSet.Count}");

        Log("Merging Loans");
        request.ProgressStatus?.Report("Merging Loans...");
        HashSet<LoanPortfolio> loansPortfolio = loansAsf
            .Select(loanAsf =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                return new LoanPortfolio(request.IsOriginalLoanAmount, loanAsf.Value, loansSup[loanAsf.Key],
                    geomapHashSet, loansValuation.GetValueOrDefault(loanAsf.Key));
            })
            .ToHashSet();
        Log($"Loans merged: {loansPortfolio.Count}");

        _states = loansPortfolio.Select(loan => loan.State).Distinct().ToHashSet();
        _msa = loansPortfolio.Select(loan => loan.Msa).Distinct().ToHashSet();
        _documentLevels = loansPortfolio.Select(loan => loan.DocumentLevel).Distinct().ToHashSet();

        Log("Generate tables");
        request.ProgressStatus?.Report("Generate tables...");
        var tables = GetSelectors().Select(selector =>
        {
            cancellationToken.ThrowIfCancellationRequested();
        
            return GetTable(loansPortfolio, selector);
        }).ToArray();

        Log("Create Workbook");
        request.ProgressStatus?.Report("Create Workbook...");
        CreateNewWorkbook(
            loansPortfolio,
            tables,
            request.ResultToolFolder.FolderPath!,
            request.IsOriginalLoanAmount,
            dateReport,
            cancellationToken);
        
        sw.Stop();
        Log($"Done in {sw.Elapsed.TotalSeconds:F1} seconds");
    }

    private void CreateNewWorkbook(
        HashSet<LoanPortfolio> loansPortfolio, 
        Table[] tables,
        string pathToResultFolder, 
        bool isOriginalLoanAmount, 
        DateTime dateReport,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var worksheetName = $"ASF_Portfolio_{(isOriginalLoanAmount ? "ola" : "cla")}";
        var excelName = $"{worksheetName}-{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        var pathToExcel = Path.Combine(pathToResultFolder, excelName);
        
        using XLWorkbook wb = new();
        var ws = wb.AddWorksheet(worksheetName);

        var row = 1;
        var columnStartData = 1;

        ws.Cell(row++, columnStartData).SetValue(dateReport.ToString("MM/dd/yyyy"));

        _excelHelperService.InsertData(ws, [GetTotal(loansPortfolio)], new InsertDataConfig
        {
            Options = TableOptions.WithHeaders | TableOptions.WithStyles | TableOptions.WithFormats,
            Row = ++row,
            Column = columnStartData + 1
        });

        row += 3;

        foreach (var table in tables)
        {
            cancellationToken.ThrowIfCancellationRequested();
        
            _excelHelperService.InsertData(ws, table.Items.ToArray(), new InsertDataConfig
            {
                Options = TableOptions.WithHeaders | TableOptions.WithStyles | TableOptions.WithFormats,
                Row = row,
                Column = columnStartData
            });

            ws.Cell(row, columnStartData).SetValue(table.BucketColumnName);

            row += table.Items.Count + 2;
        }

        cancellationToken.ThrowIfCancellationRequested();
        
        wb.SaveAs(pathToExcel);
        
        _excelHelperService.ToPdf(pathToExcel, $"{pathToExcel}.pdf", worksheetName);
    }

    private TotalPortfolio GetTotal(HashSet<LoanPortfolio> loansPortfolio)
    {
        var total = new TotalPortfolio();
        var temp = new Bucket("Total", loansPortfolio.ToArray());

        total.Name = "Grand Total";
        total.TotalUnpaidBalance = temp.Amount;
        total.Count = temp.Count;
        total.AvBalance = temp.AvBalance;
        total.WaFico = temp.WaFico;
        total.WaDti = temp.WaDti;
        total.WaLtv = temp.WaLtv;
        total.WaCltv = temp.WaCltv;
        total.Gwac = temp.Gwac;
        total.Wala = temp.Wala;

        temp = new Bucket("Total 1st Lien", loansPortfolio.Where(loan => loan.LienPosition == 1).ToArray());
        total.GwacFirstLien = temp.Gwac;

        return total;
    }

    private static Table GetTable(HashSet<LoanPortfolio> loans, Selector selector)
    {
        var loansTotal = new List<LoanPortfolio>();

        var table = new Table
        {
            BucketColumnName = selector.ColumnName,
            Items = []
        };

        var selectors = selector.Predicates
            .Select(item => (item.Key, loans.Where(item.Value)))
            .ToArray();

        foreach ((string Name, IEnumerable<LoanPortfolio> Loans) item in selectors)
        {
            if (!item.Loans.Any())
            {
                continue;
            }

            loansTotal.AddRange(item.Loans);
            table.Items.Add(new Bucket(
                item.Name,
                item.Loans));
        }

        if (selector.SortByBalance)
        {
            table.Items.Sort((item1, item2) => item2.Amount.CompareTo(item1.Amount));
        }

        if (selector.Aggregation == AggregationType.Top10WithIncludeOther)
        {
            var top10 = table.Items.Take(10).ToArray();
            var other = table.Items.Skip(10).ToArray();
            if (other.Length != 0)
            {
                var otherModel = new Bucket("Other", selectors
                    .Where(s => !top10.Any(b => b.BucketName.EqualsIgnoreCase(s.Key)))
                    .SelectMany(s => s.Item2));
                table.Items.Clear();
                table.Items.AddRange(top10);
                table.Items.Add(otherModel);
            }
        }

        var totalModel = new Bucket(
            "Grand Total",
            loansTotal.ToHashSet().ToArray());
        table.Items.Add(totalModel);

        table.Items.ForEach(item => { item.UpdatePercent(totalModel.Amount); });

        return table;
    }
}