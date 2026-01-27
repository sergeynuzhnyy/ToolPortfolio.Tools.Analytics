using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.AsfStrats.Models;

[ToolTable(Name = "ASF")]
public class LoanAsf : IEquatable<LoanAsf>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan Number")] 
    public string LoanId { get; init; }
    
    [ToolField(Header = "Amortization Type")]
    public int AmortizationType { get; set; }

    [ToolField(Header = "Original Term to Maturity")]
    public int OriginalTermToMaturity { get; set; }

    [ToolField(Header = "Original Interest Only Term")]
    public int OriginalInterestOnlyTerm { get; set; }

    [ToolField(Header = "Current Payment Status")]
    public string CurrentPaymentStatus { get; set; }

    [ToolField(Header = "Most Recent 12 Month Pay History")]
    public string MostRecent12MonthPayHistory { get; set; }

    [ToolField(Header = "Original Loan Amount")]
    public decimal OriginalLoanAmount { get; set; }

    [ToolField(Header = "Senior Loan Amounts")]
    public decimal? SeniorLoanAmounts { get; set; }

    [ToolField(Header = "Junior Mortgage Balance")]
    public decimal? JuniorMortgageBalance { get; set; }

    [ToolField(Header = "Current Loan Amount")]
    public decimal CurrentLoanAmount { get; set; }

    [ToolField(Header = "Current Interest Rate")]
    public decimal CurrentInterestRate { get; set; }

    [ToolField(Header = "Original Appraised Property Value")]
    public decimal OriginalAppraisedPropertyValue { get; set; }

    [ToolField(Header = "Originator DTI")]
    public decimal OriginatorDti { get; set; }

    [ToolField(Header = "First Payment Date of Loan")]
    [DataInputFormat(Format = "yyyyMMdd")]
    public DateTime FirstPaymentDateOfLoan { get; set; }

    [ToolField(Header = "Interest Paid Through Date")]
    public DateTime InterestPaidThroughDate { get; set; }

    [ToolField(Header = "Origination Date")]
    [DataInputFormat(Format = "yyyyMMdd")]
    public DateTime? OriginationDate { get; set; }

    [ToolField(Header = "Lien Position")]
    public int LienPosition { get; set; }

    [ToolField(Header = "Occupancy")]
    public int Occupancy { get; set; }

    [ToolField(Header = "Property Type")]
    public int PropertyType { get; set; }

    [ToolField(Header = "Loan Purpose")]
    public int LoanPurpose { get; set; }

    [ToolField(Header = "Self Employment Flag")]
    public int SelfEmploymentFlag { get; set; }

    [ToolField(Header = "State")]
    public string State { get; set; }

    [ToolField(Header = "City")]
    public string City { get; set; }

    [ToolField(Header = "Initial Fixed Rate Period")]
    public int? InitialFixedRatePeriod { get; set; }

    [ToolField(Header = "Index Type")]
    public int? IndexType { get; set; }

    [ToolField(Header = "Gross Margin")]
    public decimal? GrossMargin { get; set; }

    [ToolField(Header = "Initial Interest Rate Cap Change Up")]
    public decimal? InitialInterestRateCapChangeUp { get; set; }

    [ToolField(Header = "Subsequent Interest Rate Change Down")]
    public decimal? SubsequentInterestRateChangeDown { get; set; }

    [ToolField(Header = "Lifetime Maximum Rate Ceiling")]
    public decimal? LifetimeMaximumRateCeiling { get; set; }

    [ToolField(Header = "Lifetime Minimum Rate Floor")]
    public decimal? LifetimeMinimumRateFloor { get; set; }

    [ToolField(Header = "Subsequent Interest Rate Reset Period")]
    public int? SubsequentInterestRateResetPeriod { get; set; }

    [ToolField(Header = "Channel")]
    public int Channel { get; set; }

    [ToolField(Header = "Forbearance Status")]
    public string ForbearanceStatus { get; set; }

    [ToolField(Header = "Prepayment Penalty Calculation")]
    public int PrepaymentPenaltyCalculation { get; set; }

    [ToolField(Header = "Prepayment Penalty Total Term")]
    public int? PrepaymentPenaltyTotalTerm { get; set; }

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