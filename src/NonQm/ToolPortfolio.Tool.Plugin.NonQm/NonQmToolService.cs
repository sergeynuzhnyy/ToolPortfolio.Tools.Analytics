using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.NonQm;

public class NonQmToolService(
    [FromKeyedServices(typeof(NonQmToolService))]
    ToolView toolView) : IToolService
{
    public string Title => "NonQM to Portfolio";
    public ToolView Control { get; } = toolView;

    public override string ToString() => Title;
}