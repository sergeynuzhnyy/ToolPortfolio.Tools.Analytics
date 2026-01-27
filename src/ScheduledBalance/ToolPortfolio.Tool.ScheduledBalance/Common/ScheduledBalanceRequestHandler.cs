using System.Diagnostics;
using ClosedXML.Excel;
using MediatR;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.Contracts.ScheduledBalance.Dto;
using ToolPortfolio.Tool.ScheduledBalance.Mappers;
using ToolPortfolio.Tool.ScheduledBalance.Services;

namespace ToolPortfolio.Tool.ScheduledBalance.Common;

public class ScheduledBalanceRequestHandler : IRequestHandler<ScheduledBalanceRequest>
{
    private const string Prefix = "[SCHEDULED BALANCE HANDLER]";
    private const string TemplateLog = "{Prefix} {Message}";
    
    private readonly IScheduledBalanceRepository _repository;
    private readonly IExcelHelperService _excelHelperService;
    private readonly ILogger<ScheduledBalanceRequestHandler> _logger;

    public ScheduledBalanceRequestHandler(
        IScheduledBalanceRepository repository,
        IExcelHelperService excelHelperService,
        ILogger<ScheduledBalanceRequestHandler> logger)
    {
        _repository = repository;
        _excelHelperService = excelHelperService;
        _logger = logger;
    }

    private void Log(string message)
    {
        _logger.LogInformation(TemplateLog, Prefix, message);
    }

    public Task Handle(ScheduledBalanceRequest request, CancellationToken cancellationToken)
    {
        return Task.Run(() => Run(request, cancellationToken), cancellationToken);
    }

    private async Task Run(ScheduledBalanceRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var sw = Stopwatch.StartNew();
        Log("Start");

        if (request.Username.IsNullOrWhiteSpace()
            || request.Password.IsNullOrWhiteSpace()
            || request.ResultToolFolder.FolderPath.IsNullOrWhiteSpace())
        {
            throw new ArgumentException("Username, password and result folder must be specified.");
        }

        Log("Get scheduled balances");
        request.ProgressStatus?.Report("Loading scheduled balances...");
        var loansDto = await _repository.QodbcGetScheduledBalancesAsync(new ScheduledBalanceRequestDto
        {
            CutoffDate = request.CutoffDate,
            Username = request.Username,
            Password = request.Password
        }, token: cancellationToken);
        Log($"Loans loaded: {loansDto.Count}");
        
        Log("Prepare data");
        request.ProgressStatus?.Report("Prepare loans...");
        var loans = loansDto.Select(loan => loan.ToModel()).ToArray();
        loansDto.Clear();
        
        cancellationToken.ThrowIfCancellationRequested();

        Log("Create Workbook");
        request.ProgressStatus?.Report("Save data to Excel...");
        using XLWorkbook wb = new();
        var ws = wb.Worksheets.Add("Scheduled Balance");
        _excelHelperService.InsertData(ws, loans.ToArray(), InsertDataConfig.Default);
        
        cancellationToken.ThrowIfCancellationRequested();

        wb.SaveAs(Path.Combine(
            request.ResultToolFolder.FolderPath,
            $"ScheduledBalance-{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"));
        
        sw.Stop();
        Log($"Done in {sw.Elapsed.TotalSeconds:F1} seconds");
    }
}