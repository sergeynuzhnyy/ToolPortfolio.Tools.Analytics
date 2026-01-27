using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanServicing : IEquatable<LoanServicing>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "LoanID")]
    public string LoanId { get; set; }
    
    [ToolField(Header = "Scheduled UPB as of Date")]
    public decimal ScheduledUpb { get; set; }
    
    [ToolField(Header = "Interest Paid Through Cutoff Date")]
    public DateTime InterestPaidThroughCutoffDate { get; set; }
    
    [ToolField(Header = "Current Account Status")]
    public string CurrentAccountStatus { get; set; }
    
    [ToolField(Header = "Pay History")]
    public string PayHistory { get; set; }
    
#pragma warning disable  CS8618

    #endregion

    
    #region IEquatable
    
    public bool Equals(LoanServicing? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return LoanId == other.LoanId;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((LoanServicing)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();

    #endregion
    
    public override string ToString() => LoanId;
}