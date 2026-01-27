using ToolPortfolio.Contracts.Attributes;
using ToolPortfolio.Contracts.Models.Styles;
using ToolPortfolio.Shared.Extensions;

namespace ToolPortfolio.Tool.AsfStrats.Models;

[MainStyle(HorizontalAlignment = HorizontalAlignment.Center, Font = "Arial", FontSize = 10, Zoom = 80)]
[HeaderStyle(Wrap = TextWrap.Wrap, Border = Border.Top, BorderColor = "black", BorderStyle = BorderStyle.Thin,
    FontStyle = FontStyle.Bold, Height = 88, Width = 17)]
[ValueStyle(Border = Border.Top | Border.Bottom, BorderColor = "black", BorderStyle = BorderStyle.Double)]
[SummaryStyle(FontStyle = FontStyle.Bold)]
internal class Bucket
{
    [ToolField(Order = 1)]
    [MainStyle(HorizontalAlignment = HorizontalAlignment.Left)]
    [HeaderStyle(Width = 50)]
    [ValueStyle]
    [SummaryStyle]
    public string BucketName { get; set; }

    [ToolField(Header = "Number of Mortgage Loans", Order = 2)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0")]
    public int NumberOfMortgageLoans { get; set; }

    [ToolField(Header = "Aggregate Stated Principal Balance ($)", Order = 3)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal AggregateStatedPrincipalBalanceSign { get; set; }

    [ToolField(Header = "Aggregate Stated Principal Balance (%)", Order = 4)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal AggregateStatedPrincipalBalanceRate { get; set; }

    [ToolField(Header = "Average Stated Principal Balance ($)", Order = 5)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal AverageStatedPrincipalBalance { get; set; }

    [ToolField(Header = "Weighted Average Mortgage Interest Rate (%)", Order = 6)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.000")]
    public decimal WeightedAverageMortgageInterestRate { get; set; }

    [ToolField(Header = "Weighted Average Original Loan-to-Value Ratio (%)", Order = 7)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal WeightedAverageOriginalLoanToValueRatio { get; set; }

    [ToolField(Header = "Weighted Average Original Combined Loan-to-Value Ratio (%)", Order = 8)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal WeightedAverageOriginalCombinedLoanToValueRatio { get; set; }

    [ToolField(Header = "Non-Zero Weighted Average Qualifying Borrower Credit Score", Order = 9)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0")]
    public decimal NonZeroWeightedAverageQualifyingBorrowerCreditScore { get; set; }

    [ToolField(Header = "Non-Zero Weighted Average Original Debt-to-Income Ratio (%)", Order = 10)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal NonZeroWeightedAverageOriginalDebtToIncomeRatio { get; set; }

    [ToolField(Header = "Non-Zero Weighted Average Original Debt Service Coverage Ratio (x)", Order = 11)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal NonZeroWeightedAverageOriginalDebtServiceCoverageRatio { get; set; }

    [ToolField(Header = "Weighted Average Loan Age (Months)", Order = 12)]
    [DataOutputFormat(Format = "#,##0")]
    public int WeightedAverageLoanAge { get; set; }


    public Bucket(
        string name,
        IEnumerable<LoanStrats> loans)
    {
        var bucketLoans = loans.ToList();

        BucketName = name;
        NumberOfMortgageLoans = bucketLoans.Count;
        AggregateStatedPrincipalBalanceSign = Math.Round(bucketLoans.Sum(loan => loan.CurrentLoanAmount), 2);
        AggregateStatedPrincipalBalanceRate = 0;
        AverageStatedPrincipalBalance = NumberOfMortgageLoans == 0
            ? 0
            : Math.Round(AggregateStatedPrincipalBalanceSign / NumberOfMortgageLoans, 2);
        WeightedAverageMortgageInterestRate = Math.Round(
            bucketLoans
                .Select(loan => (loan.CurrentInterestRate, loan.CurrentLoanAmount))
                .WeightedArithmeticAverage()
            * 100, 3);
        WeightedAverageOriginalLoanToValueRatio = Math.Round(
            bucketLoans
                .Select(loan => (loan.Ltv, loan.CurrentLoanAmount))
                .WeightedArithmeticAverage()
            , 2);
        WeightedAverageOriginalCombinedLoanToValueRatio = Math.Round(
            bucketLoans
                .Select(loan => (loan.Cltv, loan.CurrentLoanAmount))
                .WeightedArithmeticAverage()
            , 2);
        NonZeroWeightedAverageQualifyingBorrowerCreditScore = Math.Round(
            bucketLoans
                .Where(loan => loan.QualifyingCreditScore.HasValue && loan.QualifyingCreditScore != 0)
                .Select(loan => (loan.QualifyingCreditScore!.Value, loan.CurrentLoanAmount))
                .WeightedArithmeticAverage()
            , 0);
        NonZeroWeightedAverageOriginalDebtToIncomeRatio = Math.Round(
            bucketLoans
                .Where(loan => loan.OriginatorDti != 0)
                .Select(loan => (loan.OriginatorDti, loan.CurrentLoanAmount))
                .WeightedArithmeticAverage()
            * 100, 2);
        NonZeroWeightedAverageOriginalDebtServiceCoverageRatio = Math.Round(
            bucketLoans
                .Where(loan => loan.TprDscr.HasValue && loan.TprDscr != 0)
                .Select(loan => (loan.TprDscr!.Value, loan.CurrentLoanAmount))
                .WeightedArithmeticAverage()
            , 2);
        WeightedAverageLoanAge = (int)Math.Round(
            bucketLoans
                .Select(loan => ((decimal)loan.Seasoning, loan.CurrentLoanAmount))
                .WeightedArithmeticAverage()
            , 0);
    }


    public void UpdateAggregateStatedPrincipalBalanceRate(decimal total)
    {
        AggregateStatedPrincipalBalanceRate = total != 0
            ? Math.Round(AggregateStatedPrincipalBalanceSign / total * 100, 2)
            : 0;
    }
}