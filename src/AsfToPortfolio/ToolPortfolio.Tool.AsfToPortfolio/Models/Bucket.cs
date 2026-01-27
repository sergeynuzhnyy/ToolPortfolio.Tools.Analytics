using ToolPortfolio.Contracts.Attributes;
using ToolPortfolio.Contracts.Models.Styles;
using ToolPortfolio.Shared.Extensions;

namespace ToolPortfolio.Tool.AsfToPortfolio.Models;

[MainStyle(Border = Border.Horizontal, BorderColor = "lightgray", BorderStyle = BorderStyle.Thin,
    HorizontalAlignment = HorizontalAlignment.Center, Font = "Segoe UI", FontSize = 10)]
[HeaderStyle(Background = "#0d6abf", Foreground = "white", FontStyle = FontStyle.Bold, Width = 17, Zoom = 80)]
[ValueStyle(Wrap = TextWrap.Wrap, VerticalAlignment = VerticalAlignment.Middle)]
[SummaryStyle(Border = Border.Top, BorderColor = "#0d6abf", FontStyle = FontStyle.Bold)]
public class Bucket
{
    [ToolField(Order = 1)] 
    [HeaderStyle(Width = 45)]
    [ValueStyle(HorizontalAlignment = HorizontalAlignment.Left)]
    [SummaryStyle(HorizontalAlignment = HorizontalAlignment.Left)]
    public string BucketName { get; set; }

    [ToolField(Header = "Amount", Order = 2)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal Amount { get; set; }

    [ToolField(Header = "Count", Order = 3)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0")]
    public int Count { get; set; }

    [ToolField(Header = "%", Order = 4)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal Percent { get; set; }

    [ToolField(Header = "AvBalance", Order = 5)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal AvBalance { get; set; }

    [ToolField(Header = "WA LTV", Order = 6)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal WaLtv { get; set; }

    [ToolField(Header = "WA CLTV", Order = 7)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal WaCltv { get; set; }

    [ToolField(Header = "WA FICO", Order = 8)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0")]
    public decimal WaFico { get; set; }

    [ToolField(Header = "GWAC", Order = 9)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal Gwac { get; set; }

    [ToolField(Header = "DSCR", Order = 10)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal Dscr { get; set; }

    [ToolField(Header = "WA DTI", Order = 11)]
    [DataOutputFormat(Format = "[=0]\"N/A\";#,##0.00")]
    public decimal WaDti { get; set; }

    [ToolField(Header = "WALA", Order = 11)]
    [DataOutputFormat(Format = "#,##0")]
    public int Wala { get; set; }


    public Bucket(string name, IEnumerable<LoanPortfolio> loans)
    {
        var bucketLoans = loans.ToList();

        BucketName = name;
        Amount = bucketLoans.Sum(l => l.PrincipalBalance);
        Count = bucketLoans.Count;
        Percent = 0;
        AvBalance = Count == 0 ? 0 : Math.Round(Amount / Count, 2);
        WaLtv = Math.Round(
            bucketLoans
                .Select(loan => (loan.OriginalLtv, loan.PrincipalBalance))
                .WeightedArithmeticAverage() * 100
            , 2);
        WaCltv = Math.Round(
            bucketLoans
                .Select(loan => (loan.OriginalCltv, loan.PrincipalBalance))
                .WeightedArithmeticAverage() * 100
            , 2);
        WaFico = Math.Round(
            bucketLoans
                .Where(loan => loan.MostRecentPrimaryBorrowerFico > 0)
                .Select(loan => ((decimal)loan.MostRecentPrimaryBorrowerFico!, loan.PrincipalBalance))
                .WeightedArithmeticAverage()
            , 2);
        Gwac = Math.Round(
            bucketLoans
                .Select(loan => (loan.CurrentInterestRate, loan.PrincipalBalance))
                .WeightedArithmeticAverage() * 100
            , 2);
        Dscr = Math.Round(
            bucketLoans
                .Where(loan => loan.TprDscr != 0)
                .Select(loan => (loan.TprDscr, loan.PrincipalBalance))
                .WeightedArithmeticAverage()
            , 2);
        WaDti = Math.Round(
            bucketLoans
                .Where(loan => loan.OriginatorDti != 0)
                .Select(loan => (loan.OriginatorDti, loan.PrincipalBalance))
                .WeightedArithmeticAverage() * 100
            , 2);
        Wala = (int)Math.Round(
            bucketLoans
                .Select(loan => ((decimal)loan.Seasoning, loan.PrincipalBalance))
                .WeightedArithmeticAverage()
            , 0);
    }


    public void UpdatePercent(decimal total)
    {
        Percent = total != 0
            ? Math.Round(Amount / total * 100, 2)
            : 0;
    }
}