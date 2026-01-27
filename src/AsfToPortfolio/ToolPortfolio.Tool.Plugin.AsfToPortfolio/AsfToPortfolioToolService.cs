using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.AsfToPortfolio;

public class AsfToPortfolioToolService(
    [FromKeyedServices(typeof(AsfToPortfolioToolService))]
    ToolView toolView) : IToolService
{
    public string Title => "ASF to Portfolio";
    public ToolView Control { get; } = toolView;

    public override string ToString() => Title;
}