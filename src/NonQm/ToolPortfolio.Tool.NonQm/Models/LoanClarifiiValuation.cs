using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.NonQm.Models;

[ToolTable(Name = "Valuation Report", TitleFirstColumnMainHeader = ["Loan ID"])]
public class LoanClarifiiValuation : IEquatable<LoanClarifiiValuation>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan ID")]
    public string LoanId { get; init; }

    [ToolField(Header = "Investor Loan ID")]
    public string InvestorLoanId { get; init; }
    
    [ToolField(Header = "Value for LTV")]
    public decimal ValueForLtv { get; set; }
    
#pragma warning disable  CS8618

    #endregion
    
    #region IEquatable

    public bool Equals(LoanClarifiiValuation? other)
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
        return Equals((LoanClarifiiValuation)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();
    
    #endregion

    public override string ToString() => LoanId;
}