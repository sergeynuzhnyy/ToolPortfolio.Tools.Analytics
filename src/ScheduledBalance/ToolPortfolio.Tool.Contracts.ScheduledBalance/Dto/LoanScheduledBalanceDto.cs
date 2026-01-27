using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.Contracts.ScheduledBalance.Dto;

public class LoanScheduledBalanceDto
{
    #region Properties
    
#pragma warning disable  CS8618
    
    [ToolField(Header = "LoanID", Order = 1)]
    public string LoanID { get; set; }
    
    [ToolField(Header = "OriginalAmt", Order = 2)]
    public decimal OriginalAmt { get; set; }
    
    [ToolField(Header = "PrincipalBal", Order = 3)]
    public decimal PrincipalBal { get; set; }
    
    [ToolField(Header = "Current vs Original UPB", Order = 4)]
    public decimal CurrentVSOriginalUPB { get; set; }
    
    [ToolField(Header = "Current vs Scheduled", Order = 5)]
    public decimal CurrentVSScheduled { get; set; }
    
    [ToolField(Header = "Current PI", Order = 6)]
    public decimal CurrentPI { get; set; }
    
    [ToolField(Header = "Current Interest Rate", Order = 7)]
    public decimal CurrentInterestRate { get; set; }
    
    [ToolField(Header = "Scheduled UPB as of Date", Order = 8)]
    public decimal ScheduledUPBOfDate { get; set; }
    
    [ToolField(Header = "1st Pmt Due To Note", Order = 9)]
    public DateTime FirstPmtDueToNote { get; set; }
    
    [ToolField(Header = "Actual Next Due Date", Order = 10)]
    public DateTime ActualNextDueDate { get; set; }
    
    [ToolField(Header = "Current Maturity Date", Order = 11)]
    public DateTime CurrentMaturityDate { get; set; }
    
    [ToolField(Header = "Original Term", Order = 12)]
    public int OriginalTerm { get; set; }
    
    [ToolField(Header = "Interest Paid Through Cutoff Date", Order = 13)]
    public DateTime InterestPaidThroughCutoffDate { get; set; }
    
    [ToolField(Header = "Next Due Date", Order = 14)]
    public DateTime NextDueDate { get; set; }
    
    [ToolField(Header = "Current Account Status", Order = 15)]
    public string CurrentAccountStatus { get; set; }
    
    [ToolField(Header = "Pay History", Order = 16)]
    public string PayHistory { get; set; }
    
    [ToolField(Header = "Length of Pay History without Last Month", Order = 17)]
    public int LengthPayHistoryWithoutLastMonth { get; set; }
    
    [ToolField(Header = "Warning", Order = 18)]
    public string? Warning { get; set; }
    
    [ToolField(Header = "Loan Status", Order = 19)]
    public string LoanStatus { get; set; }
    
    [ToolField(Header = "Case", Order = 20)]
    public string Case { get; set; }
    
#pragma warning disable  CS8618

    #endregion
}