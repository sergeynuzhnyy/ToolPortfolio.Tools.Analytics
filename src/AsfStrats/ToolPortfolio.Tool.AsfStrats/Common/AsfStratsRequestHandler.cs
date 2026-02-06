using System.Diagnostics;
using ClosedXML.Excel;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Common;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.AsfStrats.Models;

namespace ToolPortfolio.Tool.AsfStrats.Common;

public partial class AsfStratsRequestHandler : IRequestHandler<AsfStratsRequest>
{
    private const string Prefix = "[ASF STRATS HANDLER]";
    private const string TemplateLog = "{Prefix} {Message}";

    private IExcelHelperService _excelHelperService;
    private ILogger<AsfStratsRequestHandler> _logger;

    private HashSet<Location> _locations = null!;
    private HashSet<decimal> _maximumIntRate = null!;
    private HashSet<decimal> _minimumIntRate = null!;

    public AsfStratsRequestHandler(
        IExcelHelperService excelHelperService1,
        ILogger<AsfStratsRequestHandler> logger)
    {
        _logger = logger;
        _excelHelperService = excelHelperService1;
    }

    private void Log(string message)
    {
        _logger.LogInformation(TemplateLog, Prefix, message);
    }

    public Task Handle(AsfStratsRequest request, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => Run(request, cancellationToken), cancellationToken);
    }

    private void Run(AsfStratsRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sw = Stopwatch.StartNew();
        Log("Start");

        if (request.AsfToolFile.FilePath.IsNullOrWhiteSpace()
            || request.ResultToolFolder.FolderPath.IsNullOrWhiteSpace())
        {
            throw new ArgumentException("ASF Tape and result folder must be specified together.");
        }

        _locations = [];
        _maximumIntRate = [];
        _minimumIntRate = [];
        Dictionary<string, LoanAsf> loansAsf;
        Dictionary<string, LoanSup> loansSup;
        Dictionary<string, LoanBp> loansBp;
        Dictionary<string, LoanMaxwellValuation> loansMaxwellValuation = [];
        Dictionary<string, LoanMissionValuation> loansMissionValuation = [];
        Dictionary<string, LoanOpusValuation> loansOpusValuation = [];
        Dictionary<string, LoanClarifiiValuation> loansClarifiiValuation = [];

        Log("Open File ASF Tape");
        request.ProgressStatus?.Report("Open File ASF Tape...");
        using (XLWorkbook wbAsfSupBp = _excelHelperService.OpenFile(
                   request.AsfToolFile.FilePath!,
                   request.AsfToolFile.HasPassword ? request.AsfToolFile.Password : null))
        {
            request.ProgressStatus?.Report("Loading ASF Loans...");
            loansAsf = _excelHelperService.GetData<LoanAsf>(wbAsfSupBp).ToDictionary(l => l.LoanId);
            Log($"ASF Loans loaded: {loansAsf.Count}");

            request.ProgressStatus?.Report("Loading Sup Loans...");
            loansSup = _excelHelperService.GetData<LoanSup>(wbAsfSupBp).ToDictionary(l => l.LoanId);
            Log($"SUP Loans loaded: {loansSup.Count}");

            request.ProgressStatus?.Report("Loading BP Loans...");
            loansBp = _excelHelperService.GetData<LoanBp>(wbAsfSupBp).ToDictionary(l => l.LoanId);
            Log($"BP Loans loaded: {loansBp.Count}");
        }

        Log("Check TPR Providers");
        request.ProgressStatus?.Report("Check TPR Providers...");
        var providersAsf = loansAsf.Values
            .Select(loan => loan.TprProvider)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var providersSup = loansSup.Values
            .Select(loan => loan.TprProvider)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var providersBp = loansSup.Values
            .Select(loan => loan.TprProvider)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var providers = providersAsf
            .Union(providersSup)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (!request.MaxwellToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Maxwell Tape");
            request.ProgressStatus?.Report("Open Maxwell Tape...");
            using XLWorkbook wbMaxwell = _excelHelperService.OpenFile(
                request.MaxwellToolFile.FilePath!,
                request.MaxwellToolFile.HasPassword ? request.MaxwellToolFile.Password : null);

            request.ProgressStatus?.Report("Loading Maxwell Valuation Loans...");
            loansMaxwellValuation =
                _excelHelperService.GetData<LoanMaxwellValuation>(wbMaxwell).ToDictionary(l => l.LoanId);
            Log($"Maxwell valuation loans loaded: {loansMaxwellValuation.Count}");
        }
        else
        {
            if (providers.Contains(Providers.Maxwell))
            {
                throw new ArgumentException(
                    "Maxwell Tape must be specified because there are loans in this provider's ASF Tape");
            }
        }

        if (!request.MissionToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Mission Tape");
            request.ProgressStatus?.Report("Open Mission Tape...");
            using XLWorkbook wbMission = _excelHelperService.OpenFile(
                request.MissionToolFile.FilePath!,
                request.MissionToolFile.HasPassword ? request.MissionToolFile.Password : null);

            request.ProgressStatus?.Report("Loading Mission Valuation Loans...");
            loansMissionValuation =
                _excelHelperService.GetData<LoanMissionValuation>(wbMission).ToDictionary(l => l.LoanId);
            Log($"Mission valuation loans loaded: {loansMissionValuation.Count}");
        }
        else
        {
            if (providers.Contains(Providers.Mission))
            {
                throw new ArgumentException(
                    "Mission Tape must be specified because there are loans in this provider's ASF Tape");
            }
        }

        if (!request.OpusToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Opus Tape");
            request.ProgressStatus?.Report("Open Opus Tape...");
            using XLWorkbook wbOpus = _excelHelperService.OpenFile(
                request.OpusToolFile.FilePath!,
                request.OpusToolFile.HasPassword ? request.OpusToolFile.Password : null);

            request.ProgressStatus?.Report("Loading Opus Valuation Loans...");
            loansOpusValuation = _excelHelperService.GetData<LoanOpusValuation>(wbOpus).ToDictionary(l => l.LoanId);
            Log($"Opus valuation loans loaded: {loansOpusValuation.Count}");
        }
        else
        {
            if (providers.Contains(Providers.Opus))
            {
                throw new ArgumentException(
                    "Opus Tape must be specified because there are loans in this provider's ASF Tape");
            }
        }

        if (!request.ClarifiiToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Clarifii Tape");
            request.ProgressStatus?.Report("Open Clarifii Tape...");
            using XLWorkbook wbClarifii = _excelHelperService.OpenFile(
                request.ClarifiiToolFile.FilePath!,
                request.ClarifiiToolFile.HasPassword ? request.ClarifiiToolFile.Password : null);

            request.ProgressStatus?.Report("Loading Clarifii Valuation Loans...");
            loansClarifiiValuation = _excelHelperService.GetData<LoanClarifiiValuation>(wbClarifii).ToDictionary(l => l.LoanId);
            Log($"Clarifii valuation loans loaded: {loansClarifiiValuation.Count}");
        }
        else
        {
            if (providers.Contains(Providers.Clarifii))
            {
                throw new ArgumentException(
                    "Clarifii Tape must be specified because there are loans in this provider's ASF Tape");
            }
        }

        Log("Check Loans");
        request.ProgressStatus?.Report("Check Loans...");
        var loansTape = loansAsf.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var loansDd = loansMaxwellValuation.Keys
            .Union(loansMissionValuation.Keys)
            .Union(loansOpusValuation.Keys)
            .Union(loansClarifiiValuation.Keys)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (!loansTape.IsSubsetOf(loansDd))
        {
            throw new Exception("Loans in the ASF Tape are not in the DD Reports");
        }

        cancellationToken.ThrowIfCancellationRequested();

        Log("Merging Loans");
        request.ProgressStatus?.Report("Merging Loans...");
        var loansStrats = loansAsf.Select(loanAsf =>
                new LoanStrats(
                    loanAsf.Value,
                    loansSup[loanAsf.Key],
                    loansBp.GetValueOrDefault(loanAsf.Key),
                    loansMaxwellValuation.GetValueOrDefault(loanAsf.Key),
                    loansMissionValuation.GetValueOrDefault(loanAsf.Key),
                    loansOpusValuation.GetValueOrDefault(loanAsf.Key),
                    loansClarifiiValuation.GetValueOrDefault(loanAsf.Key)))
            .ToHashSet();
        Log($"Loans merged: {loansStrats.Count}");

        cancellationToken.ThrowIfCancellationRequested();

        Log("Get Locations");
        request.ProgressStatus?.Report("Get Locations...");
        _locations = loansStrats
            .Select(loan => new Location(loan.City, loan.State))
            .Distinct()
            .ToHashSet();
        Log($"Locations found: {_locations.Count}");

        _maximumIntRate = loansStrats.Select(loan => loan.LifetimeMaximumRateCeiling)
            .Where(rate => rate is not null)
            .OfType<decimal>()
            .Distinct()
            .ToHashSet();
        _minimumIntRate = loansStrats.Select(loan => loan.LifetimeMinimumRateFloor)
            .Where(rate => rate is not null)
            .OfType<decimal>()
            .Distinct()
            .ToHashSet();

        cancellationToken.ThrowIfCancellationRequested();

        Log("Generate tables");
        request.ProgressStatus?.Report("Generate tables...");
        var tables = GetSelectors().Select(selector =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return GetTable(loansStrats, selector);
        }).ToArray();

        Log("Create Workbook");
        request.ProgressStatus?.Report("Create Workbook...");
        CreateNewWorkbook(tables, request.ResultToolFolder.FolderPath!, cancellationToken);

        sw.Stop();
        Log($"Done in {sw.Elapsed.TotalSeconds:F1} seconds");
    }

    private void CreateNewWorkbook(Table[] tables, string pathToResultFolder,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using XLWorkbook wb = new();
        var ws = wb.AddWorksheet("Stratifications");

        var row = 2;
        var columnStartData = 2;
        var columnEndData = columnStartData + 11;

        // Style for Worksheet
        ws.Column(1).Width = 8;
        // End style

        ws.Cell(row++, columnStartData).SetValue(DateTime.Now.ToString("MM/dd/yyyy"));

        foreach (var table in tables)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Set Title Table
            var headerTable = ws.Range(row, columnStartData, row, columnEndData).Merge();
            headerTable.Style.Font.FontSize = 10;
            headerTable.Style.Font.FontName = "Arial";
            headerTable.Style.Font.Bold = true;
            headerTable.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            headerTable.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell(row++, columnStartData).SetValue(table.Name);

            // Set Data Table
            _excelHelperService.InsertData(ws, table.Items.ToArray(), new InsertDataConfig
            {
                Options = TableOptions.WithHeaders | TableOptions.WithStyles | TableOptions.WithFormats,
                Row = row,
                Column = columnStartData
            });
            // Set First Column Name
            ws.Cell(row, columnStartData).SetValue(table.BucketColumnName);

            row += table.Items.Count + 2;
        }

        var excelName = $"Stratifications-{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        var pathToExcel = Path.Combine(pathToResultFolder, excelName);

        cancellationToken.ThrowIfCancellationRequested();

        wb.SaveAs(pathToExcel);
    }

    private Table GetTable(HashSet<LoanStrats> loans, Selector selector)
    {
        var loansTotal = new List<LoanStrats>();

        var table = new Table
        {
            Name = selector.Name,
            BucketColumnName = selector.ColumnName,
            Items = []
        };
        
        var selectors = selector.Predicates
            .ToDictionary(
                predicate => predicate.Key, 
                _ => new List<LoanStrats>());

        foreach (var loan in loans)
        {
            foreach (var predicate in selector.Predicates)
            {
                if (!predicate.Value.Invoke(loan))
                {
                    continue;
                }
                
                selectors[predicate.Key].Add(loan);
                break;
            }
        }

        // var selectors = selector.Predicates
        //     .Select(item => (item.Key, loans.Where(item.Value)))
        //     .ToArray();
        

        foreach (var item in selectors)
        {
            if (item.Value.Count == 0)
            {
                continue;
            }

            loansTotal.AddRange(item.Value);
            table.Items.Add(new Bucket(
                item.Key,
                item.Value));
        }

        if (selector.SortByBalance)
        {
            table.Items.Sort((item1, item2) =>
                item2.AggregateStatedPrincipalBalanceSign
                    .CompareTo(item1.AggregateStatedPrincipalBalanceSign)
            );
        }

        if (selector.Aggregation == AggregationType.Top10WithIncludeOther)
        {
            var top10 = table.Items.Take(10).ToArray();
            var other = table.Items.Skip(10).ToArray();
            if (other.Length != 0)
            {
                var otherModel = new Bucket("Other", selectors
                    .Where(s => !top10.Any(b => b.BucketName.EqualsIgnoreCase(s.Key)))
                    .SelectMany(s => s.Value));
                table.Items.Clear();
                table.Items.AddRange(top10);
                table.Items.Add(otherModel);
            }
        }

        var totalModel = new Bucket(
            "Total",
            loansTotal.ToHashSet().ToArray());
        table.Items.Add(totalModel);

        table.Items.ForEach(item =>
        {
            item.UpdateAggregateStatedPrincipalBalanceRate(totalModel.AggregateStatedPrincipalBalanceSign);
        });

        return table;
    }
}