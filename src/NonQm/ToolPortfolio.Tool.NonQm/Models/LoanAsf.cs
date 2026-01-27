using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.NonQm.Models;

[ToolTable(Name = "ASF", TitleFirstColumnMainHeader = ["Loan Number"])]
public class LoanAsf : IEquatable<LoanAsf>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan Number")] 
    public string LoanId { get; set; }

    [ToolField(Header = "Original Loan Amount")] 
    public decimal OriginalLoanAmount { get; set; }

    [ToolField(Header = "Senior Loan Amounts")]
    public decimal? SeniorLoanAmounts { get; set; }

    [ToolField(Header = "Junior Mortgage Balance")]
    public decimal? JuniorMortgageBalance { get; set; }
    
#pragma warning disable  CS8618

    #endregion
    
    #region IEquatable

    public bool Equals(LoanAsf? other)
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
        return Equals((LoanAsf)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();
    
    #endregion

    public override string ToString() => LoanId;
}