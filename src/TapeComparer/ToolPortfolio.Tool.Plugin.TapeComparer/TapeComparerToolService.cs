using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.TapeComparer;

public class TapeComparerToolService(
    [FromKeyedServices(typeof(TapeComparerToolService))]
    ToolView toolView) : IToolService
{
    public string Title => "Tape Comparer (old)";
    public ToolView Control { get; } = toolView;

    public override string ToString() => Title;
}