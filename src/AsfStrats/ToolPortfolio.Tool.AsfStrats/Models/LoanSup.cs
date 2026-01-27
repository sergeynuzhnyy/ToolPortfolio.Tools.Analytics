using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.AsfStrats.Models;

[ToolTable(Name = "SUP")]
public class LoanSup : IEquatable<LoanSup>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan ID")] 
    public string LoanId { get; init; }

    [ToolField(Header = "Qualifying Credit Score")]
    public decimal? QualifyingCreditScore { get; set; }

    [ToolField(Header = "TPR DSCR")]
    public decimal TprDscr { get; set; }

    [ToolField(Header = "Document Level")]
    public string DocumentLevel { get; set; }

    [ToolField(Header = "Borrower Originator Citizenship Designation")]
    public string BorrowerOriginatorCitizenshipDesignation { get; set; }

    [ToolField(Header = "Co Borrower Originator Citizenship Designation")]
    public string? CoBorrowerOriginatorCitizenshipDesignation { get; set; }

    [ToolField(Header = "Co Borrower 2 Originator Citizenship Designation")]
    public string? CoBorrower2OriginatorCitizenshipDesignation { get; set; }

    [ToolField(Header = "Co Borrower 3 Originator Citizenship Designation")]
    public string? CoBorrower3OriginatorCitizenshipDesignation { get; set; }

    [ToolField(Header = "TILA Status")]
    public string TilaStatus { get; set; }

    [ToolField(Header = "Originator Name")]
    public string OriginatorName { get; set; }

    [ToolField(Header = "Guideline Author")]
    public string GuidelineAuthor { get; set; }

    [ToolField(Header = "Guideline Version")]
    public string GuidelineVersion { get; set; }

    [ToolField(Header = "TPR Provider")]
    public string TprProvider { get; set; }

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