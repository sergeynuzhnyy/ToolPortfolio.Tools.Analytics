using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.CombinedTape;

public class CombinedTapeToolService(
    [FromKeyedServices(typeof(CombinedTapeToolService))] ToolView toolView) : IToolService
{
    public string Title => "Combined Tape";
    public ToolView Control { get; } = toolView;

    public override string ToString() => Title;
}