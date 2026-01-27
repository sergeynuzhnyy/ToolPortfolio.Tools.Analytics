using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.Levels.Models;

[ToolTable(Name = "SUP")]
public class LoanSup : IEquatable<LoanSup>
{
#pragma warning disable  CS8618

    [ToolField(Header = "Loan ID")] 
    public string LoanId { get; init; } = null!;
    
    [ToolField(Header = "Originator Name")]
    public string OriginatorName { get; set; }
    
    [ToolField(Header = "Document Level")]
    public string DocumentLevel { get; set; }
    
    [ToolField(Header = "Qualifying Credit Score")]
    public int? QualifyingCreditScore { get; set; }
    
    [ToolField(Header = "Borrower Employment Indicator")]
    public string BorrowerEmploymentIndicator { get; set; }
    
    [ToolField(Header = "Co Borrower Employment Indicator")]
    public string? CoBorrowerEmploymentIndicator { get; set; }
    
    [ToolField(Header = "Loan Program")]
    public string LoanProgram { get; set; }
    
    [ToolField(Header = "Borrower # of Months Income Validated WVOE")]
    public int BorrowerOfMonthsIncomeValidatedWvoe { get; set; }
    
    [ToolField(Header = "CoBorrower # of Months Income Validated WVOE")]
    public int CoBorrowerOfMonthsIncomeValidatedWvoe { get; set; }
    
    [ToolField(Header = "Borrower Years of W2s/1099")]
    public int? BorrowerYearsOfW2s1099 { get; set; }
    
    [ToolField(Header = "CoBorrower Years of W2s/1099")]
    public int? CoBorrowerYearsOfW2s1099 { get; set; }
    
    [ToolField(Header = "DSCR Flag")]
    public string DscrFlag { get; set; }
    
    [ToolField(Header = "TPR DSCR")]
    public decimal TprDscr { get; set; }
    
    [ToolField(Header = "TILA Status")]
    public string TilaStatus { get; set; }
    
    [ToolField(Header = "Borrower Originator Citizenship Designation")]
    public string BorrowerOriginatorCitizenshipDesignation { get; set; }
    
    [ToolField(Header = "Co Borrower Originator Citizenship Designation")]
    public string? CoBorrowerOriginatorCitizenshipDesignation { get; set; }
    
    [ToolField(Header = "Co Borrower Photo Identification Type")]
    public string? CoBorrowerPhotoIdentificationType { get; set; }
    
    [ToolField(Header = "Borrower Verified Citizenship Designation")]
    public string BorrowerVerifiedCitizenshipDesignation { get; set; }
    
    [ToolField(Header = "Co Borrower Verified Citizenship Designation")]
    public string? CoBorrowerVerifiedCitizenshipDesignation { get; set; }
    
    [ToolField(Header = "Co Borrower Individual Tax Identification Number (ITIN)?")]
    public string? CoBorrowerIndividualTaxIdentificationNumber { get; set; }
    
    [ToolField(Header = "Most Recent Bankruptcy Discharge Date")]
    public DateTime? MostRecentBankruptcyDischargeDate { get; set; }
    
    [ToolField(Header = "Most Recent Foreclosure Date")]
    public DateTime? MostRecentForeclosureDate { get; set; }
    
    [ToolField(Header = "Most Recent Short Sale Date")]
    public DateTime? MostRecentShortSaleDate { get; set; }
    
    [ToolField(Header = "Most Recent Deed in Lieu Date")]
    public DateTime? MostRecentDeedInLieuDate { get; set; }
    
    [ToolField(Header = "ATR QM Total Points and Fees Audit")]
    public decimal? AtrQmTotalPointsAndFeesAudit { get; set; }

    [ToolField(Header = "TPR Provider")]
    public string TprProvider { get; set; }

#pragma warning restore CS8618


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

    public override string ToString() => LoanId;
}