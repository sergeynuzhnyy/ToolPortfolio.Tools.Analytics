using System.Globalization;
using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.SecondaryTrading.Models;

public class Trading
{
    [ToolField(Header = "Identifier", Order = 1)]
    public string? Identifier { get; set; }

    [ToolField(Header = "WAL", Order = 2)]
    [DataOutputFormat(Format = "#,##0.00")]
    public decimal? Wal { get; set; }

    [ToolField(Header = "WAC", Order = 3)]
    [DataOutputFormat(Format = "#,##0.000")]
    public decimal? Wac { get; set; }

    [ToolField(Header = "WALA", Order = 4)]
    public int? Wala { get; set; }

    [ToolField(Header = "Deal", Order = 5)]
    public string? Deal { get; set; }

    [ToolField(Header = "Vintage", Order = 6)]
    public int? Vintage { get; set; }

    [ToolField(Header = "Tranche", Order = 7)]
    public string? Tranche { get; set; }

    [ToolField(Header = "Date", Order = 8)]
    [DataOutputFormat(Format = "yyyy-MM-dd HH:mm")]
    public DateTime? Date { get; set; }

    [ToolField(Header = "Provider", Order = 9)]
    public string? Provider { get; set; }

    [ToolField(Header = "Type", Order = 10)]
    public string? Type { get; set; }

    [ToolField(Header = @"Px\Spr\Yld", Order = 11)]
    public string? PxSprYld { get; set; }

    [ToolField(Header = "O Face", Order = 12)]
    [DataOutputFormat(Format = "#,##0.00")]
    public decimal? OFace { get; set; }

    [ToolField(Header = "C Face", Order = 13)]
    [DataOutputFormat(Format = "#,##0.00")]
    public decimal? CFace { get; set; }

    [ToolField(Header = "Speed Curve", Order = 14)]
    public string? SpeedCurve { get; set; }

    [ToolField(Header = "Speed Value", Order = 15)]
    [DataInputFormat(NumberStyle = NumberStyles.Float)]
    [DataOutputFormat(Format = "#,##0.00")]
    public decimal? SpeedValue { get; set; }


    public Trading()
    {
    }

    public Trading(Trading trading)
    {
        Identifier = trading.Identifier;
        Wal = trading.Wal;
        Wac = trading.Wac;
        Wala = trading.Wala;
        Deal = trading.Deal;
        Vintage = trading.Vintage;
        Tranche = trading.Tranche;
        Date = trading.Date;
        Provider = trading.Provider;
        Type = trading.Type;
        PxSprYld = trading.PxSprYld;
        OFace = trading.OFace;
        CFace = trading.CFace;
        SpeedCurve = trading.SpeedCurve;
        SpeedValue = trading.SpeedValue;
    }
}