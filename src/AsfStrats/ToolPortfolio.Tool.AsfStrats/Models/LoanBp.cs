using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.AsfStrats.Models;

[ToolTable(Name = "BP")]
public class LoanBp
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan ID")]
    public string LoanId { get; init; }
    
    [ToolField(Header = "Documentation Type")]
    public string DocumentationType { get; set; }

    [ToolField(Header = "Qualifying Primary Borrower Type")]
    public string QualifyingPrimaryBorrowerType { get; set; }

    [ToolField(Header = "Vested Business Entity Type")]
    public string? VestedBusinessEntityType { get; set; }

    [ToolField(Header = "Personal Guaranty")]
    public string? PersonalGuaranty { get; set; }

    [ToolField(Header = "Lease In Place Flag")]
    public string? LeaseInPlaceFlag { get; set; }

    [ToolField(Header = "TPR Provider")]
    public string TprProvider { get; set; }

#pragma warning disable  CS8618

    #endregion
    
    #region IEquatable

    public bool Equals(LoanBp? other)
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
        return Equals((LoanBp)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();
    
    #endregion

    public override string ToString() => LoanId;
}