using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.SecondaryTrading.Models;

[ToolTable(Name = "SOLVE Color Export", TitleFirstColumnMainHeader = ["BW"])]
public class TradingDataTable : Trading
{
    [ToolField(Header = "Quote")] public string? Quote { get; set; }

    [ToolField(Header = "Value")] public decimal? Value { get; set; }

    [ToolIgnore] public bool Flag { get; set; }


    public TradingDataTable()
    {
    }

    public TradingDataTable(Trading trading) : base(trading)
    {
    }

    public TradingDataTable(TradingDataTable tradingDataTable) : this(tradingDataTable as Trading)
    {
        Quote = tradingDataTable.Quote;
        Value = tradingDataTable.Value;

        // ???
        Flag = tradingDataTable.Flag;
    }
}