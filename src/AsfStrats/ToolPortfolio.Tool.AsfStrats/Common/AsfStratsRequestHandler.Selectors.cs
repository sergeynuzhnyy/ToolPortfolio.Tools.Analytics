using ToolPortfolio.Contracts.Common;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.AsfStrats.Models;

namespace ToolPortfolio.Tool.AsfStrats.Common;

public partial class AsfStratsRequestHandler
{
    private Selector[] GetSelectors() =>
    [
        new("Product Type of the Mortgage Loans", "Product Type", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "15 Year Fully Amortizing Fixed", loan => loan is { AmortizationType: 1, OriginalTermToMaturity: 180, OriginalInterestOnlyTerm: 0 } },
            { "15 Year Fully Amortizing Fixed with 10 Year I/O", loan => loan is { AmortizationType: 1, OriginalTermToMaturity: 180, OriginalInterestOnlyTerm: 120 } },
            { "15 Year Fully Amortizing ARM", loan => loan is { AmortizationType: 2, OriginalTermToMaturity: 180, OriginalInterestOnlyTerm: 0 } },
            { "15 Year Fully Amortizing ARM with 10 Year I/O", loan => loan is { AmortizationType: 2, OriginalTermToMaturity: 180, OriginalInterestOnlyTerm: 120 } },
            
            { "20 Year Fully Amortizing Fixed", loan => loan is { AmortizationType: 1, OriginalTermToMaturity: 240, OriginalInterestOnlyTerm: 0 } },
            { "20 Year Fully Amortizing Fixed with 10 Year I/O", loan => loan is { AmortizationType: 1, OriginalTermToMaturity: 240, OriginalInterestOnlyTerm: 120 } },
            { "20 Year Fully Amortizing ARM", loan => loan is { AmortizationType: 2, OriginalTermToMaturity: 240, OriginalInterestOnlyTerm: 0 } },
            { "20 Year Fully Amortizing ARM with 10 Year I/O", loan => loan is { AmortizationType: 2, OriginalTermToMaturity: 240, OriginalInterestOnlyTerm: 120 } },
            
            { "25 Year Fully Amortizing Fixed", loan => loan is { AmortizationType: 1, OriginalTermToMaturity: 300, OriginalInterestOnlyTerm: 0 } },
            { "25 Year Fully Amortizing Fixed with 10 Year I/O", loan => loan is { AmortizationType: 1, OriginalTermToMaturity: 300, OriginalInterestOnlyTerm: 120 } },
            { "25 Year Fully Amortizing ARM", loan => loan is { AmortizationType: 2, OriginalTermToMaturity: 300, OriginalInterestOnlyTerm: 0 } },
            { "25 Year Fully Amortizing ARM with 10 Year I/O", loan => loan is { AmortizationType: 2, OriginalTermToMaturity: 300, OriginalInterestOnlyTerm: 120 } },
            
            { "30 Year Fully Amortizing Fixed", loan => loan is { AmortizationType: 1, OriginalTermToMaturity: 360, OriginalInterestOnlyTerm: 0 } },
            { "30 Year Fully Amortizing Fixed with 10 Year I/O", loan => loan is { AmortizationType: 1, OriginalTermToMaturity: 360, OriginalInterestOnlyTerm: 120 } },
            { "30 Year Fully Amortizing ARM", loan => loan is { AmortizationType: 2, OriginalTermToMaturity: 360, OriginalInterestOnlyTerm: 0 } },
            { "30 Year Fully Amortizing ARM with 10 Year I/O", loan => loan is { AmortizationType: 2, OriginalTermToMaturity: 360, OriginalInterestOnlyTerm: 120 } },
            
            { "40 Year Fully Amortizing Fixed", loan => loan is { AmortizationType: 1, OriginalTermToMaturity: 480, OriginalInterestOnlyTerm: 0 } },
            { "40 Year Fully Amortizing Fixed with 10 Year I/O", loan => loan is { AmortizationType: 1, OriginalTermToMaturity: 480, OriginalInterestOnlyTerm: 120 } },
            { "40 Year Fully Amortizing ARM", loan => loan is { AmortizationType: 2, OriginalTermToMaturity: 480, OriginalInterestOnlyTerm: 0 } },
            { "40 Year Fully Amortizing ARM with 10 Year I/O", loan => loan is { AmortizationType: 2, OriginalTermToMaturity: 480, OriginalInterestOnlyTerm: 120 } },
            
            { "Not Applicable", _ => true },
        }),

        new("MBA Delinquency Status of the Mortgage Loans", "MBA Delinquency Status", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Current", loan => loan.CurrentPaymentStatus.EqualsIgnoreCase("Current") },
            
            { "Not Applicable", _ => true },
        }),

        new("Historical Delinquency Status of the Mortgage Loans", "Historical Delinquency Status", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Never Delinquent", loan => loan.MostRecent12MonthPayHistory.All(c => c == '0' || c == '7') },
            { "30 Days MBA Delinquent Once", loan => loan.MostRecent12MonthPayHistory.Count(c => c == '1') == 1 && loan.MostRecent12MonthPayHistory.Replace("1", "").All(c => c == '0' || c == '7') },
            { "30 Days MBA Delinquent More than Once", loan => loan.MostRecent12MonthPayHistory.Count(c => c == '1') > 1 && loan.MostRecent12MonthPayHistory.Replace("1", "").All(c => c == '0' || c == '7') },
            { "60 Days MBA Delinquent Once or More", loan => loan.MostRecent12MonthPayHistory.Contains('2') },
            
            { "Not Applicable", _ => true },
        }),

        new("Interest Rate Type of the Mortgage Loans", "Interest Rate Type", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Fixed Rate", loan => loan.AmortizationType == 1 },
            { "Adjustable Rate", loan => loan.AmortizationType == 2 },
            
            { "Not Applicable", _ => true },
        }),

        new("Original Stated Principal Balance of the Mortgage Loans", "Range of Original Stated Principal Balances ($)", false, Enumerable.Range(0, 2_000_001)
            .Where(i => i <= 1_000_000 ? i % 50_000 == 0 : i % 250_000 == 0)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>(
                i == 2_000_000
                    ? $"{i + 0.01m:#,0.00} or Greater"
                    : $"{i + 0.01m:#,0.00} - {i + (i < 1_000_000 ? 50_000 : 250_000):#,0.00}",

                 loan => i == 2_000_000
                    ? loan.OriginalLoanAmount > i
                    : loan.OriginalLoanAmount > i && loan.OriginalLoanAmount <= i + (i < 1_000_000 ? 50_000 : 250_000)
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Stated Principal Balance of the Mortgage Loans", "Range of Stated Principal Balances ($)", false, Enumerable.Range(0, 2_000_001)
            .Where(i => i <= 1_000_000 ? i % 50_000 == 0 : i % 250_000 == 0)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>(
                i == 2_000_000
                    ? $"{i + 0.01m:#,0.00} or Greater"
                    : $"{i + 0.01m:#,0.00} - {i + (i < 1_000_000 ? 50_000 : 250_000):#,0.00}",

                 loan => i == 2_000_000
                    ? loan.CurrentLoanAmount > i
                    : loan.CurrentLoanAmount > i && loan.CurrentLoanAmount <= i + (i < 1_000_000 ? 50_000 : 250_000)
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Mortgage Interest Rate of the Mortgage Loans", "Range of Mortgage Interest Rates (%)", false, Enumerable.Range(0, 21)
            .Select(i => i / 2.0m + 5)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                i switch
                {
                    15 => $"{i + 0.001m} or Greater",
                    _ => $"{i + 0.001m} - {i + 0.5m:#,0.000}"
                },

                loan => i switch
                {
                    15 => loan.CurrentInterestRate > i / 100m,
                    _ => loan.CurrentInterestRate > i / 100m && loan.CurrentInterestRate <= (i + 0.5m) / 100m
                }
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Original Loan-to-Value Ratio of the Mortgage Loans", "Range of Original Loan-to-Value Ratios (%)", false, Enumerable.Range(0, 95)
            .Where(i => i % 5 == 0)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>(
                i switch
                {
                    0 => "Less than or equal to 5.00",
                    95 => $"{i + 0.01m} or Greater",
                    _ => $"{i + 0.01m} - {i + 5:#,0.00}"
                },

                 loan => i switch
                 {
                     0 => loan.Ltv <= 5m,
                     95 => loan.Ltv > 95m,
                     _ => loan.Ltv > i && loan.Ltv <= i + 5
                 }
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Original Combined Loan-to-Value Ratio of the Mortgage Loans", "Range of Original Combined Loan-to-Value Ratios (%)", false, Enumerable.Range(0, 95)
            .Where(i => i % 5 == 0)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>(
                i switch
                {
                    0 => "Less than or equal to 5.00",
                    95 => $"{i + 0.01m} or Greater",
                    _ => $"{i + 0.01m} - {i + 5:#,0.00}"
                },

                 loan => i switch
                 {
                     0 => loan.Cltv <= 5m,
                     95 => loan.Cltv > 95m,
                     _ => loan.Cltv > i && loan.Cltv <= i + 5
                 }
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Original Appraisal Value of the Mortgage Loans", "Range of Original Appraisal Values ($)", false, Enumerable.Range(0, 4_000_001)
            .Where(i => i <= 1_000_000 ? i % 50_000 == 0 : i % 250_000 == 0)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>(
                i == 4_000_000
                    ? $"{i + 0.01m:#,0.00} or Greater"
                    : $"{i + 0.01m:#,0.00} - {i + (i < 1_000_000 ? 50_000 : 250_000):#,0.00}",

                 loan => i == 4_000_000
                    ? loan.OriginalAppraisedPropertyValue > i
                    : loan.OriginalAppraisedPropertyValue > i && loan.OriginalAppraisedPropertyValue <= i + (i < 1_000_000 ? 50_000 : 250_000)
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Origination Month and Year of the Mortgage Loans", "Origination Month and Year", false, new DateTime(2020, 01, 01).GetDatesFrom()
            .Select(date => new KeyValuePair<string, Func<LoanStrats, bool>>(date.ToString("MMM-yy"), loan => loan.OriginationDate.HasValue && loan.OriginationDate.Value.ToString("MMM-yy") == date.ToString("MMM-yy")))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Qualifying Borrower Credit Score of the Mortgage Loans", "Range of Qualifying Borrower Credit Scores", false, new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Not Available", loan => loan.QualifyingCreditScore is null or 0 },
            { "601 - 625", loan => loan.QualifyingCreditScore is > 600 and <= 625 },
            { "626 - 650", loan => loan.QualifyingCreditScore is > 625 and <= 650 },
            { "651 - 675", loan => loan.QualifyingCreditScore is > 650 and <= 675 },
            { "676 - 700", loan => loan.QualifyingCreditScore is > 675 and <= 700 },
            { "701 - 725", loan => loan.QualifyingCreditScore is > 700 and <= 725 },
            { "726 - 750", loan => loan.QualifyingCreditScore is > 725 and <= 750 },
            { "751 - 775", loan => loan.QualifyingCreditScore is > 750 and <= 775 },
            { "776 - 800", loan => loan.QualifyingCreditScore is > 775 and <= 800 },
            { "801 - 825", loan => loan.QualifyingCreditScore is > 800 and <= 825 },
            { "826 - 850", loan => loan.QualifyingCreditScore is > 825 and <= 850 },
            
            { "Not Applicable", _ => true },
        }),

        new("Original Term to Maturity of the Mortgage Loans", "Original Term to Maturity (Months)", false, new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "180", loan => loan.OriginalTermToMaturity == 180 },
            { "240", loan => loan.OriginalTermToMaturity == 240 },
            { "300", loan => loan.OriginalTermToMaturity == 300 },
            { "360", loan => loan.OriginalTermToMaturity == 360 },
            { "480", loan => loan.OriginalTermToMaturity == 480 },
            
            { "Not Applicable", _ => true },
        }),

        new("Maturity Month and Year of the Mortgage Loans", "Maturity Month and Year", false, DateTime.Now.AddYears(-1).GetDatesFrom(DateTime.Now.AddYears(41))
            .Select(date => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                date.ToString("MMM-yy"),
                loan => loan.FirstPaymentDateOfLoan.AddMonths(loan.OriginalTermToMaturity - 1).ToString("MMM-yy") == date.ToString("MMM-yy")
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))

            .ToDictionary()),

        new("Loan Age of the Mortgage Loans", "Loan Age (Months)", false, Enumerable.Range(0, 26)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                i != 25 ? i.ToString() : "25 or Greater",
                loan => i != 25 ? loan.Seasoning == i : loan.Seasoning >= 25
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))

            .ToDictionary()),

        new("Remaining Term to Maturity of the Mortgage Loans", "Range of Remaining Term to Maturity (Months)", false, Enumerable.Range(0, 480)
            .Where(i => i % 5 == 0)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                i == 0 
                    ? "Less than or equal to 5" 
                    : $"{(i + 1).ToString()} - {(i + 5).ToString()}",
                
                loan => i == 0 
                    ? loan.OriginalTermToMaturity - (Math.Max(-1, loan.InterestPaidThroughDate.DateDifferenceInMonth(loan.FirstPaymentDateOfLoan)) + 1m) <= 5
                    : loan.OriginalTermToMaturity - (Math.Max(-1, loan.InterestPaidThroughDate.DateDifferenceInMonth(loan.FirstPaymentDateOfLoan)) + 1m) > i
                        && loan.OriginalTermToMaturity - (Math.Max(-1, loan.InterestPaidThroughDate.DateDifferenceInMonth(loan.FirstPaymentDateOfLoan)) + 1m) <= i + 5
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Lien Position of the Mortgage Loans", "Lien Position", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "First Lien (No Known Second Lien)", loan => loan is { LienPosition: 1, JuniorMortgageBalance: 0 } },
            { "Second Lien", loan => loan.LienPosition == 2 },
            { "First Lien (With Second Lien not included in pool)", loan => loan is { LienPosition: 1, JuniorMortgageBalance: > 0 } },
            
            { "Not Applicable", _ => true },
        }),

        new("Occupancy Type of the Mortgage Loans", "Occupancy Type", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Owner-Occupied", loan => loan.Occupancy == 1 },
            { "Investment Property", loan => loan.Occupancy == 3 },
            { "Second Home", loan => loan.Occupancy == 2 },
            
            { "Not Applicable", _ => true },
        }),

        new("Property Type of the Mortgage Loans", "Property Type", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Single Family Detached", loan => loan.PropertyType == 1 },
            { "Planned Unit Development", loan => loan.PropertyType == 7 },
            { "Condominium", loan => loan.PropertyType is 3 or 4 },
            { "Two-to-Four Family", loan =>  loan.PropertyType is 13 or 14 or 15 },
            { "Single Family Attached", loan => loan.PropertyType == 12 },
            { "Mixed Use", loan => loan.PropertyType == 21 },
            { "5-10 Unit Multi-Family", loan => loan.PropertyType == 29 },
            { "Manufactured Housing", loan =>  loan.PropertyType is 9 or 10 or 11 },
            { "Condotel", loan => loan.PropertyType == 5 },
            { "Townhouse", loan => loan.PropertyType == 8 },

            { "Co-op", loan => loan.PropertyType == 2 },
            { "dPUD (PUD with \"de minimus\" monthly HOA dues", loan => loan.PropertyType == 6 },
            { "Anchored Retail", loan => loan.PropertyType == 16 },
            { "Healthcare", loan => loan.PropertyType == 17 },
            { "Hotel", loan => loan.PropertyType == 18 },
            { "Industrial", loan => loan.PropertyType == 19 },
            { "Land", loan => loan.PropertyType == 20 },
            { "Multi w/Minor Retail", loan => loan.PropertyType == 22 },
            { "Office", loan => loan.PropertyType == 23 },
            { "Regional Mall", loan => loan.PropertyType == 25 },
            { "School", loan => loan.PropertyType == 26 },
            { "Unanchored Retail", loan => loan.PropertyType == 27 },
            { "Warehouse", loan => loan.PropertyType == 28 },
            { "11-20 Unit Multi-Family", loan => loan.PropertyType == 30 },
            { "21-40 Unit Multi-Family", loan => loan.PropertyType == 31 },
            { "41-100 Unit Multi-Family", loan => loan.PropertyType == 32 },
            { "100+ Unit Multi-Family", loan => loan.PropertyType == 33 },
            { "Gas Station", loan => loan.PropertyType == 34 },
            { "Parking Lot", loan => loan.PropertyType == 35 },
            { "Religious Congregation Building", loan => loan.PropertyType == 36 },
            { "Other", loan => loan.PropertyType == 98 },
            { "Unavailable", loan => loan.PropertyType == 99 },
            
            { "Not Applicable", _ => true },
        }),

        new("Loan Purpose of the Mortgage Loans", "Loan Purpose", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Purchase", loan => loan.LoanPurpose is 6 or 7},
            { "Cash-out Refinance", loan => loan.LoanPurpose < 5 },
            { "Rate/Term Refinance", loan => loan.LoanPurpose > 7 },
            
            { "Not Applicable", _ => true },
        }),

        new("Borrower Employment Status of the Mortgage Loans", "Borrower Employment Status", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Not Applicable - DSCR Mortgage Loans",  loan =>  loan.DocumentLevel.StartsWithIgnoreCase("Debt Service ") },
            { "Self-Employed", loan => !loan.DocumentLevel.StartsWithIgnoreCase("Debt Service ") && loan.SelfEmploymentFlag == 1 },
            { "Not Self-Employed", loan => !loan.DocumentLevel.StartsWithIgnoreCase("Debt Service ") && loan.SelfEmploymentFlag == 0 },
            { "Unknown - Asset Depletion Mortgage Loans", loan => loan.DocumentLevel.StartsWithIgnoreCase("Asset ") },
            
            { "Not Applicable", _ => true },
        }),

        new("Borrower Residency Status of the Mortgage Loans", "Borrower Residency Status", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "US Citizen", loan => loan.BorrowersCitizenship.EqualsIgnoreCase("US Citizen") },
            { "Non Permanent Resident Alien", loan => loan.BorrowersCitizenship.EqualsIgnoreCase("Non Permanent Resident Alien") },
            { "Permanent Resident Alien", loan => loan.BorrowersCitizenship.EqualsIgnoreCase("Permanent Resident Alien") },
            { "Foreign National", loan => loan.BorrowersCitizenship.EqualsIgnoreCase("Foreign National") },
            
            { "Not Applicable", _ => true },
        }),

        new("Geographical Distribution of the Mortgage Loans", "Geographical Distribution", new Dictionary<string, string>
            {
                { "AL", "Alabama" }, { "AK", "Alaska" }, { "AZ", "Arizona" }, { "AR", "Arkansas" }, { "CA", "California" },
                { "CO", "Colorado" }, { "CT", "Connecticut" }, { "DC", "District of Columbia" }, { "DE", "Delaware" }, { "FL", "Florida" },
                { "GA", "Georgia" }, { "HI", "Hawaii" }, { "ID", "Idaho" }, { "IL", "Illinois" }, { "IN", "Indiana" }, { "IA", "Iowa" },
                { "KS", "Kansas" }, { "KY", "Kentucky" }, { "LA", "Louisiana" }, { "ME", "Maine" }, { "MD", "Maryland" },
                { "MA", "Massachusetts" }, { "MI", "Michigan" }, { "MN", "Minnesota" }, { "MS", "Mississippi" },
                { "MO", "Missouri" }, { "MT", "Montana" }, { "NE", "Nebraska" }, { "NV", "Nevada" }, { "NH", "New Hampshire" },
                { "NJ", "New Jersey" }, { "NM", "New Mexico" }, { "NY", "New York" }, { "NC", "North Carolina" },
                { "ND", "North Dakota" }, { "OH", "Ohio" }, { "OK", "Oklahoma" }, { "OR", "Oregon" }, { "PA", "Pennsylvania" },
                { "RI", "Rhode Island" }, { "SC", "South Carolina" }, { "SD", "South Dakota" }, { "TN", "Tennessee" },
                { "TX", "Texas" }, { "UT", "Utah" }, { "VT", "Vermont" }, { "VA", "Virginia" }, { "WA", "Washington" },
                { "WV", "West Virginia" }, { "WI", "Wisconsin" }, { "WY", "Wyoming" }
            }.Select(state => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                state.Value,
                loan => loan.State.EqualsIgnoreCase(state.Key)
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Geographical Distribution (Top 10 Cities) of the Mortgage Loans",
            "Geographical Distribution (Top 10 Cities)", 
            true, 
            AggregationType.Top10WithIncludeOther,
            _locations
                .Select(location => new KeyValuePair<string, Func<LoanStrats, bool>>
                (
                    $"{location.City}, {location.State}",
                    loan => loan.City.EqualsIgnoreCase(location.City)
                            && loan.State.EqualsIgnoreCase(location.State)
                ))
                .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
                .ToDictionary()),

        new("Ability to Repay Status of the Mortgage Loans", "Ability to Repay Status", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Investor Mortgage Loans (ATR Exempt)", loan => loan.TilaStatus.EqualsIgnoreCase("ATR/QM: Exempt") },
            { "Non-Qualified Mortgage Loans", loan => loan.TilaStatus.EqualsIgnoreCase("Non-QM: Lender documented all ATR UW factors") },
            { "Qualified Mortgage - Safe Harbor", loan => loan.TilaStatus.EqualsIgnoreCase("QM: Safe Harbor APOR (APOR SH)")
                || loan.TilaStatus.EqualsIgnoreCase("QM: APOR Safe Harbor (APOR SH)") },
            { "Qualified Mortgage - Rebuttable Presumption (APOR)", loan => loan.TilaStatus.EqualsIgnoreCase("QM: APOR Rebuttable Presumption (APOR RP)")
                || loan.TilaStatus.EqualsIgnoreCase("QM: Higher Priced APOR (APOR HP)") },
            
            { "Not Applicable", _ => true },
        }),

        new("Originator of the Mortgage Loans", "Originator", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "A&D Mortgage LLC", loan => loan.OriginatorName.EqualsIgnoreCase("A&D Mortgage LLC") },
            { "Qualified Correspondents", loan => !loan.OriginatorName.EqualsIgnoreCase("A&D Mortgage LLC") },
            
            { "Not Applicable", _ => true },
        }),

        new("Servicer of the Mortgage Loans", "Servicer", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "A&D Mortgage LLC", _ => true },
        }),

        new("Underwriting Program of the Mortgage Loans", "Underwriting Program", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Super Prime", loan => loan.GuidelineVersion.EqualsIgnoreCase("Super Prime") },
            { "DSCR", loan => loan.GuidelineVersion.EqualsIgnoreCase("DSCR") },
            { "Foreign National: DSCR", loan => loan.GuidelineVersion.EqualsIgnoreCase("Foreign National DSCR") },
            { "Second Lien", loan => loan.GuidelineVersion.EqualsIgnoreCase("ClosedEndA") },
            { "Foreign National: Full Doc", loan => loan.GuidelineVersion.EqualsIgnoreCase("Foreign National FD") },
            { "Prime", loan => loan.GuidelineVersion.EqualsIgnoreCase("Prime") },
            
            { "Not Applicable", _ => true },
        }),

        new("Original Interest-Only Term of the Mortgage Loans", "Original Interest-Only Term (Months)", false, new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "0", loan => loan.OriginalInterestOnlyTerm == 0 },
            { "120", loan => loan.OriginalInterestOnlyTerm == 120 },
            
            { "Not Applicable", _ => true },
        }),

        new("Balloon Mortgage Loan Indicator of the Mortgage Loans", "Balloon Mortgage Loan Indicator", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "No", loan => loan.OriginalTermToMaturity != loan.OriginalInterestOnlyTerm },
            { "Yes", loan => loan.OriginalTermToMaturity == loan.OriginalInterestOnlyTerm },
            
            { "Not Applicable", _ => true },
        }),

        new("Original Fixed Rate Period of the Adjustable-Rate Mortgage Loans", "Original Fixed Rate Period (Months)", false, new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "60", loan => loan.InitialFixedRatePeriod == 60 },
            { "84", loan => loan.InitialFixedRatePeriod == 84 },
        }),

        new("Index Type of the Adjustable-Rate Mortgage Loans", "Index Type", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "30-Day SOFR", loan => loan.IndexType == 52 },
        }),

        new("Gross Margin of the Adjustable-Rate Mortgage Loans", "Gross Margin (%)", false, Enumerable.Range(0, 10 * 8 + 1).Select(i => Math.Round(i / 800m, 5))
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                $"{Math.Round(i * 100, 3)}",
                loan => loan.GrossMargin == i
            ))
            .ToDictionary()),

        new("Initial Periodic Rate Cap of the Adjustable-Rate Mortgage Loans", "Initial Periodic Rate Cap (%)", false, Enumerable.Range(0, 10 * 8 + 1).Select(i => Math.Round(i / 800m, 5))
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                $"{Math.Round(i * 100, 3)}",
                loan => loan.InitialInterestRateCapChangeUp == i
            ))
            .ToDictionary()),

        new("Subsequent Periodic Rate Cap of the Adjustable-Rate Mortgage Loans", "Subsequent Periodic Rate Cap (%)", false, Enumerable.Range(0, 10 * 8 + 1).Select(i => Math.Round(i / 800m, 5))
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                $"{Math.Round(i * 100, 3)}",
                loan => loan.SubsequentInterestRateChangeDown == i
            ))
            .ToDictionary()),

        new("Maximum Mortgage Interest Rate of the Adjustable-Rate Mortgage Loans", "Maximum Mortgage Interest Rates (%)", false,
            _maximumIntRate
                .Select(rate => new KeyValuePair<string, Func<LoanStrats, bool>>
                (
                    $"{Math.Round(rate * 100, 4)}",
                    loan => loan.LifetimeMaximumRateCeiling == rate
                ))
                .ToDictionary()),

        new("Minimum Mortgage Interest Rate of the Adjustable-Rate Mortgage Loans", "Minimum Mortgage Interest Rates (%)", false, 
                _minimumIntRate
                    .Select(rate => new KeyValuePair<string, Func<LoanStrats, bool>>
                    (
                        $"{Math.Round(rate * 100, 4)}",
                        loan => loan.LifetimeMinimumRateFloor == rate
                    ))
                    .ToDictionary()),

        new("Rate Reset Frequency of the Adjustable-Rate Mortgage Loans", "Rate Reset Frequency (Months)", false, Enumerable.Range(1, 25)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                $"{i}",
                loan => loan.SubsequentInterestRateResetPeriod == i
            ))
            .ToDictionary()),

        new("Months to Next Rate Reset of the Adjustable-Rate Mortgage Loans", "Months to Next Rate Reset", false, Enumerable.Range(1, 250)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                $"{i}",
                loan => loan.MonthsToNextRateResetForArms == i

            ))
            .ToDictionary()),

        new("Documentation Type of the Mortgage Loans", "Documentation Type", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "DSCR", loan => loan.DocumentLevel.EqualsIgnoreCase("Debt Service Coverage Ratio") },
            { "12 Month Bank Statement", loan => loan.DocumentLevel.EqualsIgnoreCase("12 Month Bank Statement") },
            { "1YR Business P&L: Third-Party Verified", loan => loan.DocumentLevel.EqualsIgnoreCase("1YR Business P&L") },
            { "24 Month Bank Statement", loan => loan.DocumentLevel.EqualsIgnoreCase("24 Month Bank Statement") },
            { "2YR Full Documentation", loan => loan.DocumentLevel.EqualsIgnoreCase("2YR Full Doc") },
            { "Written Verification of Employment", loan => loan.DocumentLevel.EqualsIgnoreCase("Written Verification of Employment") },
            { "W2/Paystub Verified", loan => loan.DocumentLevel.EqualsIgnoreCase("W2/Paystub Verified") },
            { "Asset Depletion", loan => loan.DocumentLevel.EqualsIgnoreCase("Asset Depletion – Total Asset Calculation")
                || loan.DocumentLevel.EqualsIgnoreCase("Asset Depletion – Debt Ratio Calculation")
                || loan.DocumentLevel.EqualsIgnoreCase("Asset Utilization (with DTI)") },
            { "2YR Business P&L: Third-Party Verified", loan => loan.DocumentLevel.EqualsIgnoreCase("2YR Business P&L") },
            { "1YR Full Documentation", loan => loan.DocumentLevel.EqualsIgnoreCase("1YR Full Doc") },
            { "Foreign Income: CPA Verified", loan => loan.DocumentLevel.EqualsIgnoreCase("CPA Verified") },
            { "1099 Verified", loan => loan.DocumentLevel.EqualsIgnoreCase("1099 Verified") },
            { "W2/1099 Verified", loan => loan.DocumentLevel.EqualsIgnoreCase("W2/1099 Verified") },
            { "Other", loan => loan.DocumentLevel.EqualsIgnoreCase("Other") },
            { "Paystub Verified", loan => loan.DocumentLevel.EqualsIgnoreCase("Paystub Verified") },
            { "Retirement Income Doc Verified", loan => loan.DocumentLevel.EqualsIgnoreCase("Retirement Income Doc Verified") },
            
            { "Not Applicable", _ => true },
        }),

        new("Origination Channel of the Mortgage Loans", "Origination Channel", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Broker", loan => loan.Channel == 2 },
            { "Correspondent", loan => loan.Channel > 2 },
            { "Retail", loan => loan.Channel == 1 },
            
            { "Not Applicable", _ => true },
        }),

        new("Original Debt-to-Income Ratio of the Mortgage Loans", "Range of Original Debt-to-Income Ratios (%)", false, Enumerable.Range(-1, 100)
            .Where(i => (i == -1 || i % 5 == 0) && i <= 60)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                i switch
                {
                    -1 => "Not Applicable - DSCR Mortgage Loans",
                    0 => "Equal to 0",
                    > 55 => "55 or Greater",
                    _ => $"{i - 4.99m} - {i}.00"
                },
                
                loan => i switch
                {
                    -1 => loan.DocumentLevel.EqualsIgnoreCase("Debt Service Coverage Ratio"),
                    0 => loan is { TprDscr: 0, OriginatorDti: 0 },
                    > 55 => loan.OriginatorDti > 0.55m,
                    _ => loan.OriginatorDti > (i - 5) / 100m && loan.OriginatorDti <= i / 100m
                }
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Original Debt Service Coverage Ratio of the Mortgage Loans", "Range of Original Debt Service Coverage Ratios (x)", false, Enumerable.Range(-1, 100)
            .Select(i => (i + (i > 0 ? 3 : 0)) / 4m)
            .Where(i => i <= 5m)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                i switch
                {
                    < 0 => "Not Applicable - DTI Mortgage Loans",
                    0 => "Less than or equal to 0.99",
                    5 => "5.00 or Greater",
                    _ => $"{i:#,0.00} - {i + 0.24m:#,0.00}"
                },
                
                loan => i switch
                {
                    < 0 => loan.TprDscr == 0,
                    0 => loan.TprDscr is > 0 and < 1,
                    5 => loan.TprDscr >= 5,
                    _ => loan.TprDscr >= i && loan.TprDscr < i + 0.25m
                }

            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Forbearance Status of the Mortgage Loans", "Forbearance Status", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Not in Forbearance", loan => loan.ForbearanceStatus.EqualsIgnoreCase("Not in Forbearance") },
            
            { "Not Applicable", _ => true },
        }),

        new("Prepayment Charge Flag of the Mortgage Loans", "Prepayment Charge Flag", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "No", loan => loan.PrepaymentPenaltyCalculation == 0 },
            { "Yes", loan => loan.PrepaymentPenaltyCalculation > 0 },
            
            { "Not Applicable", _ => true },
        }),

        new("Prepayment Charge Calculation of the Mortgage Loans", "Prepayment Charge Calculation", new Dictionary<int, string>
            {
                { 0, "No Prepayment Penalty" }, { 1, "Lesser of 2% or 60 days interest" }, { 2, "Lesser of 1% or 2 months interest" },
                { 3, "Lesser of 1% or 3 months interest or remaining bal of 1st yr interest" }, { 4, "Lesser of 1% or remaining bal of 1st yr interest" },
                { 5, "Lesser of 3 mo interest or remaining bal of 1st yr interest" }, { 6, "Lesser of 1% or 6 months interest" },
                { 7, "Lesser of 2% or 6 months interest" }, { 8, "Lesser of 3% or 6 months interest" }, { 9, "Greater of 1% or $100" },
                { 10, "60 days interest" }, { 11, "1 Months Interest" }, { 12, "2 Months Interest" }, { 13, "3 Months Interest" },
                { 14, "5 Months Interest" }, { 15, "6 Months Interest" }, { 16, "12 Months Interest" }, { 17, "24 Months Interest" },
                { 18, "36 Months Interest" }, { 19, "60 Months Interest" }, { 20, "1%" }, { 21, "2%" }, { 22, "3%" }, { 23, "4%" }, { 24, "5%" }, { 25, "6%" },
                { 26, "1%, 1%" }, { 27, "2%, 1%" }, { 28, "2%, 2%" }, { 29, "3%, 1%" }, { 30, "3%, 2%" }, { 31, "3%, 3%" },
                { 32, "4%, 3%" }, { 33, "5%, 1%" }, { 34, "5%, 2%" }, { 35, "5%, 4%" }, { 36, "5%, 5%" }, { 37, "6%, 1%" },
                { 38, "1%, 1%, 1%" }, { 39, "1%, 2%, 3%" }, { 40, "2%, 2%, 2%" }, { 41, "3%, 2%, 1%" }, { 42, "3%, 3%, 1%" },
                { 43, "3%, 3%, 3%" }, { 44, "5%, 3%, 1%" }, { 45, "5%, 4%, 1%" }, { 46, "5%, 4%, 3%" }, { 47, "5%, 5%, 5%" },
                { 48, "4%, 3%, 2%, 1%" }, { 49, "5%, 4%, 3%, 2%" }, { 50, "5%, 4%, 3%, 2%, 1%" }, { 51, "5%, 5%, 5%, 5%, 5%" },
                { 52, "10%, 7%, 3.5%" }, { 53, "1%, 1%, 1%, 1%, 1%" }, { 54, "2%, 2%, 2%, 2%, 2%" }, { 55, "3%, 3%, 3%, 3%, 3%" },
                { 56, "3%, 2%, 1% or 6 months interest" }, { 98, "Other" }, { 99, "Unavailable" },
            }
            .Select(kvp => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                kvp.Value,
                loan => loan.PrepaymentPenaltyCalculation == kvp.Key
            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Prepayment Charge Total Term of the Mortgage Loans", "Prepayment Charge Total Term (Months)", false, Enumerable.Range(0, 61)
            .Where(i => i % 6 == 0)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                i == 0 ? "No Prepayment Penalty" : i.ToString(),

                loan => i == 0 ? loan.PrepaymentPenaltyTotalTerm == null : loan.PrepaymentPenaltyTotalTerm == i

            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Prepayment Charge Remaining Term of the Mortgage Loans", "Range of Prepayment Charge Remaining Term (Months)", false, Enumerable.Range(0, 66)
            .Where(i => i % 5 == 0)
            .Select(i => new KeyValuePair<string, Func<LoanStrats, bool>>
            (
                i == 0 ? "Prepayment Penalty Term Expired"
                    : i > 60 ? "No Prepayment Penalty"
                    : $"{i - 4} - {i}",

                loan => i == 0 ? loan is { PrepaymentPenaltyTotalTerm: not null, PrepaymentChargeRemaining: < 1 }
                    : i > 60 ? loan.PrepaymentPenaltyCalculation == 0
                    : loan.PrepaymentChargeRemaining >= i - 4 && loan.PrepaymentChargeRemaining <= i

            ))
            .Append(new KeyValuePair<string, Func<LoanStrats, bool>>("Not Applicable", _ => true))
            .ToDictionary()),

        new("Due Diligence Provider of the Mortgage Loans", "Due Diligence Provider", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Mission Global", loan => loan.TprProvider.EqualsIgnoreCase(Providers.Mission) },
            { "Maxwell", loan => loan.TprProvider.EqualsIgnoreCase(Providers.Maxwell) },
            { "Opus", loan => loan.TprProvider.EqualsIgnoreCase(Providers.Opus) },
            { "Clarifii", loan => loan.TprProvider.EqualsIgnoreCase(Providers.Clarifii) },
            
            { "Not Applicable", _ => true },
        }),

        new("Borrower Designation of the DSCR Mortgage Loans", "Borrower Designation", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Vested Individual", loan => loan.DocumentationType.EqualsIgnoreCase("Debt Service Coverage Ratio")
                && loan.QualifyingPrimaryBorrowerType.EqualsIgnoreCase("Vested Individual") },
            { "Individual Guarantor", loan => loan.DocumentationType.EqualsIgnoreCase("Debt Service Coverage Ratio")
                && loan.QualifyingPrimaryBorrowerType.EqualsIgnoreCase("Individual Guarantor") },
            { "Individual Vested & Individual Guarantor", loan => loan.DocumentationType.EqualsIgnoreCase("Debt Service Coverage Ratio")
                && loan.QualifyingPrimaryBorrowerType.EqualsIgnoreCase("Individual Vested & Guarantor") },
        }),

        new("Business Entity Flag of the DSCR Mortgage Loans", "Business Entity Flag", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "No", loan => loan.DocumentationType.EqualsIgnoreCase("Debt Service Coverage Ratio")
                && string.IsNullOrWhiteSpace(loan.VestedBusinessEntityType) },
            { "Yes", loan => loan.DocumentationType.EqualsIgnoreCase("Debt Service Coverage Ratio")
                && !string.IsNullOrWhiteSpace(loan.VestedBusinessEntityType) },
        }),

        new("Personal Guarantee Flag of the DSCR Mortgage Loans", "Personal Guarantee Flag", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "Vested Individual", loan => loan.DocumentLevel.EqualsIgnoreCase("Debt Service Coverage Ratio")
                && !((loan.PersonalGuaranty.EqualsIgnoreCase("Yes"))
                    && loan.DocumentationType.EqualsIgnoreCase("Debt Service Coverage Ratio")) },
            { "Yes", loan => loan.PersonalGuaranty.EqualsIgnoreCase("Yes")
                && loan.DocumentationType.EqualsIgnoreCase("Debt Service Coverage Ratio") },
        }),

        new("Lease in Place Flag of the DSCR Mortgage Loans", "Lease in Place Flag", new Dictionary<string, Func<LoanStrats, bool>>
        {
            { "No", loan => loan.LeaseInPlaceFlag.EqualsIgnoreCase("No")
                && loan.DocumentationType.EqualsIgnoreCase("Debt Service Coverage Ratio") },
            { "Yes", loan => loan.LeaseInPlaceFlag.EqualsIgnoreCase("Yes")
                && loan.DocumentationType.EqualsIgnoreCase("Debt Service Coverage Ratio") },
        })
    ];
}