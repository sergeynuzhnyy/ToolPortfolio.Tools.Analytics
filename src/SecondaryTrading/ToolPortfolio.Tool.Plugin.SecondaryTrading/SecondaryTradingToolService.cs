using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.SecondaryTrading;

public class SecondaryTradingToolService(
    [FromKeyedServices(typeof(SecondaryTradingToolService))]
    ToolView toolView) : IToolService
{
    public string Title => "Secondary Trading";
    public ToolView Control { get; } = toolView;

    public override string ToString() => Title;
}