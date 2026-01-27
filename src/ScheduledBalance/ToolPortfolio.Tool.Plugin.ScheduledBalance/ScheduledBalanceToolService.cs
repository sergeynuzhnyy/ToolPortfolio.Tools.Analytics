using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.ScheduledBalance;

public class ScheduledBalanceToolService(
    [FromKeyedServices(typeof(ScheduledBalanceToolService))]
    ToolView toolView) : IToolService
{
    public string Title => "Scheduled Balance";
    public ToolView Control { get; } = toolView;

    public override string ToString() => Title;
}