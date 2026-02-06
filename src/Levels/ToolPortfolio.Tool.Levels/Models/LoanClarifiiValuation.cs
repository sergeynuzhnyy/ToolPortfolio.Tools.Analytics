using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.Levels.Models;

[ToolTable(Name = "Valuation Report", TitleFirstColumnMainHeader = ["Loan ID"])]
public class LoanClarifiiValuation : IEquatable<LoanClarifiiValuation>
{
#pragma warning disable  CS8618

    [ToolField(Header = "Investor Loan ID")]
    public string LoanId { get; init; }
    
    [ToolField(Header = "Total Adjusted Prior Purchase Price")]
    public decimal? TotalAdjustedPriorPurchasePrice { get; set; }

    [ToolField(Header = "Value for LTV")]
    public decimal ValueForLtv { get; set; }

#pragma warning restore CS8618
    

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

    public override string ToString() => LoanId;
}