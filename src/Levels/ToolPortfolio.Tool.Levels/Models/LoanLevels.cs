using ToolPortfolio.Contracts.Attributes;
using ToolPortfolio.Shared.Extensions;

namespace ToolPortfolio.Tool.Levels.Models;

[ToolTable(Name = "LEVELS")]
[MainStyle(FontSize = 9)]
[HeaderStyle]
[ValueStyle]
public class LoanLevels : IEquatable<LoanLevels>
{
    #region Properties

#pragma warning disable  CS8618

    [ToolField(Header = "Loan_ID_Number", Order = 1)]
    public string LoanIdNumber { get; init; }

    [ToolField(Header = "Loan_Group", Order = 2)]
    public int LoanGroup { get; set; }

    [ToolField(Header = "Cut_Off_Date", Order = 3)]
    [DataOutputFormat(Format = "dd-MMM-yyyy")]
    public DateTime CutOffDate { get; set; }

    [ToolField(Header = "Originator_of_Loan", Order = 4)]
    public string OriginatorOfLoan { get; set; }

    [ToolField(Header = "Servicer_of_Loan", Order = 5)]
    public string ServicerOfLoan { get; set; }

    [ToolField(Header = "Occupancy", Order = 6)]
    public string Occupancy { get; set; }

    [ToolField(Header = "Property_Type", Order = 7)]
    public string PropertyType { get; set; }

    [ToolField(Header = "Loan_Purpose", Order = 8)]
    public string LoanPurpose { get; set; }

    [ToolField(Header = "Self_Employment_Flag", Order = 9)]
    public string SelfEmploymentFlag { get; set; }

    [ToolField(Header = "Documentation_Type", Order = 10)]
    public string DocumentationType { get; set; }

    [ToolField(Header = "Length_of_Income_Verification", Order = 11)]
    public int? LengthOfIncomeVerification { get; set; }

    [ToolField(Header = "Asset_Down_Payment_Verification", Order = 12)]
    public int AssetDownPaymentVerification { get; set; }

    [ToolField(Header = "Original_Loan_Amount", Order = 13)]
    [DataOutputFormat(Format = "0.00")]
    public decimal OriginalLoanAmount { get; set; }

    [ToolField(Header = "Current_Loan_Balance", Order = 14)]
    [DataOutputFormat(Format = "0.00")]
    public decimal CurrentLoanBalance { get; set; }

    [ToolField(Header = "Original_Interest_Rate", Order = 15)]
    [DataOutputFormat(Format = "0.000")]
    public decimal OriginalInterestRate { get; set; }

    [ToolField(Header = "Current_Interest_Rate", Order = 16)]
    [DataOutputFormat(Format = "0.000")]
    public decimal CurrentInterestRate { get; set; }

    [ToolField(Header = "Amortization_Type", Order = 17)]
    public string AmortizationType { get; set; }

    [ToolField(Header = "Margin", Order = 18)]
    public decimal? Margin { get; set; }

    [ToolField(Header = "Initial_Fixed_Rate_Period", Order = 19)]
    public int? InitialFixedRatePeriod { get; set; }

    [ToolField(Header = "Lifetime_Maximum_Rate", Order = 20)]
    public decimal? LifetimeMaximumRate { get; set; }

    [ToolField(Header = "Lifetime_Minimum_Rate", Order = 21)]
    public decimal? LifetimeMinimumRate { get; set; }

    [ToolField(Header = "Origination_Date", Order = 22)]
    [DataOutputFormat(Format = "dd-MMM-yyyy")]
    public DateTime OriginationDate { get; set; }

    [ToolField(Header = "First_Payment_Date", Order = 23)]
    [DataOutputFormat(Format = "dd-MMM-yyyy")]
    public DateTime FirstPaymentDate { get; set; }

    [ToolField(Header = "Original_Amortization_Term", Order = 24)]
    public int OriginalAmortizationTerm { get; set; }

    [ToolField(Header = "Original_Term_to_Maturity", Order = 25)]
    public int OriginalTermToMaturity { get; set; }

    [ToolField(Header = "Original_Interest_Only_Term", Order = 26)]
    public int OriginalInterestOnlyTerm { get; set; }

    [ToolField(Header = "HELOC_Indicator", Order = 27)]
    public string HelocIndicator { get; set; }

    [ToolField(Header = "HELOC_Maximum_Draw_Amount", Order = 28)]
    public string? HelocMaximumDrawAmount { get; set; }

    [ToolField(Header = "HELOC_Draw_Period", Order = 29)]
    public string? HelocDrawPeriod { get; set; }

    [ToolField(Header = "Option_ARM_Indicator", Order = 30)]
    public string? OptionArmIndicator { get; set; }

    [ToolField(Header = "Negative_Amortization_Limit", Order = 31)]
    public string? NegativeAmortizationLimit { get; set; }

    [ToolField(Header = "Negative_Amortization_Period", Order = 32)]
    public string? NegativeAmortizationPeriod { get; set; }

    [ToolField(Header = "Mortgage_Insurance_Company_Name", Order = 33)]
    public string? MortgageInsuranceCompanyName { get; set; }

    [ToolField(Header = "Mortgage_Insurance_Percent", Order = 34)]
    public decimal? MortgageInsurancePercent { get; set; }

    [ToolField(Header = "Mortgage_Insurance_Type", Order = 35)]
    public string? MortgageInsuranceType { get; set; }

    [ToolField(Header = "Mortgage_Insurance_Company_Issuer_Credit_Rating", Order = 36)]
    public int? MortgageInsuranceCompanyIssuerCreditRating { get; set; }

    [ToolField(Header = "Claims_Adjustment_Category", Order = 37)]
    public string? ClaimsAdjustmentCategory { get; set; }

    [ToolField(Header = "Postal_Code", Order = 38)]
    public string PostalCode { get; set; }

    [ToolField(Header = "CBSA_Code", Order = 39)]
    public string? CbsaCode { get; set; }

    [ToolField(Header = "State_Code", Order = 40)]
    public string StateCode { get; set; }

    [ToolField(Header = "Original_FICO_Score", Order = 41)]
    public int OriginalFicoScore { get; set; }

    [ToolField(Header = "Most_Recent_FICO_Score", Order = 42)]
    public int? MostRecentFicoScore { get; set; }

    [ToolField(Header = "Most_Recent_FICO_Score_Date", Order = 43)]
    [DataOutputFormat(Format = "dd-MMM-yyyy")]
    public DateTime? MostRecentFicoScoreDate { get; set; }

    [ToolField(Header = "Borrower_Residency_Status", Order = 44)]
    public string? BorrowerResidencyStatus { get; set; }

    [ToolField(Header = "Lien_Position", Order = 45)]
    public int LienPosition { get; set; }

    [ToolField(Header = "Senior_Loan_Amount", Order = 46)]
    [DataOutputFormat(Format = "0.00")]
    public decimal? SeniorLoanAmount { get; set; }

    [ToolField(Header = "Junior_Mortgage_Balance", Order = 47)]
    [DataOutputFormat(Format = "0.00")]
    public decimal? JuniorMortgageBalance { get; set; }

    [ToolField(Header = "Most_Recent_24_Month_Payment_History", Order = 48)]
    public string MostRecent24MonthPaymentHistory { get; set; }

    [ToolField(Header = "Sales_Price", Order = 49)]
    [DataOutputFormat(Format = "0.00")]
    public decimal? SalesPrice { get; set; }

    [ToolField(Header = "Original_Appraised_Property_Value", Order = 50)]
    [DataOutputFormat(Format = "0.00")]
    public decimal OriginalAppraisedPropertyValue { get; set; }

    [ToolField(Header = "Original_Property_Valuation_Type", Order = 51)]
    public string OriginalPropertyValuationType { get; set; }

    [ToolField(Header = "Original_Property_Valuation_Date", Order = 52)]
    [DataOutputFormat(Format = "dd-MMM-yyyy")]
    public DateTime OriginalPropertyValuationDate { get; set; }

    [ToolField(Header = "Most_Recent_Property_Value", Order = 53)]
    public decimal? MostRecentPropertyValue { get; set; }

    [ToolField(Header = "Most_Recent_Property_Valuation_Type", Order = 54)]
    public string? MostRecentPropertyValuationType { get; set; }

    [ToolField(Header = "Most_Recent_Property_Valuation_Date", Order = 55)]
    [DataOutputFormat(Format = "dd-MMM-yyyy")]
    public DateTime? MostRecentPropertyValuationDate { get; set; }

    [ToolField(Header = "Months_Reserves_at_Closing", Order = 56)]
    public int MonthsReservesAtClosing { get; set; }

    [ToolField(Header = "Originator_DTI_Ratio", Order = 57)]
    [DataOutputFormat(Format = "0.00")]
    public decimal OriginatorDtiRatio { get; set; }

    [ToolField(Header = "dscr_indicator", Order = 58)]
    public string DscrIndicator { get; set; }

    [ToolField(Header = "Debt_Service_Coverage_Ratio", Order = 59)]
    public decimal? DebtServiceCoverageRatio { get; set; }

    [ToolField(Header = "Anti_Predatory_Lending_Category", Order = 60)]
    public string AntiPredatoryLendingCategory { get; set; }

    [ToolField(Header = "Truth_in_Lending_Act_Status", Order = 61)]
    public string TruthInLendingActStatus { get; set; }

    [ToolField(Header = "Total_Origination_and_Discount_Points", Order = 62)]
    public decimal? TotalOriginationAndDiscountPoints { get; set; }

    [ToolField(Header = "Credit_Grade", Order = 63)]
    public string CreditGrade { get; set; }

    [ToolField(Header = "Property_Valuation_Grade", Order = 64)]
    public string PropertyValuationGrade { get; set; }

    [ToolField(Header = "Regulatory_Compliance_Grade", Order = 65)]
    public string RegulatoryComplianceGrade { get; set; }

    [ToolField(Header = "Servicer_Advancing", Order = 66)]
    public string ServicerAdvancing { get; set; }

    [ToolField(Header = "Length_of_Servicer_Advancing", Order = 67)]
    public int LengthOfServicerAdvancing { get; set; }

    [ToolField(Header = "Primary_Borrower_ID_Number", Order = 68)]
    public string PrimaryBorrowerIdNumber { get; set; }

    [ToolField(Header = "Outstanding_Escrow_Advances", Order = 69)]
    public string? OutstandingEscrowAdvances { get; set; }

    [ToolField(Header = "Outstanding_Corporate_Advances", Order = 70)]
    public string? OutstandingCorporateAdvances { get; set; }

    [ToolField(Header = "Outstanding_PandI_Advances", Order = 71)]
    public string? OutstandingPandIAdvances { get; set; }

    [ToolField(Header = "Total_Number_of_Borrowers", Order = 72)]
    public int TotalNumberOfBorrowers { get; set; }

    [ToolField(Header = "Bankruptcy_Discharge_Date", Order = 73)]
    [DataOutputFormat(Format = "dd-MMM-yyyy")]
    public DateTime? BankruptcyDischargeDate { get; set; }

    [ToolField(Header = "Foreclosure_Sale_Date", Order = 74)]
    [DataOutputFormat(Format = "dd-MMM-yyyy")]
    public DateTime? ForeclosureSaleDate { get; set; }

    [ToolField(Header = "Short_Sale_Date", Order = 75)]
    [DataOutputFormat(Format = "dd-MMM-yyyy")]
    public DateTime? ShortSaleDate { get; set; }

    [ToolField(Header = "Deed_in_Lieu_Date", Order = 76)]
    [DataOutputFormat(Format = "dd-MMM-yyyy")]
    public DateTime? DeedInLieuDate { get; set; }

    [ToolField(Header = "Modification_Flag", Order = 77)]
    public string ModificationFlag { get; set; }

    [ToolField(Header = "Loan_Modification_Type", Order = 78)]
    public string? LoanModificationType { get; set; }

    [ToolField(Header = "Modification_First_Payment_Date", Order = 79)]
    public string? ModificationFirstPaymentDate { get; set; }

    [ToolField(Header = "Total_Deferred_Balance", Order = 80)]
    public string? TotalDeferredBalance { get; set; }

    [ToolField(Header = "Forgiven_Principal_Amount", Order = 81)]
    public string? ForgivenPrincipalAmount { get; set; }

    [ToolField(Header = "Modification_DTI_Ratio", Order = 82)]
    public string? ModificationDtiRatio { get; set; }

    [ToolField(Header = "Pre_Modification_Amortization_Type", Order = 83)]
    public string? PreModificationAmortizationType { get; set; }

    [ToolField(Header = "Pre_Modification_Original_Amortization_Term", Order = 84)]
    public string? PreModificationOriginalAmortizationTerm { get; set; }

    [ToolField(Header = "Pre_Modification_Original_Interest_Only_Term", Order = 85)]
    public string? PreModificationOriginalInterestOnlyTerm { get; set; }

    [ToolField(Header = "Pre_Modification_Original_Term_to_Maturity", Order = 86)]
    public string? PreModificationOriginalTermToMaturity { get; set; }

    [ToolField(Header = "Pre_Modification_Length_of_Income_Verification", Order = 87)]
    public string? PreModificationLengthOfIncomeVerification { get; set; }

    [ToolField(Header = "Pre_Modification_Documentation_Type", Order = 88)]
    public string? PreModificationDocumentationType { get; set; }

    [ToolField(Header = "Pre_Modification_Maximum_Rate", Order = 89)]
    public string? PreModificationMaximumRate { get; set; }

    [ToolField(Header = "Pre_Modification_Senior_Loan_Amount", Order = 90)]
    public string? PreModificationSeniorLoanAmount { get; set; }

    [ToolField(Header = "Pre_Modification_Junior_Mortgage_Balance", Order = 91)]
    public string? PreModificationJuniorMortgageBalance { get; set; }

    [ToolField(Header = "Notes", Order = 92)]
    public string? Notes { get; set; }

#pragma warning disable  CS8618

    #endregion

    #region IEquatable

    public bool Equals(LoanLevels? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return LoanIdNumber == other.LoanIdNumber;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((LoanLevels)obj);
    }

    public override int GetHashCode() => LoanIdNumber.GetHashCode();

    #endregion

    public LoanLevels()
    {
    }

    public LoanLevels(
        LoanAsf loanAsf, 
        LoanSup loanSup, 
        LoanMaxwellGrading? loanMaxGr,
        LoanMaxwellValuation? loanMaxVal, 
        LoanMissionGrading? loanMisGr, 
        LoanMissionValuation? loanMisVal, 
        LoanOpusGrading? loanOpusGr, 
        LoanOpusValuation? loanOpusVal, 
        LoanClarifiiGrading? loanClarifiiGr, 
        LoanClarifiiValuation? loanClarifiiVal)
    {
        LoanIdNumber = loanAsf.LoanId;
        LoanGroup = 1;
        CutOffDate = loanAsf.InterestPaidThroughDate;
        OriginatorOfLoan = loanSup.OriginatorName;
        ServicerOfLoan = "A&D Mortgage LLC";
        Occupancy = loanAsf.Occupancy switch
        {
            1 => "P",
            2 => "S",
            3 => "I",
            _ => throw new Exception(
                $"['ASF'.'Loan ID' = '{LoanIdNumber}'] Unknown value '{nameof(loanAsf.Occupancy)}' = '{loanAsf.Occupancy}'")
        };
        PropertyType = loanAsf.PropertyType switch
        {
            1 or 8 or 12 => "01",
            6 or 7 => "02",
            2 => "03",
            3 or 4 => "04",
            13 => "05",
            14 or 15 => "06",
            _ => "98"
        };
        LoanPurpose = loanAsf.LoanPurpose switch
        {
            1 or 2 or 3 => "C",
            4 or 8 or 9 => "R",
            6 or 7 or 10 => "P",
            _ => throw new Exception(
                $"['ASF'.'Loan ID' = '{LoanIdNumber}'] Unknown value '{nameof(loanAsf.LoanPurpose)}' = '{loanAsf.LoanPurpose}'")
        };
        SelfEmploymentFlag =
            loanSup.DocumentLevel.EqualsIgnoreCase("Debt Service Coverage Ratio")
            || loanSup.DocumentLevel.EqualsIgnoreCase("Asset Depletion – Debt Ratio Calculation")
            || loanSup.DocumentLevel.EqualsIgnoreCase("Asset Depletion – Total Asset Calculation")
                ? "05"
                : loanSup.BorrowerEmploymentIndicator.EqualsIgnoreCase("Self-Employed")
                  || loanSup.CoBorrowerEmploymentIndicator.EqualsIgnoreCase("Self-Employed")
                  || loanSup.BorrowerEmploymentIndicator.EqualsIgnoreCase("Self Employed")
                  || loanSup.CoBorrowerEmploymentIndicator.EqualsIgnoreCase("Self Employed")
                    ? "01"
                    : loanSup.DocumentLevel.EqualsIgnoreCase("12 Month Bank Statement")
                      || loanSup.DocumentLevel.EqualsIgnoreCase("24 Month Bank Statement")
                        ? "01"
                        : "04";
        DocumentationType =
            loanSup.DocumentLevel.EndsWithIgnoreCase("Full Doc")
            || loanSup.DocumentLevel.EqualsIgnoreCase("Retirement Income Doc Verified")
            || loanSup.DocumentLevel.StartsWithIgnoreCase("W")
            || loanSup.DocumentLevel.StartsWithIgnoreCase("1099")
            || loanSup.DocumentLevel.EqualsIgnoreCase("Foreign Income")
                ? "F"
                : loanSup.DocumentLevel.EndsWithIgnoreCase("P&L")
                  || loanSup.DocumentLevel.StartsWithIgnoreCase("12")
                  || loanSup.DocumentLevel.StartsWithIgnoreCase("24")
                  || loanSup.DocumentLevel.StartsWithIgnoreCase("CPA")
                    ? "A"
                    : loanSup.DocumentLevel.EqualsIgnoreCase("Debt Service Coverage Ratio")
                      || loanSup.DocumentLevel.EndsWithIgnoreCase("DSCR")
                      || loanSup.DocumentLevel.StartsWithIgnoreCase("Asset")
                      || loanSup.DocumentLevel.EqualsIgnoreCase("Other")
                        ? "O"
                        : throw new Exception($"['SUP'.'Loan ID' = '{LoanIdNumber}'] Unknown value '{nameof(loanSup.DocumentLevel)}' = '{loanAsf.LoanPurpose}'");
        LengthOfIncomeVerification =
            loanSup.DocumentLevel.EqualsIgnoreCase("Debt Service Coverage Ratio")
            || loanSup.DocumentLevel.EndsWithIgnoreCase("DSCR")
            || loanSup.DocumentLevel.StartsWithIgnoreCase("Asset")
            || loanSup.DocumentLevel.EqualsIgnoreCase("Other")
                ? null
                : loanSup.DocumentLevel.EqualsIgnoreCase("2YR Full Doc")
                  || loanSup.DocumentLevel.EqualsIgnoreCase("2Y Full Doc")
                  || loanSup.DocumentLevel.StartsWithIgnoreCase("24")
                  || loanSup.DocumentLevel.EqualsIgnoreCase("2YR Business P&L")
                  || loanSup.DocumentLevel.EqualsIgnoreCase("2Y Business P&L")
                  || loanSup.DocumentLevel.EqualsIgnoreCase("2Y CPA P&L")
                  || ((loanSup.DocumentLevel.EqualsIgnoreCase("Written Verification of Employment")
                       || loanSup.DocumentLevel.EqualsIgnoreCase("WVOE"))
                      && Math.Max(loanSup.BorrowerOfMonthsIncomeValidatedWvoe,
                          loanSup.CoBorrowerOfMonthsIncomeValidatedWvoe) >= 24)
                  || ((loanSup.DocumentLevel.StartsWithIgnoreCase("1099")
                       || loanSup.DocumentLevel.StartsWithIgnoreCase("W2"))
                      && Math.Max(loanSup.BorrowerYearsOfW2s1099 ?? 0,
                          loanSup.CoBorrowerYearsOfW2s1099 ?? 0) >= 2)
                    ? 3
                    : loanSup.DocumentLevel.EqualsIgnoreCase("1YR Full Doc")
                      || loanSup.DocumentLevel.EqualsIgnoreCase("1Y Full Doc")
                      || loanSup.DocumentLevel.EqualsIgnoreCase("Full Doc")
                      || loanSup.DocumentLevel.StartsWithIgnoreCase("12")
                      || loanSup.DocumentLevel.EqualsIgnoreCase("1YR Business P&L")
                      || loanSup.DocumentLevel.EqualsIgnoreCase("1Y Business P&L")
                      || loanSup.DocumentLevel.EqualsIgnoreCase("1Y CPA P&L")
                      || loanSup.DocumentLevel.EqualsIgnoreCase("Business P&L")
                      || loanSup.DocumentLevel.EqualsIgnoreCase("CPA Proffit and Loss")
                      || ((loanSup.DocumentLevel.EqualsIgnoreCase("Written Verification of Employment")
                           || loanSup.DocumentLevel.EqualsIgnoreCase("WVOE"))
                          && Math.Max(loanSup.BorrowerOfMonthsIncomeValidatedWvoe,
                              loanSup.CoBorrowerOfMonthsIncomeValidatedWvoe) >= 12
                          && Math.Max(loanSup.BorrowerOfMonthsIncomeValidatedWvoe,
                              loanSup.CoBorrowerOfMonthsIncomeValidatedWvoe) < 24)
                      || ((loanSup.DocumentLevel.StartsWithIgnoreCase("1099")
                           || loanSup.DocumentLevel.StartsWithIgnoreCase("W2"))
                          && Math.Max(loanSup.BorrowerYearsOfW2s1099 ?? 0,
                              loanSup.CoBorrowerYearsOfW2s1099 ?? 0) >= 1
                          && Math.Max(loanSup.BorrowerYearsOfW2s1099 ?? 0,
                              loanSup.CoBorrowerYearsOfW2s1099 ?? 0) < 2)
                        ? 2
                        : ((loanSup.DocumentLevel.EqualsIgnoreCase("Written Verification of Employment")
                            || loanSup.DocumentLevel.EqualsIgnoreCase("WVOE"))
                           && Math.Max(loanSup.BorrowerOfMonthsIncomeValidatedWvoe,
                               loanSup.CoBorrowerOfMonthsIncomeValidatedWvoe) >= 12)
                          || ((loanSup.DocumentLevel.StartsWithIgnoreCase("1099")
                               || loanSup.DocumentLevel.StartsWithIgnoreCase("W2"))
                              && Math.Max(loanSup.BorrowerYearsOfW2s1099 ?? 0,
                                  loanSup.CoBorrowerYearsOfW2s1099 ?? 0) < 1)
                          || loanSup.DocumentLevel.EqualsIgnoreCase("Retirement Income Doc Verified")
                            ? 1
                            : loanSup.LoanProgram.StartsWithIgnoreCase("NQM: Fo")
                              || loanSup.DocumentLevel.EqualsIgnoreCase("CPA Verified")
                              || loanSup.DocumentLevel.EqualsIgnoreCase("Foreign Income")
                                ? 3
                                : 0;
        AssetDownPaymentVerification = Math.Max(loanAsf.BorrowerAssetVerificationLevel,
            loanAsf.CoBorrowerAssetVerificationLevel ?? 0);
        OriginalLoanAmount = loanAsf.OriginalLoanAmount;
        CurrentLoanBalance = loanAsf.CurrentLoanAmount;
        OriginalInterestRate = loanAsf.OriginalInterestRate * 100;
        CurrentInterestRate = loanAsf.CurrentInterestRate * 100;
        AmortizationType = loanAsf.AmortizationType == 1 ? "F" : "A";
        Margin = loanAsf.GrossMargin * 100;
        InitialFixedRatePeriod = loanAsf.InitialFixedRatePeriod;
        LifetimeMaximumRate = loanAsf.LifetimeMaximumRateCeiling * 100;
        LifetimeMinimumRate = loanAsf.LifetimeMinimumRateFloor * 100;
        OriginationDate = loanAsf.OriginationDate;
        FirstPaymentDate = loanAsf.FirstPaymentDateOfLoan;
        OriginalAmortizationTerm = loanAsf.OriginalAmortizationTerm;
        OriginalTermToMaturity = loanAsf.OriginalTermToMaturity;
        OriginalInterestOnlyTerm = loanAsf.OriginalInterestOnlyTerm;
        HelocIndicator = loanAsf.HelocIndicator == 0 ? "N" : "";
        HelocMaximumDrawAmount = null;
        HelocDrawPeriod = null;
        OptionArmIndicator = loanAsf.AmortizationType == 2 ? "N" : null;
        NegativeAmortizationLimit = loanAsf.NegativeAmortizationLimit;
        NegativeAmortizationPeriod = loanAsf.InitialNegativeAmortizationRecastPeriod;
        MortgageInsuranceCompanyName = loanAsf.MortgageInsuranceCompanyName == 0
            ? null
            : "Arch Mortgage Insurance Company";
        MortgageInsurancePercent = loanAsf.MortgageInsurancePercent * 100;
        MortgageInsuranceType = loanAsf.MiLenderOrBorrowerPaid switch
        {
            1 => "01",
            2 => "02",
            _ => null
        };
        MortgageInsuranceCompanyIssuerCreditRating = loanAsf.MortgageInsuranceCompanyName == 0 ? null : 5;
        ClaimsAdjustmentCategory = loanAsf.MortgageInsuranceCompanyName == 0 ? null : "CA2";
        PostalCode = loanAsf.PostalCode.Split("-")[0];
        CbsaCode = null;
        StateCode = loanAsf.State;
        OriginalFicoScore = loanSup.QualifyingCreditScore ??
                            throw new Exception($"['SUP'.'Loan ID' = '{LoanIdNumber}'] Missing '{nameof(loanSup.QualifyingCreditScore)}'");
        MostRecentFicoScore = loanAsf.UpdatedFico;
        MostRecentFicoScoreDate = loanAsf.UpdatedFicoDate;
        BorrowerResidencyStatus =
            (loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("US Citizen")
             || loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Permanent Resident Alien")
             || loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Permanent Non-US Citizen"))
            && (loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("US Citizen")
                || loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Permanent Resident Alien")
                || loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Permanent Non-US Citizen")
                || string.IsNullOrWhiteSpace(loanSup.CoBorrowerPhotoIdentificationType))
            && (loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("US Citizen")
                || loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("Permanent Resident Alien")
                || loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("Permanent Non-US Citizen"))
            && (loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("US Citizen")
                || loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("Permanent Resident Alien")
                || loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("Permanent Non-US Citizen")
                || string.IsNullOrWhiteSpace(loanSup.CoBorrowerIndividualTaxIdentificationNumber))
                ? "01"
                : ((loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Non Permanent Resident Alien")
                    || loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Foreign National")
                    || loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                        "Non-Permanent Non-US Citizen"))
                   && (loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("US Citizen")
                       || loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                           "Permanent Resident Alien")
                       || loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                           "Permanent Non-US Citizen")))
                  || ((loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("Non Permanent Resident Alien")
                       || loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("Foreign National")
                       || loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                           "Non-Permanent Non-US Citizen"))
                      && (loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("US Citizen")
                          || loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                              "Permanent Resident Alien")
                          || loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                              "Permanent Non-US Citizen")))
                    ? "02"
                    : ((loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("US Citizen")
                        || loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                            "Permanent Resident Alien")
                        || loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                            "Permanent Non-US Citizen"))
                       && (loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Foreign National")
                           || loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                               "Non Permanent Resident Alien")
                           || loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                               "Non-Permanent Non-US Citizen")))
                      || ((loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("US Citizen")
                           || loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                               "Permanent Resident Alien")
                           || loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                               "Permanent Non-US Citizen"))
                          && (loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("Foreign National")
                              || loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                                  "Non Permanent Resident Alien")
                              || loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                                  "Non-Permanent Non-US Citizen")
                              || loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                                  "Undocumented Non-US Citizen")))
                        ? "03"
                        : ((loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Foreign National")
                            || loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                                "Non Permanent Resident Alien")
                            || loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                                "Non-Permanent Non-US Citizen")
                            || loanSup.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                                "Undocumented Non-US Citizen"))
                           && (loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Foreign National")
                               || loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                                   "Non Permanent Resident Alien")
                               || loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                                   "Non-Permanent Non-US Citizen")
                               || loanSup.CoBorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase(
                                   "Undocumented Non-US Citizen")
                               || string.IsNullOrWhiteSpace(loanSup.CoBorrowerOriginatorCitizenshipDesignation)))
                          || ((loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("Foreign National")
                               || loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                                   "Non Permanent Resident Alien")
                               || loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                                   "Non-Permanent Non-US Citizen")
                               || loanSup.BorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                                   "Undocumented Non-US Citizen"))
                              && (loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase("Foreign National")
                                  || loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                                      "Non Permanent Resident Alien")
                                  || loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                                      "Non-Permanent Non-US Citizen")
                                  || loanSup.CoBorrowerVerifiedCitizenshipDesignation.EqualsIgnoreCase(
                                      "Undocumented Non-US Citizen")
                                  || string.IsNullOrWhiteSpace(loanSup.CoBorrowerVerifiedCitizenshipDesignation)))
                            ? "04"
                            : null;
        LienPosition = loanAsf.LienPosition;
        SeniorLoanAmount = loanAsf.SeniorLoanAmounts;
        JuniorMortgageBalance = loanAsf.JuniorMortgageBalance;
        MostRecent24MonthPaymentHistory =
            24 - loanAsf.MostRecent12MonthPayHistory.Length <= 0
                ? loanAsf.MostRecent12MonthPayHistory[^24..]
                : string.Concat(new string('7', 24 - loanAsf.MostRecent12MonthPayHistory.Length),
                    loanAsf.MostRecent12MonthPayHistory);
        SalesPrice = loanAsf.SalesPrice;
        OriginalAppraisedPropertyValue =
            loanMisVal is not null && loanMisVal.ValueForLtv == (loanMisVal.TotalAdjustedPriorPurchasePrice ?? 0)
                ? loanMisVal.TotalAdjustedPriorPurchasePrice ?? 0
                : loanMaxVal is not null && loanMaxVal.ValueForLtv == (loanMaxVal.TotalAdjustedPriorPurchasePrice ?? 0)
                    ? loanMaxVal.TotalAdjustedPriorPurchasePrice ?? 0
                    : loanOpusVal is not null && loanOpusVal.ValueForLtv == (loanOpusVal.TotalAdjustedPriorPurchasePrice ?? 0)
                        ? loanOpusVal.TotalAdjustedPriorPurchasePrice ?? 0
                        : loanClarifiiVal is not null && loanClarifiiVal.ValueForLtv == (loanClarifiiVal.TotalAdjustedPriorPurchasePrice ?? 0)
                            ? loanClarifiiVal.TotalAdjustedPriorPurchasePrice ?? 0
                    : loanAsf.OriginalAppraisedPropertyValue;
        OriginalPropertyValuationType = "03";
        OriginalPropertyValuationDate = loanAsf.OriginalPropertyValuationDate;
        MostRecentPropertyValue = loanAsf.MostRecentPropertyValue;
        MostRecentPropertyValuationType = loanAsf.MostRecentPropertyValuationType switch
        {
            7 => "07",
            9 => "09",
            10 => "10",
            98 => "03",
            _ => null
        };
        MostRecentPropertyValuationDate = loanAsf.MostRecentPropertyValuationDate;
        MonthsReservesAtClosing = (int)Math.Truncate(loanAsf.LiquidCashReserves / loanAsf.CurrentPaymentAmountDue);
        OriginatorDtiRatio = loanAsf.OriginatorDti * 100;
        DscrIndicator = loanSup.DscrFlag switch
        {
            "No" => "N",
            "Yes" => "Y",
            _ => throw new Exception($"['SUP'.'Loan ID' = '{LoanIdNumber}'] Unknown value '{nameof(loanSup.DscrFlag)}' = '{loanSup.DscrFlag}'")
        };
        DebtServiceCoverageRatio = loanSup.TprDscr == 0 ? null : loanSup.TprDscr;
        AntiPredatoryLendingCategory = loanAsf.CoveredHighCostLoanIndicator is null or 0 ? "N" : "Y";
        TruthInLendingActStatus = loanSup.TilaStatus switch
        {
            var s when s.StartsWithIgnoreCase("QM: S")
                       || s.StartsWithIgnoreCase("QM: APOR S") => "01",
            var s when s.StartsWithIgnoreCase("QM: R")
                       || s.StartsWithIgnoreCase("QM: APOR R")
                       || s.StartsWithIgnoreCase("QM: H") => "02",
            var s when s.StartsWithIgnoreCase("Non-QM") => "03",
            var s when s.StartsWithIgnoreCase("ATR") => "04",
            _ => "0"
        };
        TotalOriginationAndDiscountPoints = TruthInLendingActStatus.EqualsIgnoreCase("04")
            ? null
            : loanSup.AtrQmTotalPointsAndFeesAudit is null
                ? null
                : loanSup.AtrQmTotalPointsAndFeesAudit == 0
                    ? loanAsf.TotalOriginationAndDiscountPointsInDollars
                    : loanSup.AtrQmTotalPointsAndFeesAudit;

        CreditGrade = loanMisGr?.FinalCreditGrade
                      ?? loanMaxGr?.FinalCreditGrade
                      ?? loanOpusGr?.FinalCreditGrade
                      ?? loanClarifiiGr?.FinalCreditGrade
                      ?? throw new Exception($"['Loan ID' = '{LoanIdNumber}'] Credit grade is not defined");
        PropertyValuationGrade = loanMisGr?.FinalValuationGrade
                                 ?? loanMaxGr?.FinalValuationGrade
                                 ?? loanOpusGr?.FinalValuationGrade
                                 ?? loanClarifiiGr?.FinalValuationGrade
                                 ?? throw new Exception($"['Loan ID' = '{LoanIdNumber}'] Property valuation grade is not defined");
        RegulatoryComplianceGrade = loanMisGr?.FinalComplianceGrade
                                    ?? loanMaxGr?.FinalComplianceGrade
                                    ?? loanOpusGr?.FinalComplianceGrade
                                    ?? loanClarifiiGr?.FinalComplianceGrade
                                    ?? throw new Exception($"['Loan ID' = '{LoanIdNumber}'] Regulatory compliance grade is not defined");
        ServicerAdvancing = "B";
        LengthOfServicerAdvancing = 3;
        PrimaryBorrowerIdNumber = loanAsf.PrimaryBorrowerId;
        OutstandingEscrowAdvances = null;
        OutstandingCorporateAdvances = null;
        OutstandingPandIAdvances = null;
        TotalNumberOfBorrowers = loanAsf.TotalNumberOfBorrowers;
        BankruptcyDischargeDate = loanSup.MostRecentBankruptcyDischargeDate;
        ForeclosureSaleDate = loanSup.MostRecentForeclosureDate;
        ShortSaleDate = loanSup.MostRecentShortSaleDate;
        DeedInLieuDate = loanSup.MostRecentDeedInLieuDate;
        ModificationFlag = "N";
        LoanModificationType = null;
        ModificationFirstPaymentDate = null;
        TotalDeferredBalance = null;
        ForgivenPrincipalAmount = null;
        ModificationDtiRatio = null;
        PreModificationAmortizationType = null;
        PreModificationOriginalAmortizationTerm = null;
        PreModificationOriginalInterestOnlyTerm = null;
        PreModificationOriginalTermToMaturity = null;
        PreModificationLengthOfIncomeVerification = null;
        PreModificationDocumentationType = null;
        PreModificationMaximumRate = null;
        PreModificationSeniorLoanAmount = null;
        PreModificationJuniorMortgageBalance = null;
        Notes = null;
    }
}