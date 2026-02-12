using System.Diagnostics;
using System.Reflection;
using ClosedXML.Excel;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.NonQm.Models;

namespace ToolPortfolio.Tool.NonQm.Common;

public partial class NonQmRequestHandler : IRequestHandler<NonQmRequest>
{
    private const string Prefix = "[NON QM HANDLER]";
    private const string TemplateLog = "{Prefix} {Message}";
    
    private readonly IFileHelperService _fileHelperService;
    private readonly IExcelHelperService _excelHelperService;
    private readonly ILogger<NonQmRequestHandler> _logger;
    
    private HashSet<string> _states = null!;
    private HashSet<string> _msa = null!;
    private HashSet<string> _documentationTypes = null!;
    private HashSet<string> _occupancies = null!;
    private HashSet<string> _ddStatuses = null!;
    private HashSet<string> _purposes = null!;
    private HashSet<string> _channels = null!;
    private HashSet<string> _residences = null!;
    private HashSet<string> _investors = null!;
    private HashSet<string> _loanOwners = null!;
    private HashSet<string> _spMsa = null!;
    private HashSet<string> _propertyClasses = null!;
    private HashSet<string> _currentWarehouseBanks = null!;
    private HashSet<string> _originators = null!;

    public NonQmRequestHandler(
        IFileHelperService fileHelperService,
        IExcelHelperService excelHelperService,
        ILogger<NonQmRequestHandler> logger)

    {
        _fileHelperService = fileHelperService;
        _excelHelperService = excelHelperService;
        _logger = logger;
    }

    private void Log(string message)
    {
        _logger.LogInformation(TemplateLog, Prefix, message);
    }
    
    public Task Handle(NonQmRequest request, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => Run(request, cancellationToken), cancellationToken);
    }

    private async Task Run(NonQmRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var sw = Stopwatch.StartNew();
        Log("Start");
        
        const string resourceName = "geomap.min.json.zip";
        
        if (request.LoanStatusToolFile.FilePath.IsNullOrWhiteSpace()
            || request.ResultToolFolder.FolderPath.IsNullOrWhiteSpace())
        {
            throw new ArgumentException("Loan Status and result folder must be specified.");       
        }
        
        _states = [];
        _msa = [];
        _documentationTypes = [];
        _occupancies = [];
        _ddStatuses = [];
        _purposes = [];
        _channels = [];
        _residences = [];
        _investors = [];
        _loanOwners = [];
        _spMsa = [];
        _propertyClasses = [];
        _currentWarehouseBanks = [];
        _originators = [];
        
        var dateReport = request.DateReport ?? DateTime.Now;
        Dictionary<string, LoanReport> loansReport;
        Dictionary<string, LoanTape> loansTape = [];

        Log("Open Loan Status Check");
        request.ProgressStatus?.Report("Open Loan Status Check...");
        using (XLWorkbook loanStatus = _excelHelperService.OpenFile(
                   request.LoanStatusToolFile.FilePath,
                   request.LoanStatusToolFile.HasPassword ? request.LoanStatusToolFile.Password : null))
        {
            request.ProgressStatus?.Report("Loading Loan Status Check...");
            loansReport = _excelHelperService.GetData<LoanReport>(loanStatus).ToDictionary(l => l.LoanId, l => l);
            Log($"Loans Status Check loaded: {loansReport.Count}");
        }

        cancellationToken.ThrowIfCancellationRequested();
        
        Log("Open and load Geomap data...");
        request.ProgressStatus?.Report("Open and load Geomap data...");
        byte[] bytesGeomap;
        if (request.GeomapToolFile.FilePath.IsNullOrWhiteSpace())
        {
            var assembly = Assembly.GetExecutingAssembly();
            var fileBytes = await _fileHelperService.GetEmbeddedResourceAsync(assembly, resourceName, cancellationToken);
            bytesGeomap = await _fileHelperService.UnzipOneFileAsync(fileBytes, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            bytesGeomap = await _fileHelperService.OpenFileAsync(request.GeomapToolFile.FilePath, cancellationToken).ConfigureAwait(false);
        }
        
        var geomapHashSet = Geomap
            .GetLocations(bytesGeomap)
            .Distinct()
            .ToHashSet();

        if (!request.MaxwellToolFile.FilePath.IsNullOrWhiteSpace())
        {

            cancellationToken.ThrowIfCancellationRequested();
        
            Log("Open Maxwell Tape");
            request.ProgressStatus?.Report("Open Maxwell Tape...");
            using XLWorkbook wbMaxwell = _excelHelperService.OpenFile(
                request.MaxwellToolFile.FilePath!,
                request.MaxwellToolFile.HasPassword ? request.MaxwellToolFile.Password : null);
            
            request.ProgressStatus?.Report("Loading Maxwell ASF Loans...");
            var loansAsf = _excelHelperService.GetData<LoanAsf>(wbMaxwell).ToDictionary(l => l.LoanId);
            Log($"Maxwell ASF loans loaded: {loansAsf.Count}");
                
            request.ProgressStatus?.Report("Loading Maxwell Valuation Loans...");
            var loansValuation = _excelHelperService.GetData<LoanValuation>(wbMaxwell).ToDictionary(l => l.LoanId);
            Log($"Maxwell Valuation loans loaded: {loansValuation.Count}");

            foreach (var loanAsf in loansAsf)
            {
                if (loansValuation.TryGetValue(loanAsf.Key, out var loanValuation))
                {
                    loansTape.TryAdd(loanAsf.Key, new LoanTape(loanAsf.Value, loanValuation));
                }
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
            
            request.ProgressStatus?.Report("Loading Mission ASF Loans...");
            var loansAsf = _excelHelperService.GetData<LoanAsf>(wbMission).ToDictionary(l => l.LoanId);
            Log($"Mission ASF loans loaded: {loansAsf.Count}");
                
            request.ProgressStatus?.Report("Loading Mission Valuation Loans...");
            var loansValuation = _excelHelperService.GetData<LoanValuation>(wbMission).ToDictionary(l => l.LoanId);
            Log($"Mission Valuation loans loaded: {loansValuation.Count}");

            foreach (var loanAsf in loansAsf)
            {
                if (loansValuation.TryGetValue(loanAsf.Key, out var loanValuation))
                {
                    loansTape.TryAdd(loanAsf.Key, new LoanTape(loanAsf.Value, loanValuation));
                }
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
            
            request.ProgressStatus?.Report("Loading Opus ASF Loans...");
            var loansAsf = _excelHelperService.GetData<LoanAsf>(wbOpus).ToDictionary(l => l.LoanId);
            Log($"Opus ASF loans loaded: {loansAsf.Count}");
                
            request.ProgressStatus?.Report("Loading Opus Valuation Loans...");
            var loansValuation = _excelHelperService.GetData<LoanValuation>(wbOpus).ToDictionary(l => l.LoanId);
            Log($"Opus Valuation loans loaded: {loansValuation.Count}");

            foreach (var loanAsf in loansAsf)
            {
                if (loansValuation.TryGetValue(loanAsf.Key, out var loanValuation))
                {
                    loansTape.TryAdd(loanAsf.Key, new LoanTape(loanAsf.Value, loanValuation));
                }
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
            
            request.ProgressStatus?.Report("Loading Clarifii ASF Loans...");
            var loansAsf = _excelHelperService.GetData<LoanAsf>(wbClarifii).ToDictionary(l => l.LoanId);
            Log($"Clarifii ASF loans loaded: {loansAsf.Count}");
                
            request.ProgressStatus?.Report("Loading Clarifii Valuation Loans...");
            var loansValuation = _excelHelperService.GetData<LoanClarifiiValuation>(wbClarifii).ToDictionary(l => l.LoanId);
            Log($"Clarifii Valuation loans loaded: {loansValuation.Count}");

            foreach (var loanAsf in loansAsf)
            {
                if (loansValuation.TryGetValue(loanAsf.Key, out var loanValuation))
                {
                    loansTape.TryAdd(
                        loanValuation.InvestorLoanId,
                        new LoanTape(
                            new LoanAsf
                            {
                                LoanId = loanValuation.InvestorLoanId,
                                JuniorMortgageBalance = loanAsf.Value.JuniorMortgageBalance,
                                OriginalLoanAmount = loanAsf.Value.OriginalLoanAmount,
                                SeniorLoanAmounts = loanAsf.Value.SeniorLoanAmounts
                            },
                            new LoanValuation
                            {
                                LoanId = loanValuation.InvestorLoanId,
                                ValueForLtv = loanValuation.ValueForLtv,
                            }));
                }
            }
        }

        cancellationToken.ThrowIfCancellationRequested();
        
        Log("Merging Loans");
        request.ProgressStatus?.Report("Merging Loans...");
        var loansPortfolio = loansReport
            .Select(loan =>
            {
                cancellationToken.ThrowIfCancellationRequested();
        
                return new LoanNonQm(loan.Value, geomapHashSet, dateReport, loansTape.GetValueOrDefault(loan.Key));
            })
            .ToHashSet();
        Log($"Loans merged: {loansPortfolio.Count}");
        
            
        cancellationToken.ThrowIfCancellationRequested();
        
        request.ProgressStatus?.Report("Grouping data...");
        _states = loansPortfolio.Select(loan => loan.State).Distinct().ToHashSet();
        _msa = loansPortfolio.Select(loan => loan.Msa).Distinct().ToHashSet();
        _documentationTypes = loansPortfolio.Select(loan => loan.DocumentationType).Distinct().ToHashSet();
        _occupancies = loansPortfolio.Select(loan => loan.OccupancyType).Distinct().ToHashSet();
        _ddStatuses = loansPortfolio.Select(loan => loan.DdConditionsStatus).Distinct().ToHashSet();
        _purposes = loansPortfolio.Select(loan => loan.LoanPurpose).Distinct().ToHashSet();
        _channels = loansPortfolio.Select(loan => loan.Channel).Distinct().ToHashSet();
        _residences = loansPortfolio.Select(loan => loan.Residence).Distinct().ToHashSet();
        _investors = loansPortfolio.Select(loan => loan.InvestorName).Distinct().ToHashSet();
        _loanOwners = loansPortfolio.Select(loan => loan.LoanOwner).Distinct().Order().ToHashSet();
        _spMsa = loansPortfolio.Select(loan => loan.SpMsa).Distinct().ToHashSet();
        _propertyClasses = loansPortfolio.Select(loan => loan.PropertyClass).Distinct().ToHashSet();
        _currentWarehouseBanks = loansPortfolio.Select(loan => loan.CurrentWarehouseBank).Distinct().ToHashSet();
        _originators = loansPortfolio.Select(loan => loan.Originator).Distinct().ToHashSet();

        Log("Generate tables");
        request.ProgressStatus?.Report("Generate tables...");
        var tables = GetSelectors().Select(selector =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return GetTable(loansPortfolio, selector);
        }).ToArray();

        Log("Create Workbook");
        request.ProgressStatus?.Report("Create Workbook...");
        CreateNewWorkbook(loansPortfolio, tables, request.ResultToolFolder.FolderPath, dateReport,
            cancellationToken);
        
        sw.Stop();
        Log($"Done in {sw.Elapsed.TotalSeconds:F1} seconds");
    }


    private void CreateNewWorkbook(HashSet<LoanNonQm> loansPortfolio, Table[] tables, string pathToResultFolder, DateTime dateReport, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var worksheetName = "NonQM_Portfolio";
        var excelName = $"NonQM_Portfolio-{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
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

    private TotalPortfolio GetTotal(HashSet<LoanNonQm> loansPortfolio)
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

    private static Table GetTable(HashSet<LoanNonQm> loans, Selector selector)
    {
        var loansTotal = new List<LoanNonQm>();

        var table = new Table
        {
            BucketColumnName = selector.ColumnName,
            Items = []
        };
        
        var selectors = selector.Predicates
            .Select(item => (item.Key, loans.Where(item.Value)))
            .ToArray();

        foreach ((string Name, IEnumerable<LoanNonQm> Loans) item in selectors)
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