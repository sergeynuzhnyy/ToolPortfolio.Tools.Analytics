using System.Diagnostics;
using ClosedXML.Excel;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.Levels.Models;

namespace ToolPortfolio.Tool.Levels.Common;

public partial class LevelsRequestHandler : IRequestHandler<LevelsRequest>
{
    private const string Prefix = "[LEVELS HANDLER]";
    private const string TemplateLog = "{Prefix} {Message}";
    
    private readonly IExcelHelperService _excelHelperService;
    private readonly ILogger<LevelsRequestHandler> _logger;

    public LevelsRequestHandler(
        IExcelHelperService excelHelperService,
        ILogger<LevelsRequestHandler> logger)
    {
        _excelHelperService = excelHelperService;
        _logger = logger;
    }

    private void Log(string message)
    {
        _logger.LogInformation(TemplateLog, Prefix, message);
    }
    
    public Task Handle(LevelsRequest request, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => Run(request, cancellationToken), cancellationToken);
    }

    private void Run(LevelsRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var sw = Stopwatch.StartNew();
        Log("Start");
        
        if (request.AsfToolFile.FilePath.IsNullOrWhiteSpace()
            || request.ResultToolFolder.FolderPath.IsNullOrWhiteSpace())
        {
            throw new ArgumentException("ASF Tape and result folder must be specified.");
        }
        
        Dictionary<string, LoanAsf> loansAsf;
        Dictionary<string, LoanSup> loansSup;
        Dictionary<string, LoanMaxwellGrading> loansMaxwellGrading = [];
        Dictionary<string, LoanMaxwellValuation> loansMaxwellValuation = [];
        Dictionary<string, LoanMissionGrading> loansMissionGrading = [];
        Dictionary<string, LoanMissionValuation> loansMissionValuation = [];
        Dictionary<string, LoanOpusGrading> loansOpusGrading = [];
        Dictionary<string, LoanOpusValuation> loansOpusValuation = [];
        Dictionary<string, LoanClarifiiGrading> loansClarifiiGrading = [];
        Dictionary<string, LoanClarifiiValuation> loansClarifiiValuation = [];
        
        Log("Open ASF Tape");
        request.ProgressStatus?.Report("Open ASF Tape...");
        using (XLWorkbook wbAsfSupBp = _excelHelperService.OpenFile(
                   request.AsfToolFile.FilePath,
                   request.AsfToolFile.HasPassword ? request.AsfToolFile.Password : null))
        {
            request.ProgressStatus?.Report("Loading ASF Loans...");
            loansAsf = _excelHelperService.GetData<LoanAsf>(wbAsfSupBp).ToDictionary(l => l.LoanId);
            Log($"ASF Loans loaded: {loansAsf.Count}");
        
            // The beginning of a small crutch
            UpdateLoansAsf(loansAsf, wbAsfSupBp);
            // The end of the little crutch

            request.ProgressStatus?.Report("Loading SUP Loans...");
            loansSup = _excelHelperService.GetData<LoanSup>(wbAsfSupBp).ToDictionary(l => l.LoanId);
            Log($"SUP Loans loaded: {loansSup.Count}");
        
            // The beginning of a small crutch
            UpdateLoansSup(loansSup, wbAsfSupBp);
            // The end of the little crutch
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
                request.MaxwellToolFile.FilePath,
                request.MaxwellToolFile.HasPassword ? request.MaxwellToolFile.Password : null);
            
            request.ProgressStatus?.Report("Loading Maxwell Grading Loans...");
            loansMaxwellGrading = _excelHelperService.GetData<LoanMaxwellGrading>(wbMaxwell).ToDictionary(l => l.LoanId);
            Log($"Maxwell Grading loans loaded: {loansMaxwellGrading.Count}");

            request.ProgressStatus?.Report("Loading Maxwell Valuation Loans...");
            loansMaxwellValuation = _excelHelperService.GetData<LoanMaxwellValuation>(wbMaxwell).ToDictionary(l => l.LoanId);
            Log($"Maxwell Valuation loans loaded: {loansMaxwellValuation.Count}");
        }
        else
        {
            if (providers.Contains("Maxwell"))
            {
                throw new ArgumentException("Maxwell Tape must be specified because there are loans in this provider's ASF Tape");
            }
        }

        if (!request.MissionToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Mission Tape");
            request.ProgressStatus?.Report("Open Mission Tape...");
            using XLWorkbook wbMission = _excelHelperService.OpenFile(
                request.MissionToolFile.FilePath,
                request.MissionToolFile.HasPassword ? request.MissionToolFile.Password : null);
            
            request.ProgressStatus?.Report("Loading Mission Grading Loans...");
            loansMissionGrading = _excelHelperService.GetData<LoanMissionGrading>(wbMission).ToDictionary(l => l.LoanId);
            Log($"Mission Grading loans loaded: {loansMissionGrading.Count}");

            request.ProgressStatus?.Report("Loading Mission Valuation Loans...");
            loansMissionValuation = _excelHelperService.GetData<LoanMissionValuation>(wbMission).ToDictionary(l => l.LoanId);
            Log($"Mission Valuation loans loaded: {loansMissionValuation.Count}");
        }
        else
        {
            if (providers.Contains("Mission"))
            {
                throw new ArgumentException("Mission Tape must be specified because there are loans in this provider's ASF Tape");
            }
        }

        if (!request.OpusToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Opus Tape");
            request.ProgressStatus?.Report("Open Opus Tape...");
            using XLWorkbook wbOpus = _excelHelperService.OpenFile(
                request.OpusToolFile.FilePath,
                request.OpusToolFile.HasPassword ? request.OpusToolFile.Password : null);
            
            request.ProgressStatus?.Report("Loading Opus Grading Loans...");
            loansOpusGrading = _excelHelperService.GetData<LoanOpusGrading>(wbOpus).ToDictionary(l => l.LoanId);
            Log($"Opus Grading loans loaded: {loansOpusGrading.Count}");

            request.ProgressStatus?.Report("Loading Opus Valuation Loans...");
            loansOpusValuation = _excelHelperService.GetData<LoanOpusValuation>(wbOpus).ToDictionary(l => l.LoanId);
            Log($"Opus Valuation loans loaded: {loansOpusValuation.Count}");
        }
        else
        {
            if (providers.Contains("Opus"))
            {
                throw new ArgumentException("Opus Tape must be specified because there are loans in this provider's ASF Tape");
            }
        }

        if (!request.ClarifiiToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Clarifii Tape");
            request.ProgressStatus?.Report("Open Clarifii Tape...");
            using XLWorkbook wbClarifii = _excelHelperService.OpenFile(
                request.ClarifiiToolFile.FilePath,
                request.ClarifiiToolFile.HasPassword ? request.ClarifiiToolFile.Password : null);
            
            request.ProgressStatus?.Report("Loading Clarifii Grading Loans...");
            loansClarifiiGrading = _excelHelperService.GetData<LoanClarifiiGrading>(wbClarifii).ToDictionary(l => l.LoanId);
            Log($"Clarifii Grading loans loaded: {loansClarifiiGrading.Count}");

            request.ProgressStatus?.Report("Loading Clarifii Valuation Loans...");
            loansClarifiiValuation = _excelHelperService.GetData<LoanClarifiiValuation>(wbClarifii).ToDictionary(l => l.LoanId);
            Log($"Clarifii Valuation loans loaded: {loansClarifiiValuation.Count}");
        }
        else
        {
            if (providers.Contains("Clarifii"))
            {
                throw new ArgumentException("Clarifii Tape must be specified because there are loans in this provider's ASF Tape");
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
        var loansLevels = loansAsf.Select(loanAsf =>
            new LoanLevels(
                loanAsf.Value, 
                loansSup[loanAsf.Key], 
                loansMaxwellGrading.GetValueOrDefault(loanAsf.Key), 
                loansMaxwellValuation.GetValueOrDefault(loanAsf.Key), 
                loansMissionGrading.GetValueOrDefault(loanAsf.Key), 
                loansMissionValuation.GetValueOrDefault(loanAsf.Key), 
                loansOpusGrading.GetValueOrDefault(loanAsf.Key), 
                loansOpusValuation.GetValueOrDefault(loanAsf.Key), 
                loansClarifiiGrading.GetValueOrDefault(loanAsf.Key), 
                loansClarifiiValuation.GetValueOrDefault(loanAsf.Key)))
            .ToList();
        Log($"Loans merged: {loansLevels.Count}");
        
        cancellationToken.ThrowIfCancellationRequested();
        
        Log("Create Workbook");
        request.ProgressStatus?.Report("Generate Levels Report...");
        using XLWorkbook wbLevels = new();
        _excelHelperService.InsertData(wbLevels,"Levels", loansLevels.ToArray(), null);
        
        var filenameLevels = $"Levels-{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        var pathToLevels = Path.Combine(request.ResultToolFolder.FolderPath, filenameLevels);
        
        cancellationToken.ThrowIfCancellationRequested();
        
        request.ProgressStatus?.Report("Save Excel file...");
        wbLevels.SaveAs(pathToLevels);
        
        sw.Stop();
        Log($"Done in {sw.Elapsed.TotalSeconds:F1} seconds");
    }
    
    private void UpdateLoansAsf(IDictionary<string, LoanAsf> loans, XLWorkbook wb)
    {
        var ws = wb.Worksheet("ASF")!;
        var rowNumber = _excelHelperService.GetHeaderRowNumber(ws, "Primary Servicer");
        var cell = ws.Row(rowNumber).Search("Updated FICO as of").First();
        var dateStr = cell.Value.ToString().Replace("Updated FICO as of", "").Trim();
        var date = DateTime.Parse(dateStr);
        Parallel.ForEach(loans, loan => loan.Value.UpdatedFicoDate = loan.Value.UpdatedFico is not null ? date : null);
    }

    private void UpdateLoansSup(IDictionary<string, LoanSup> loansSup, XLWorkbook wb)
    {
        var average = loansSup.Values
            .Where(loan => loan.QualifyingCreditScore is not null)
            .Average(loan => loan.QualifyingCreditScore!.Value);
        var dispersion = loansSup.Values
            .Where(loan => loan.QualifyingCreditScore is not null)
            .Average(loan => Math.Pow(loan.QualifyingCreditScore!.Value - average, 2));
        var stdDev = Math.Sqrt(dispersion);
        
        Parallel.ForEach(loansSup
            .Where(loan => loan.Value.QualifyingCreditScore is null),
            loan => loan.Value.QualifyingCreditScore = (int)average - (int)stdDev);
    }
}