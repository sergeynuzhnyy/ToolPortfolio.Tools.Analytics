using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.SecondaryTrading.Models;

public class TradingResult : Trading
{
    [ToolField(Header = "QuoteValue", Order = 16)]
    public string? QuoteValue { get; set; }


    public TradingResult()
    {
    }

    public TradingResult(Trading trading) : base(trading)
    {
    }

    public TradingResult(TradingResult tradingResult) : this(tradingResult as Trading)
    {
        QuoteValue = tradingResult.QuoteValue;
    }

    public TradingResult(TradingDataTable tradingDataTable) : this(tradingDataTable as Trading)
    {
        QuoteValue = $"{tradingDataTable.Quote};{tradingDataTable.Value}";
    }
}