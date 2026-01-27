using ToolPortfolio.Contracts.Attributes;
using ToolPortfolio.Contracts.Models;

namespace ToolPortfolio.Tool.Levels.Models;

[ToolTable(Name = "ASF")]
public class LoanAsf : IEquatable<LoanAsf>
{
#pragma warning disable  CS8618

    [ToolField(Header = "Loan Number")] public string LoanId { get; init; } = null!;

    [ToolField(Header = "Interest Paid Through Date")]
    public DateTime InterestPaidThroughDate { get; set; }

    [ToolField(Header = "Occupancy")] public int Occupancy { get; set; }

    [ToolField(Header = "Property Type")] public int PropertyType { get; set; }

    [ToolField(Header = "Loan Purpose")] public int LoanPurpose { get; set; }

    [ToolField(Header = "Borrower Asset Verification Level")]
    public int BorrowerAssetVerificationLevel { get; set; }

    [ToolField(Header = "Co Borrower Asset Verification Level")]
    public int? CoBorrowerAssetVerificationLevel { get; set; }

    [ToolField(Header = "Original Loan Amount")]
    public decimal OriginalLoanAmount { get; set; }

    [ToolField(Header = "Current Loan Amount")]
    public decimal CurrentLoanAmount { get; set; }

    [ToolField(Header = "Original Interest Rate")]
    public decimal OriginalInterestRate { get; set; }

    [ToolField(Header = "Current Interest Rate")]
    public decimal CurrentInterestRate { get; set; }

    [ToolField(Header = "Amortization Type")]
    public int AmortizationType { get; set; }

    [ToolField(Header = "Gross Margin")] public decimal? GrossMargin { get; set; }

    [ToolField(Header = "Initial Fixed Rate Period")]
    public int? InitialFixedRatePeriod { get; set; }

    [ToolField(Header = "Lifetime Maximum Rate Ceiling")]
    public decimal? LifetimeMaximumRateCeiling { get; set; }

    [ToolField(Header = "Lifetime Minimum Rate Floor")]
    public decimal? LifetimeMinimumRateFloor { get; set; }

    [ToolField(Header = "Origination Date")]
    [DataInputFormat(Format = "yyyyMMdd")]
    public DateTime OriginationDate { get; set; }

    [ToolField(Header = "First Payment Date of Loan")]
    [DataInputFormat(Format = "yyyyMMdd")]
    public DateTime FirstPaymentDateOfLoan { get; set; }

    [ToolField(Header = "Original Amortization Term")]
    public int OriginalAmortizationTerm { get; set; }

    [ToolField(Header = "Original Term to Maturity")]
    public int OriginalTermToMaturity { get; set; }

    [ToolField(Header = "Original Interest Only Term")]
    public int OriginalInterestOnlyTerm { get; set; }

    [ToolField(Header = "Lien Position")] public int LienPosition { get; set; }

    [ToolField(Header = "Heloc Indicator")]
    public int HelocIndicator { get; set; }

    [ToolField(Header = "Negative Amortization Limit")]
    public string? NegativeAmortizationLimit { get; set; }

    [ToolField(Header = "Initial Negative Amortization Recast Period")]
    public string? InitialNegativeAmortizationRecastPeriod { get; set; }

    [ToolField(Header = "Mortgage Insurance Company Name")]
    public int MortgageInsuranceCompanyName { get; set; }

    [ToolField(Header = "Mortgage Insurance Percent")]
    public decimal? MortgageInsurancePercent { get; set; }

    [ToolField(Header = "MI Lender or Borrower Paid")]
    public int? MiLenderOrBorrowerPaid { get; set; }

    [ToolField(Header = "Postal Code")] public string PostalCode { get; set; }

    [ToolField(Header = "State")] public string State { get; set; }

    [ToolField(Header = "Updated FICO as of", ComparerHeader = DataComparer.StartsWith)]
    public int? UpdatedFico { get; set; }

    [ToolIgnore] public DateTime? UpdatedFicoDate { get; set; }

    [ToolField(Header = "Senior Loan Amounts")]
    public decimal? SeniorLoanAmounts { get; set; }

    [ToolField(Header = "Junior Mortgage Balance")]
    public decimal? JuniorMortgageBalance { get; set; }

    [ToolField(Header = "Most Recent 12 Month Pay History")]
    public string MostRecent12MonthPayHistory { get; set; }

    [ToolField(Header = "Sales Price")] public decimal? SalesPrice { get; set; }

    [ToolField(Header = "Original Appraised Property Value")]
    public decimal OriginalAppraisedPropertyValue { get; set; }

    [ToolField(Header = "Original Property Valuation Date")]
    [DataInputFormat(Format = "yyyyMMdd")]
    public DateTime OriginalPropertyValuationDate { get; set; }

    [ToolField(Header = "Most Recent Property Value")]
    public decimal? MostRecentPropertyValue { get; set; }

    [ToolField(Header = "Most Recent Property Valuation Type")]
    public int? MostRecentPropertyValuationType { get; set; }

    [ToolField(Header = "Most Recent Property Valuation Date")]
    [DataInputFormat(Format = "yyyyMMdd")]
    public DateTime? MostRecentPropertyValuationDate { get; set; }

    [ToolField(Header = "Liquid Cash Reserves")]
    public decimal LiquidCashReserves { get; set; }

    [ToolField(Header = "Current Payment Amount Due")]
    public decimal CurrentPaymentAmountDue { get; set; }

    [ToolField(Header = "Originator DTI")] public decimal OriginatorDti { get; set; }

    [ToolField(Header = "Covered High Cost Loan Indicator")]
    public int? CoveredHighCostLoanIndicator { get; set; }

    [ToolField(Header = "Total Origination and Discount Points in Dollars")]
    public decimal? TotalOriginationAndDiscountPointsInDollars { get; set; }

    [ToolField(Header = "Primary Borrower ID")]
    public string PrimaryBorrowerId { get; set; }

    [ToolField(Header = "Total Number of Borrowers")]
    public int TotalNumberOfBorrowers { get; set; }

    [ToolField(Header = "TPR Provider")]
    public string TprProvider { get; set; }

#pragma warning restore CS8618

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

    public override string ToString() => LoanId;
}