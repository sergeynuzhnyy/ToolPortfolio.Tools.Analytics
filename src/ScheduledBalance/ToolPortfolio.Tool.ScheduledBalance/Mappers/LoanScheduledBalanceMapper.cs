using ToolPortfolio.Tool.Contracts.ScheduledBalance.Dto;
using ToolPortfolio.Tool.ScheduledBalance.Models;

namespace ToolPortfolio.Tool.ScheduledBalance.Mappers;

public static class LoanScheduledBalanceMapper
{
    public static LoanScheduledBalanceDto ToDto(this LoanScheduledBalance model)
    {
        LoanScheduledBalanceDto dto = new()
        {
            LoanID = model.LoanID,
            OriginalAmt = model.OriginalAmt,
            PrincipalBal = model.PrincipalBal,
            CurrentVSOriginalUPB = model.CurrentVSOriginalUPB,
            CurrentVSScheduled = model.CurrentVSScheduled,
            CurrentPI = model.CurrentPI,
            CurrentInterestRate = model.CurrentInterestRate,
            ScheduledUPBOfDate = model.ScheduledUPBOfDate,
            FirstPmtDueToNote = model.FirstPmtDueToNote,
            ActualNextDueDate = model.ActualNextDueDate,
            CurrentMaturityDate = model.CurrentMaturityDate,
            OriginalTerm = model.OriginalTerm,
            InterestPaidThroughCutoffDate = model.InterestPaidThroughCutoffDate,
            NextDueDate = model.NextDueDate,
            CurrentAccountStatus = model.CurrentAccountStatus,
            PayHistory = model.PayHistory,
            LengthPayHistoryWithoutLastMonth = model.LengthPayHistoryWithoutLastMonth,
            Warning = model.Warning,
            LoanStatus = model.LoanStatus,
            Case = model.Case,
        };
        
        return dto;
    }
    
    public static LoanScheduledBalance ToModel(this LoanScheduledBalanceDto dto)
    {
        LoanScheduledBalance model = new()
        {
            LoanID = dto.LoanID,
            OriginalAmt = dto.OriginalAmt,
            PrincipalBal = dto.PrincipalBal,
            CurrentVSOriginalUPB = dto.CurrentVSOriginalUPB,
            CurrentVSScheduled = dto.CurrentVSScheduled,
            CurrentPI = dto.CurrentPI,
            CurrentInterestRate = dto.CurrentInterestRate,
            ScheduledUPBOfDate = dto.ScheduledUPBOfDate,
            FirstPmtDueToNote = dto.FirstPmtDueToNote,
            ActualNextDueDate = dto.ActualNextDueDate,
            CurrentMaturityDate = dto.CurrentMaturityDate,
            OriginalTerm = dto.OriginalTerm,
            InterestPaidThroughCutoffDate = dto.InterestPaidThroughCutoffDate,
            NextDueDate = dto.NextDueDate,
            CurrentAccountStatus = dto.CurrentAccountStatus,
            PayHistory = dto.PayHistory,
            LengthPayHistoryWithoutLastMonth = dto.LengthPayHistoryWithoutLastMonth,
            Warning = dto.Warning,
            LoanStatus = dto.LoanStatus,
            Case = dto.Case,
        };
        
        return model;
    }
}