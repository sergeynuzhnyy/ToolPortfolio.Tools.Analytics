using ToolPortfolio.Shared.Extensions;
using Math = System.Math;

namespace ToolPortfolio.Tool.AsfStrats.Models;

internal class LoanStrats : IEquatable<LoanStrats>
{
    #region Properties
    
#pragma warning disable  CS8618

    public string LoanId { get; init; }
    public decimal ValueForLtv { get; set; }

    
    // ASF
    public int AmortizationType { get; set; }
    public int OriginalTermToMaturity { get; set; }
    public int OriginalInterestOnlyTerm { get; set; }
    public string CurrentPaymentStatus { get; set; }
    public string MostRecent12MonthPayHistory { get; set; }
    public decimal OriginalLoanAmount { get; set; }
    public decimal SeniorLoanAmounts { get; set; }
    public decimal JuniorMortgageBalance { get; set; }
    public decimal CurrentLoanAmount { get; set; }
    public decimal CurrentInterestRate { get; set; }
    public decimal OriginalAppraisedPropertyValue { get; set; }
    public decimal OriginatorDti { get; set; }
    public DateTime FirstPaymentDateOfLoan { get; set; }
    public DateTime InterestPaidThroughDate { get; set; }
    public DateTime? OriginationDate { get; set; }
    public int LienPosition { get; set; }
    public int Occupancy { get; set; }
    public int PropertyType { get; set; }
    public int LoanPurpose { get; set; }
    public int SelfEmploymentFlag { get; set; }
    public string State { get; set; }
    public string City { get; set; }
    public int? InitialFixedRatePeriod { get; set; }
    public int? IndexType { get; set; }
    public decimal? GrossMargin { get; set; }
    public decimal? InitialInterestRateCapChangeUp { get; set; }
    public decimal? SubsequentInterestRateChangeDown { get; set; }
    public decimal? LifetimeMaximumRateCeiling { get; set; }
    public decimal? LifetimeMinimumRateFloor { get; set; }
    public int? SubsequentInterestRateResetPeriod { get; set; }
    public int Channel { get; set; }
    public string ForbearanceStatus { get; set; }
    public int PrepaymentPenaltyCalculation { get; set; }
    public int? PrepaymentPenaltyTotalTerm { get; set; }
    public string TprProvider { get; set; }


    // SUP
    public decimal? QualifyingCreditScore { get; set; }
    public decimal? TprDscr { get; set; }
    public string DocumentLevel { get; set; }
    public string BorrowerOriginatorCitizenshipDesignation { get; set; }
    public string? CoBorrowerOriginatorCitizenshipDesignation { get; set; }
    public string? CoBorrower2OriginatorCitizenshipDesignation { get; set; }
    public string? CoBorrower3OriginatorCitizenshipDesignation { get; set; }
    public string TilaStatus { get; set; }
    public string OriginatorName { get; set; }
    public string GuidelineAuthor { get; set; }
    public string GuidelineVersion { get; set; }


    // BP
    public string? DocumentationType { get; set; }
    public string? QualifyingPrimaryBorrowerType { get; set; }
    public string? VestedBusinessEntityType { get; set; }
    public string? PersonalGuaranty { get; set; }
    public string? LeaseInPlaceFlag { get; set; }

#pragma warning disable  CS8618


    // Calculated Properties

    public decimal Ltv => Math.Round(OriginalLoanAmount / ValueForLtv * 100, 3);
    
    public decimal Cltv => Math.Round((OriginalLoanAmount + SeniorLoanAmounts + JuniorMortgageBalance) / ValueForLtv * 100, 3);
    
    public int Seasoning => Math.Max(0, InterestPaidThroughDate.DateDifferenceInMonth(FirstPaymentDateOfLoan) + 1);
    
    public int? MonthsToNextRateResetForArms => InitialFixedRatePeriod - Seasoning;
    
    public int? PrepaymentChargeRemaining => !PrepaymentPenaltyTotalTerm.HasValue ? null
        : FirstPaymentDateOfLoan.AddMonths(PrepaymentPenaltyTotalTerm.Value).DateDifferenceInMonth(InterestPaidThroughDate) - 1 > PrepaymentPenaltyTotalTerm.Value
            ? PrepaymentPenaltyTotalTerm
            : Math.Max(0, FirstPaymentDateOfLoan.AddMonths(PrepaymentPenaltyTotalTerm.Value).DateDifferenceInMonth(InterestPaidThroughDate) - 1);
    
    public string BorrowersCitizenship =>
        BorrowerOriginatorCitizenshipDesignation.Equals("Foreign National", StringComparison.InvariantCultureIgnoreCase)
        || CoBorrowerOriginatorCitizenshipDesignation?.Equals("Foreign National", StringComparison.InvariantCultureIgnoreCase) == true
        || CoBorrower2OriginatorCitizenshipDesignation?.Equals("Foreign National", StringComparison.InvariantCultureIgnoreCase) == true
        || CoBorrower3OriginatorCitizenshipDesignation?.Equals("Foreign National", StringComparison.InvariantCultureIgnoreCase) == true
            ? "Foreign National"
            : BorrowerOriginatorCitizenshipDesignation.Equals("Non Permanent Resident Alien", StringComparison.InvariantCultureIgnoreCase)
              || CoBorrowerOriginatorCitizenshipDesignation?.Equals("Non Permanent Resident Alien", StringComparison.InvariantCultureIgnoreCase) == true
              || CoBorrower2OriginatorCitizenshipDesignation?.Equals("Non Permanent Resident Alien", StringComparison.InvariantCultureIgnoreCase) == true
              || CoBorrower3OriginatorCitizenshipDesignation?.Equals("Non Permanent Resident Alien", StringComparison.InvariantCultureIgnoreCase) == true
                ? "Non Permanent Resident Alien"
                : BorrowerOriginatorCitizenshipDesignation.Equals("Permanent Resident Alien", StringComparison.InvariantCultureIgnoreCase)
                  || CoBorrowerOriginatorCitizenshipDesignation?.Equals("Permanent Resident Alien", StringComparison.InvariantCultureIgnoreCase) == true
                  || CoBorrower2OriginatorCitizenshipDesignation?.Equals("Permanent Resident Alien", StringComparison.InvariantCultureIgnoreCase) == true
                  || CoBorrower3OriginatorCitizenshipDesignation?.Equals("Permanent Resident Alien", StringComparison.InvariantCultureIgnoreCase) == true
                    ? "Permanent Resident Alien"
                    : BorrowerOriginatorCitizenshipDesignation.Equals("US Citizen", StringComparison.InvariantCultureIgnoreCase)
                      || CoBorrowerOriginatorCitizenshipDesignation?.Equals("US Citizen", StringComparison.InvariantCultureIgnoreCase) == true
                      || CoBorrower2OriginatorCitizenshipDesignation?.Equals("US Citizen", StringComparison.InvariantCultureIgnoreCase) == true
                      || CoBorrower3OriginatorCitizenshipDesignation?.Equals("US Citizenl", StringComparison.InvariantCultureIgnoreCase) == true
                        ? "US Citizen"
                        : "";

    #endregion

    #region IEquatable

    public bool Equals(LoanStrats? other)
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
        return Equals((LoanStrats)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();

    #endregion
    
    #region Constructors
    
    public LoanStrats() { }
    public LoanStrats(
        LoanAsf loanAsf, 
        LoanSup loanSup, 
        LoanBp? loanBp,
        LoanMaxwellValuation? loanMaxwellValuation, 
        LoanMissionValuation? loanMissionValuation, 
        LoanOpusValuation? loanOpusValuation, 
        LoanClarifiiValuation? loanClarifiiValuation)
    {
        LoanId = loanAsf.LoanId;

        if (LoanId.IsNullOrWhiteSpace())
        {
            throw new Exception($"[Loan Strats] The property ‘{nameof(LoanId)}’ is empty");
        }
            
        // ASF
        AmortizationType = loanAsf.AmortizationType;
        OriginalTermToMaturity = loanAsf.OriginalTermToMaturity;
        OriginalInterestOnlyTerm = loanAsf.OriginalInterestOnlyTerm;
        CurrentPaymentStatus = loanAsf.CurrentPaymentStatus;
        MostRecent12MonthPayHistory = loanAsf.MostRecent12MonthPayHistory;
        OriginalLoanAmount = loanAsf.OriginalLoanAmount;
        SeniorLoanAmounts = loanAsf.SeniorLoanAmounts ?? 0;
        JuniorMortgageBalance = loanAsf.JuniorMortgageBalance ?? 0;
        CurrentLoanAmount = loanAsf.CurrentLoanAmount;
        CurrentInterestRate = loanAsf.CurrentInterestRate;
        OriginalAppraisedPropertyValue = loanAsf.OriginalAppraisedPropertyValue;
        OriginatorDti = loanAsf.OriginatorDti;
        FirstPaymentDateOfLoan = loanAsf.FirstPaymentDateOfLoan;
        InterestPaidThroughDate = loanAsf.InterestPaidThroughDate;
        OriginationDate = loanAsf.OriginationDate;
        LienPosition = loanAsf.LienPosition;
        Occupancy = loanAsf.Occupancy;
        PropertyType = loanAsf.PropertyType;
        LoanPurpose = loanAsf.LoanPurpose;
        SelfEmploymentFlag = loanAsf.SelfEmploymentFlag;
        State = loanAsf.State;
        City = loanAsf.City;
        InitialFixedRatePeriod = loanAsf.InitialFixedRatePeriod;
        IndexType = loanAsf.IndexType;
        GrossMargin = loanAsf.GrossMargin;
        InitialInterestRateCapChangeUp = loanAsf.InitialInterestRateCapChangeUp;
        SubsequentInterestRateChangeDown = loanAsf.SubsequentInterestRateChangeDown;
        LifetimeMaximumRateCeiling = loanAsf.LifetimeMaximumRateCeiling;
        LifetimeMinimumRateFloor = loanAsf.LifetimeMinimumRateFloor;
        SubsequentInterestRateResetPeriod = loanAsf.SubsequentInterestRateResetPeriod;
        Channel = loanAsf.Channel;
        ForbearanceStatus = loanAsf.ForbearanceStatus;
        PrepaymentPenaltyCalculation = loanAsf.PrepaymentPenaltyCalculation;
        PrepaymentPenaltyTotalTerm = loanAsf.PrepaymentPenaltyTotalTerm;
        TprProvider = loanAsf.TprProvider;
            
        // SUP
        QualifyingCreditScore = loanSup.QualifyingCreditScore;
        TprDscr = loanSup.TprDscr;
        DocumentLevel = loanSup.DocumentLevel;
        BorrowerOriginatorCitizenshipDesignation = loanSup.BorrowerOriginatorCitizenshipDesignation;
        CoBorrowerOriginatorCitizenshipDesignation = loanSup.CoBorrowerOriginatorCitizenshipDesignation;
        CoBorrower2OriginatorCitizenshipDesignation = loanSup.CoBorrower2OriginatorCitizenshipDesignation;
        CoBorrower3OriginatorCitizenshipDesignation = loanSup.CoBorrower3OriginatorCitizenshipDesignation;
        TilaStatus = loanSup.TilaStatus;
        OriginatorName = loanSup.OriginatorName;
        GuidelineAuthor = loanSup.GuidelineAuthor;
        GuidelineVersion = loanSup.GuidelineVersion;
            
        // BP
        DocumentationType = loanBp?.DocumentationType;
        QualifyingPrimaryBorrowerType = loanBp?.QualifyingPrimaryBorrowerType;
        VestedBusinessEntityType = loanBp?.VestedBusinessEntityType;
        PersonalGuaranty = loanBp?.PersonalGuaranty;
        LeaseInPlaceFlag = loanBp?.LeaseInPlaceFlag;

        ValueForLtv = loanMaxwellValuation?.ValueForLtv
                      ?? loanMissionValuation?.ValueForLtv
                      ?? loanOpusValuation?.ValueForLtv
                      ?? loanClarifiiValuation?.ValueForLtv
                      ?? throw new Exception("Value for LTV is missing.");
    }
    
    #endregion
}