using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.AsfStrats.Models;

[ToolTable(Name = "Valuation Report", TitleFirstColumnMainHeader = ["Loan ID"])]
public class LoanMissionValuation : IEquatable<LoanMissionValuation>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan ID")]
    public string LoanId { get; init; }
    
    [ToolField(Header = "Value for LTV")]
    public decimal ValueForLtv { get; set; }
    
#pragma warning disable  CS8618

    #endregion
    
    #region IEquatable

    public bool Equals(LoanMissionValuation? other)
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
        return Equals((LoanMissionValuation)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();
    
    #endregion

    public override string ToString() => LoanId;
}