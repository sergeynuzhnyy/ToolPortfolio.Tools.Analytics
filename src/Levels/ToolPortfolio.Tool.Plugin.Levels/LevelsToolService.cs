using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.Levels;

public class LevelsToolService(
    [FromKeyedServices(typeof(LevelsToolService))] ToolView toolView) : IToolService
{
    public string Title => "Levels Report";
    public ToolView Control { get; } = toolView;

    public override string ToString() => Title;
}