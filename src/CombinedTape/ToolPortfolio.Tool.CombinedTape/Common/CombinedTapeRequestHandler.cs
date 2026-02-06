using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ClosedXML.Excel;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Common;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Contracts.Models.ToolObject;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.CombinedTape.Dto;
using ToolPortfolio.Tool.CombinedTape.Models;
using ToolPortfolio.Tool.CombinedTape.Services;

namespace ToolPortfolio.Tool.CombinedTape.Common;

public class CombinedTapeRequestHandler : IRequestHandler<CombinedTapeRequest>
{
    private const string Prefix = "[COMBINED TAPE HANDLER]";
    private const string TemplateLog = "{Prefix} {Message}";
    
    private readonly ICombinedTapeRepository _repository;
    private readonly IExcelHelperService _excelHelperService;
    private readonly ILogger<CombinedTapeRequestHandler> _logger;
    
    public CombinedTapeRequestHandler(
        ICombinedTapeRepository repository,
        IExcelHelperService excelHelperService,
        ILogger<CombinedTapeRequestHandler> logger)

    {
        _repository = repository;
        _excelHelperService = excelHelperService;
        _logger = logger;
    }

    private void Log(string message)
    {
        _logger.LogInformation(TemplateLog, Prefix, message);
    }
    
    public Task Handle(CombinedTapeRequest request, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => Run(request, cancellationToken), cancellationToken);
    }

    private async Task Run(CombinedTapeRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sw = Stopwatch.StartNew();
        Log("Start");
        
        if (request.ResultToolFolder.FolderPath.IsNullOrWhiteSpace())
        {
            throw new ArgumentException("Result folder must be specified");
        }

        if (request.MaxwellToolFile.FilePath.IsNullOrWhiteSpace()
              && request.MissionToolFile.FilePath.IsNullOrWhiteSpace()
              && request.OpusToolFile.FilePath.IsNullOrWhiteSpace())
        {
            throw new ArgumentException("At least one of the following parameters must be specified: Maxwell, Mission, or Opus Tape");
        }

        var today = DateTime.Now.ToString("yyyy-MM-dd");

        using LoanMaxwellAsf loansMaxwellAsf = [];
        using LoanMaxwellSup loansMaxwellSup = [];
        using LoanMaxwellBp loansMaxwellBp = [];
        Dictionary<string, LoanMaxwellGrades> loansMaxwellGrades = [];
        using LoanMissionAsf loansMissionAsf = [];
        using LoanMissionSup loansMissionSup = [];
        using LoanMissionBp loansMissionBp = [];
        Dictionary<string, LoanMissionGrades> loansMissionGrades = [];
        using LoanOpusAsf loansOpusAsf = [];
        using LoanOpusSup loansOpusSup = [];
        using LoanOpusBp loansOpusBp = [];
        Dictionary<string, LoanOpusGrades> loansOpusGrades = [];
        using LoanClarifiiAsf loansClarifiiAsf = [];
        using LoanClarifiiSup loansClarifiiSup = [];
        using LoanClarifiiBp loansClarifiiBp = [];
        Dictionary<string, LoanClarifiiGrades> loansClarifiiGrades = [];
        Dictionary<string, LoanSecuritization> loansSecuritization = [];
        Dictionary<string, LoanServicing> loansServicing = [];
        Dictionary<string, LoanFico> loansFico = [];

        if (!request.MaxwellToolFile.FilePath.IsNullOrWhiteSpace())
        {
            Log("Open Maxwell Tape");
            request.ProgressStatus?.Report("Open Maxwell Tape...");
            using XLWorkbook wbMaxwell = _excelHelperService.OpenFile(
                request.MaxwellToolFile.FilePath,
                request.MaxwellToolFile.HasPassword ? request.MaxwellToolFile.Password : null);
            
            request.ProgressStatus?.Report("Get Maxwell ASF Loans...");
            _excelHelperService.FillData(wbMaxwell, loansMaxwellAsf);
            foreach (var field in loansMaxwellAsf.Fields)
            {
                loansMaxwellAsf.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Maxwell ASF Loans loaded: {loansMaxwellAsf.Count}");

            request.ProgressStatus?.Report("Get Maxwell Supplemental Loans...");
            _excelHelperService.FillData(wbMaxwell, loansMaxwellSup);
            foreach (var field in loansMaxwellSup.Fields)
            {
                loansMaxwellSup.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Maxwell SUP Loans loaded: {loansMaxwellSup.Count}");

            request.ProgressStatus?.Report("Get Maxwell Business Purpose Loans...");
            _excelHelperService.FillData(wbMaxwell, loansMaxwellBp);
            foreach (var field in loansMaxwellBp.Fields)
            {
                loansMaxwellBp.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Maxwell BP Loans loaded: {loansMaxwellBp.Count}");

            request.ProgressStatus?.Report("Get Maxwell Grading Loans...");
            loansMaxwellGrades = _excelHelperService.GetData<LoanMaxwellGrades>(wbMaxwell)
                .Distinct()
                .ToDictionary(loan => loan.LoanId);
            Log($"Maxwell Grading Loans loaded: {loansMaxwellGrades.Count}");
        }

        if (!request.MissionToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Mission Tape");
            request.ProgressStatus?.Report("Open Mission Tape...");
            using XLWorkbook wbMission = _excelHelperService.OpenFile(
                request.MissionToolFile.FilePath,
                request.MissionToolFile.HasPassword ? request.MissionToolFile.Password : null);
            
            request.ProgressStatus?.Report("Get Mission ASF Loans...");
            _excelHelperService.FillData(wbMission, loansMissionAsf);
            foreach (var field in loansMissionAsf.Fields)
            {
                loansMissionAsf.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Mission ASF Loans loaded: {loansMissionAsf.Count}");

            request.ProgressStatus?.Report("Get Mission Supplemental Loans...");
            _excelHelperService.FillData(wbMission, loansMissionSup);
            foreach (var field in loansMissionSup.Fields)
            {
                loansMissionSup.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Mission SUP Loans loaded: {loansMissionSup.Count}");

            request.ProgressStatus?.Report("Get Mission Business Purpose Loans...");
            _excelHelperService.FillData(wbMission, loansMissionBp);
            foreach (var field in loansMissionBp.Fields)
            {
                loansMissionBp.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Mission BP Loans loaded: {loansMissionBp.Count}");

            request.ProgressStatus?.Report("Get Mission Grading Loans...");
            loansMissionGrades = _excelHelperService.GetData<LoanMissionGrades>(wbMission)
                .Distinct()
                .ToDictionary(loan => loan.LoanId);
            Log($"Mission Grading Loans loaded: {loansMissionGrades.Count}");
        }

        if (!request.OpusToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Opus Tape");
            request.ProgressStatus?.Report("Open Opus Tape...");
            using XLWorkbook wbOpus = _excelHelperService.OpenFile(
                request.OpusToolFile.FilePath,
                request.OpusToolFile.HasPassword ? request.OpusToolFile.Password : null);
            
            request.ProgressStatus?.Report("Get Opus ASF Loans...");
            _excelHelperService.FillData(wbOpus, loansOpusAsf);
            foreach (var field in loansOpusAsf.Fields)
            {
                loansOpusAsf.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Opus ASF Loans loaded: {loansOpusAsf.Count}");

            request.ProgressStatus?.Report("Get Opus Supplemental Loans...");
            _excelHelperService.FillData(wbOpus, loansOpusSup);
            foreach (var field in loansOpusSup.Fields)
            {
                loansOpusSup.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Opus SUP Loans loaded: {loansOpusSup.Count}");

            request.ProgressStatus?.Report("Get Opus Business Purpose Loans...");
            _excelHelperService.FillData(wbOpus, loansOpusBp);
            foreach (var field in loansOpusBp.Fields)
            {
                loansOpusBp.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Opus BP Loans loaded: {loansOpusBp.Count}");

            request.ProgressStatus?.Report("Get Opus Grading Loans...");
            loansOpusGrades = _excelHelperService.GetData<LoanOpusGrades>(wbOpus)
                .Distinct()
                .ToDictionary(loan => loan.LoanId);
            Log($"Opus Grading Loans loaded: {loansOpusGrades.Count}");
        }

        if (!request.ClarifiiToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Clarifii Tape");
            request.ProgressStatus?.Report("Open Clarifii Tape...");
            using XLWorkbook wbClarifii = _excelHelperService.OpenFile(
                request.ClarifiiToolFile.FilePath,
                request.ClarifiiToolFile.HasPassword ? request.ClarifiiToolFile.Password : null);
            
            request.ProgressStatus?.Report("Get Clarifii ASF Loans...");
            _excelHelperService.FillData(wbClarifii, loansClarifiiAsf);
            foreach (var field in loansClarifiiAsf.Fields)
            {
                loansClarifiiAsf.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Clarifii ASF Loans loaded: {loansClarifiiAsf.Count}");

            request.ProgressStatus?.Report("Get Clarifii Supplemental Loans...");
            _excelHelperService.FillData(wbClarifii, loansClarifiiSup);
            foreach (var field in loansClarifiiSup.Fields)
            {
                loansClarifiiSup.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Clarifii SUP Loans loaded: {loansClarifiiSup.Count}");

            request.ProgressStatus?.Report("Get Clarifii Business Purpose Loans...");
            _excelHelperService.FillData(wbClarifii, loansClarifiiBp);
            foreach (var field in loansClarifiiBp.Fields)
            {
                loansClarifiiBp.RenameField(field, field.Header.Trim(), field.SecondaryHeader.Trim());
            }
            Log($"Clarifii BP Loans loaded: {loansClarifiiBp.Count}");

            request.ProgressStatus?.Report("Get Clarifii Grading Loans...");
            loansClarifiiGrades = _excelHelperService.GetData<LoanClarifiiGrades>(wbClarifii)
                .Distinct()
                .ToDictionary(loan => loan.LoanId);
            Log($"Clarifii Grading Loans loaded: {loansClarifiiGrades.Count}");
            
            // Mapping
            var loanNumbers = loansClarifiiSup.ToDictionary(loan => loan["Loan ID"], loan => loan["Investor Loan ID"]);
            loansClarifiiSup.RemoveField(loansClarifiiSup.Fields.First(field => field.Header.EqualsIgnoreCase("Investor Loan ID")));
            loansClarifiiBp.RemoveField(loansClarifiiBp.Fields.First(field => field.Header.EqualsIgnoreCase("Investor Loan ID")));

            foreach (var loan in loansClarifiiAsf)
            {
                loan["Loan Number"] = loanNumbers[loan["Loan Number"]];
            }

            foreach (var loan in loansClarifiiSup)
            {
                loan["Loan ID"] = loanNumbers[loan["Loan ID"]];
            }

            foreach (var loan in loansClarifiiBp)
            {
                loan["Loan ID"] = loanNumbers[loan["Loan ID"]];
            }
        }

        if (!request.SecuritizationToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Telegram Report");
            request.ProgressStatus?.Report("Open Telegram Report...");
            using XLWorkbook wbTelegram = new(request.SecuritizationToolFile.FilePath);
            request.ProgressStatus?.Report("Get Securitization Loans...");
            loansSecuritization = _excelHelperService.GetData<LoanSecuritization>(wbTelegram)
                .Distinct()
                .ToDictionary(loan => loan.LoanId);
            Log($"Securitization Loans loaded: {loansSecuritization.Count}");
        }

        if (!request.ServicingToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open Servicing Report");
            request.ProgressStatus?.Report("Open Servicing Report...");
            using XLWorkbook wbServicing = new(request.ServicingToolFile.FilePath);
            request.ProgressStatus?.Report("Get Servicing Loans...");
            loansServicing = _excelHelperService.GetData<LoanServicing>(wbServicing)
                .Distinct()
                .ToDictionary(loan => loan.LoanId, loan => loan);
            Log($"Servicing Loans loaded: {loansServicing.Count}");
        }

        if (!request.FicoToolFile.FilePath.IsNullOrWhiteSpace())
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Open FICO Report");
            request.ProgressStatus?.Report("Open FICO Report...");
            using XLWorkbook wbFico = new(request.FicoToolFile.FilePath);
            request.ProgressStatus?.Report("Get FICO Loans...");
            loansFico = _excelHelperService.GetData<LoanFico>(wbFico)
                .ToDictionary(loan => loan.LoanId, loan => loan);
            Log($"FICO Loans loaded: {loansFico.Count}");
        }

        cancellationToken.ThrowIfCancellationRequested();
        
        request.ProgressStatus?.Report("Insert Fields...");
        loansMaxwellAsf.AddField("Forbearance Status");
        loansMaxwellAsf.AddField($"Updated Borrower FICO Experian as of {today}");
        loansMaxwellAsf.AddField($"Updated FICO Transunion as of {today}");
        loansMaxwellAsf.AddField($"Updated FICO Equifax as of {today}");
        loansMaxwellAsf.AddField($"Updated FICO as of {today}");
        
        loansMaxwellAsf.AddField(new ToolField(loansMaxwellAsf, "TPR Provider", defaultValue: Providers.Maxwell));
        loansMaxwellSup.AddField(new ToolField(loansMaxwellSup, "TPR Provider", defaultValue: Providers.Maxwell));
        loansMaxwellBp.AddField(new ToolField(loansMaxwellBp, "TPR Provider", defaultValue: Providers.Maxwell));
        
        loansMissionAsf.AddField(new ToolField(loansMissionAsf, "TPR Provider", defaultValue: Providers.Mission));
        loansMissionSup.AddField(new ToolField(loansMissionSup, "TPR Provider", defaultValue: Providers.Mission));
        loansMissionBp.AddField(new ToolField(loansMissionBp, "TPR Provider", defaultValue: Providers.Mission));
        
        loansOpusAsf.AddField(new ToolField(loansOpusAsf, "TPR Provider", defaultValue: Providers.Opus));
        loansOpusSup.AddField(new ToolField(loansOpusSup, "TPR Provider", defaultValue: Providers.Opus));
        loansOpusBp.AddField(new ToolField(loansOpusBp, "TPR Provider", defaultValue: Providers.Opus));
        
        loansClarifiiAsf.AddField(new ToolField(loansClarifiiAsf, "TPR Provider", defaultValue: Providers.Clarifii));
        loansClarifiiSup.AddField(new ToolField(loansClarifiiSup, "TPR Provider", defaultValue: Providers.Clarifii));
        loansClarifiiBp.AddField(new ToolField(loansClarifiiBp, "TPR Provider", defaultValue: Providers.Clarifii));

        Log("Merge Loans");
        request.ProgressStatus?.Report("Merged ASF Loans...");
        using var loansAsfTemp1 = loansMaxwellAsf.UnionAll<LoanAsf>(loansMissionAsf);
        using var loansAsfTemp2 = loansAsfTemp1.UnionAll<LoanAsf>(loansOpusAsf);
        using var loansAsf = loansAsfTemp2.UnionAll<LoanAsf>(loansClarifiiAsf);
        Log($"Merged ASF Loans: {loansAsf.Count}");

        request.ProgressStatus?.Report("Merged SUP Loans...");
        using var loansSupTemp1 = loansMaxwellSup.UnionAll<LoanSup>(loansMissionSup);
        using var loansSupTemp2 = loansSupTemp1.UnionAll<LoanSup>(loansOpusSup);
        using var loansSup = loansSupTemp2.UnionAll<LoanSup>(loansClarifiiSup);
        Log($"Merged SUP Loans: {loansSup.Count}");

        request.ProgressStatus?.Report("Merged BP Loans...");
        using var loansBpTemp1 = loansMaxwellBp.UnionAll<LoanBp>(loansMissionBp);
        using var loansBpTemp2 = loansBpTemp1.UnionAll<LoanBp>(loansOpusBp);
        using var loansBp = loansBpTemp2.UnionAll<LoanBp>(loansClarifiiBp);
        Log($"Merged BP Loans: {loansBp.Count}");


        if (loansSecuritization.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Filter Loans by Securitization");
            request.ProgressStatus?.Report("Filter Loans by Securitization...");

            var tempAsf = loansAsf
                .Where(toolObject => !loansSecuritization.ContainsKey(toolObject["Loan Number"]))
                .ToList();
            tempAsf.ForEach(toolObject => toolObject.Delete());

            var tempSup = loansSup
                .Where(toolObject => !loansSecuritization.ContainsKey(toolObject["Loan ID"]))
                .ToList();
            tempSup.ForEach(toolObject => toolObject.Delete());
            loansSup.AddField("ITIN");

            var tempBp = loansBp
                .Where(toolObject => !loansSecuritization.ContainsKey(toolObject["Loan ID"]))
                .ToList();
            tempBp.ForEach(toolObject => toolObject.Delete());
        }
        
        request.ProgressStatus?.Report("Find Duplicate Loans by Grades...");
        var grades = loansMaxwellGrades
            .Select(loan => new 
                { LoanId = loan.Key, Grade = loan.Value.Grade, Provider = Providers.Maxwell })
            .Union(loansMissionGrades.Select(loan => new
                { LoanId = loan.Key, Grade = loan.Value.Grade, Provider = Providers.Mission }))
            .Union(loansOpusGrades.Select(loan => new
                { LoanId = loan.Key, Grade = loan.Value.Grade, Provider = Providers.Opus }))
            .Union(loansClarifiiGrades.Select(loan => new
                { LoanId = loan.Key, Grade = loan.Value.Grade, Provider = Providers.Clarifii }))
            .GroupBy(loan => loan.LoanId)
            .Where(group => group.Count() > 1)
            .SelectMany(group => group.Except([group.MaxBy(loan => loan.Grade)]))
            .ToLookup(loan => loan!.LoanId);
        if (grades.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Log("Filter Loans by Grades");
            request.ProgressStatus?.Report("Filter Loans by Grades...");

            loansAsf
                .Where(toolObject => grades.Contains(toolObject["Loan Number"])
                                     && grades[toolObject["Loan Number"]]
                                         .Any(loan => loan!.Provider.EqualsIgnoreCase(toolObject["TPR Provider"])))
                .ToList()
                .ForEach(toolObject => toolObject.Delete());

            loansSup
                .Where(toolObject => grades.Contains(toolObject["Loan ID"])
                                     && grades[toolObject["Loan ID"]]
                                         .Any(loan => loan!.Provider.EqualsIgnoreCase(toolObject["TPR Provider"])))
                .ToList()
                .ForEach(toolObject => toolObject.Delete());

            loansBp
                .Where(toolObject => grades.Contains(toolObject["Loan ID"])
                                     && grades[toolObject["Loan ID"]]
                                         .Any(loan => loan!.Provider.EqualsIgnoreCase(toolObject["TPR Provider"])))
                .ToList()
                .ForEach(toolObject => toolObject.Delete());
        }


        if (loansSecuritization.Count > 0 || loansServicing.Count > 0 || loansFico.Count > 0)
        {
            Dictionary<string, string> loansWithHashedBorrower = []; // <Loan, BorrowerHash>
            Dictionary<string, int> hashedBorrowers = []; // <BorrowerHash, BorrowerId>
            if (loansSecuritization.Count > 0)
            {
                request.ProgressStatus?.Report("Get Hashed Borrowers...");
                loansWithHashedBorrower = loansSecuritization
                    .ToDictionary(loan => loan.Key,
                        loan => loan.Value.GetBorrowerHashDataBase64());
                if (loansWithHashedBorrower.Count > 0)
                {
                    Log("Get Hashed Borrowers from DB");
                    hashedBorrowers = (await _repository
                            .GetHashedBorrowerCollectionAsync(ct: cancellationToken).ConfigureAwait(false))
                        .ToDictionary(loan => loan.Hash, loan => loan.Id);
                    Log($"Hashed Borrowers from DB: {hashedBorrowers.Count}");

                    var borrowersNotExist = loansWithHashedBorrower
                        .Where(loan => !hashedBorrowers.ContainsKey(loan.Value))
                        .ToList();

                    if (borrowersNotExist.Count > 0)
                    {
                        Log("Insert Hashed Borrowers into DB");
                        await _repository
                            .InsertHashedBorrowersAsync(borrowersNotExist
                                .Select(borrower => new HashedBorrowerDto
                                {
                                    Hash = borrower.Value,
                                })
                                .ToHashSet(), ct: cancellationToken).ConfigureAwait(false);

                        Log("Get Hashed Borrowers from DB");
                        hashedBorrowers = (await _repository
                                .GetHashedBorrowerCollectionAsync(ct: cancellationToken).ConfigureAwait(false))
                            .ToDictionary(borrower => borrower.Hash, borrower => borrower.Id);
                        Log($"Hashed Borrowers from DB: {hashedBorrowers.Count}");
                    }
                }
            }

            var updateString = string.Join(", ", new[]
            {
                loansSecuritization.Count > 0 ? "by Securitization" : "",
                loansServicing.Count > 0 ? "by Servicing" : "",
                loansFico.Count > 0 ? "by FICO" : ""
            }.Where(log => !string.IsNullOrWhiteSpace(log)));
                
            Log($"Update ASF Loans {updateString}");
            request.ProgressStatus?.Report("Update ASF Loans by Securitization, Servicing and/or FICO...");
            foreach (var toolObject in loansAsf)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var loanId = toolObject["Loan Number"];

                if (loansSecuritization.Count > 0)
                {
                    var borrowerId = hashedBorrowers[loansWithHashedBorrower[loanId]];
                    toolObject["Primary Borrower ID"] = $"borrower_{borrowerId}";
                }

                if (loansServicing.Count > 0)
                {
                    if (!loansServicing.TryGetValue(loanId, out var loanServicing))
                    {
                        continue;
                    }

                    toolObject["Current Loan Amount"] = loanServicing.ScheduledUpb.ToString(CultureInfo.CurrentCulture);
                    toolObject["Interest Paid Through Date"] =
                        loanServicing.InterestPaidThroughCutoffDate.ToString("MM/dd/yyyy");
                    toolObject["Current Payment Status"] = loanServicing.CurrentAccountStatus;
                    toolObject["Most Recent 12 Month Pay History"] = loanServicing.PayHistory.EqualsIgnoreCase("0")
                        ? "000000000000"
                        : loanServicing.PayHistory;
                    toolObject["Forbearance Status"] = "Not in Forbearance";
                }

                if (loansFico.Count > 0)
                {
                    if (!loansFico.TryGetValue(loanId, out var loanFico))
                    {
                        continue;
                    }

                    var number = 1;
                    if (loanFico.Median2 == 0)
                    {
                        number = 1;
                    }
                    else if (loanFico.Median1 == 0)
                    {
                        number = 2;
                    }
                    else if (loanFico.Median1 < loanFico.Median2)
                    {
                        number = 1;
                    }
                    else if (loanFico.Median1 > loanFico.Median2)
                    {
                        number = 2;
                    }

                    toolObject[$"Updated Borrower FICO Experian as of {today}"] = number == 2
                        ? loanFico.B2XpScore.ToString(CultureInfo.CurrentCulture)
                        : loanFico.B1XpScore.ToString(CultureInfo.CurrentCulture);

                    toolObject[$"Updated FICO Transunion as of {today}"] = number == 2
                        ? loanFico.B2TuScore.ToString(CultureInfo.CurrentCulture)
                        : loanFico.B1TuScore.ToString(CultureInfo.CurrentCulture);

                    toolObject[$"Updated FICO Equifax as of {today}"] = number == 2
                        ? loanFico.B2EfScore.ToString(CultureInfo.CurrentCulture)
                        : loanFico.B1EfScore.ToString(CultureInfo.CurrentCulture);

                    toolObject[$"Updated FICO as of {today}"] = number == 2
                        ? loanFico.Median2.ToString(CultureInfo.CurrentCulture)
                        : loanFico.Median1.ToString(CultureInfo.CurrentCulture);
                }

                var originalAvmConfidenceScore = toolObject["Original AVM Confidence Score"].TryGetDecimal();
                if (originalAvmConfidenceScore > 1)
                {
                    toolObject["Original AVM Confidence Score"] =
                        (originalAvmConfidenceScore.Value / 100).ToString(CultureInfo.CurrentCulture);
                }
            }
        }

        if (loansSecuritization.Count > 0)
        {
            Log("Update SUP Loans by Securitization");
            request.ProgressStatus?.Report("Update SUP Loans by Securitization...");

            foreach (var toolObject in loansSup)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var loanId = toolObject["Loan ID"];

                if (!loansSecuritization.TryGetValue(loanId, out var loanSecuritization))
                {
                    continue;
                }

                toolObject["ITIN"] = loanSecuritization.Itin;
            }
        }

        Log("Remove Duplicates");
        request.ProgressStatus?.Report("Remove Duplicates...");
        loansAsf.RemoveDuplicates();
        loansSup.RemoveDuplicates();
        loansBp.RemoveDuplicates();


        var excelName = $"Combined_Tape-{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        var pathToExcel = Path.Combine(request.ResultToolFolder.FolderPath, excelName);

        cancellationToken.ThrowIfCancellationRequested();

        Log("Create Workbook");
        using XLWorkbook wbResult = new();

        request.ProgressStatus?.Report("Insert Loans to ASF...");
        _excelHelperService.InsertData(wbResult, loansAsf, null);

        request.ProgressStatus?.Report("Insert Loans to SUP...");
        _excelHelperService.InsertData(wbResult, loansSup, null);

        request.ProgressStatus?.Report("Insert Loans to BP...");
        _excelHelperService.InsertData(wbResult, loansBp, null);

        cancellationToken.ThrowIfCancellationRequested();

        request.ProgressStatus?.Report("Save Workbook...");
        wbResult.SaveAs(pathToExcel);
        
        sw.Stop();
        Log($"Done in {sw.Elapsed.TotalSeconds:F1} seconds");
    }
}