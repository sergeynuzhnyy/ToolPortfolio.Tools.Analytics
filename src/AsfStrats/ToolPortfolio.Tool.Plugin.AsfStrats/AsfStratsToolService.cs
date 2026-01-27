using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.AsfStrats;

public class AsfStratsToolService(
    [FromKeyedServices(typeof(AsfStratsToolService))]
    ToolView toolView) : IToolService
{
    public string Title => "ASF Strats (for Marketing Materials)";
    public ToolView Control { get; } = toolView;

    public override string ToString() => Title;
}