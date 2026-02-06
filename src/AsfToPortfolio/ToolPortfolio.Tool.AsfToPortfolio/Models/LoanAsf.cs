using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.AsfToPortfolio.Models;

[ToolTable(Name = "ASF")]
public class LoanAsf : IEquatable<LoanAsf>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan Number")] 
    public string LoanId { get; init; }

    [ToolField(Header = "Original Loan Amount")] 
    public decimal OriginalLoanAmount { get; set; }

    [ToolField(Header = "Senior Loan Amounts")]
    public decimal? SeniorLoanAmounts { get; set; }

    [ToolField(Header = "Junior Mortgage Balance")]
    public decimal? JuniorMortgageBalance { get; set; }

    [ToolField(Header = "Current Loan Amount")]
    public decimal CurrentLoanAmount { get; set; }

    [ToolField(Header = "State")]
    public string State { get; set; }
    
    [ToolField(Header = "Postal Code")]
    public string PostalCode { get; set; }

    [ToolField(Header = "Original LTV")] 
    public decimal OriginalLtv { get; set; }

    [ToolField(Header = "Original CLTV")]
    public decimal OriginalCltv { get; set; }

    [ToolField(Header = "Most Recent Primary Borrower FICO")]
    public int? MostRecentPrimaryBorrowerFico { get; set; }
    
    [ToolField(Header = "Current Interest Rate")]
    public decimal CurrentInterestRate { get; set; }

    [ToolField(Header = "First Payment Date of Loan")]
    [DataInputFormat(Format = "yyyyMMdd")]
    public DateTime FirstPaymentDateOfLoan { get; set; }

    [ToolField(Header = "Interest Paid Through Date")]
    public DateTime InterestPaidThroughDate { get; set; }
    
    [ToolField(Header = "Occupancy")]
    public int Occupancy { get; set; }
    
    [ToolField(Header = "Loan Purpose")]
    public int LoanPurpose { get; set; }
    
    [ToolField(Header = "Channel")]
    public int Channel { get; set; }
    
    [ToolField(Header = "Originator DTI")]
    public decimal OriginatorDti { get; set; }
    
    [ToolField(Header = "Lien Position")]
    public int LienPosition { get; set; }
    
    [ToolField(Header = "TPR Provider")]
    public string TprProvider { get; set; }
    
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