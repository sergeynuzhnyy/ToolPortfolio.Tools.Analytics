using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.AsfToPortfolio.Models;

[ToolTable(Name = "SUP")]
public class LoanSup : IEquatable<LoanSup>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan ID")] 
    public string LoanId { get; init; } = null!;
    
    [ToolField(Header = "Document Level")]
    public string DocumentLevel { get; set; }
    
    [ToolField(Header = "Borrower Originator Citizenship Designation")]
    public string BorrowerOriginatorCitizenshipDesignation { get; set; }
    
    [ToolField(Header = "TPR DSCR")]
    public decimal TprDscr { get; set; }
    
#pragma warning disable  CS8618

    #endregion
    
    #region IEquatable
    
    public bool Equals(LoanSup? other)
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
        return Equals((LoanSup)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();

    #endregion

    public override string ToString() => LoanId;
}