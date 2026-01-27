using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.ExcelComparer;

public class ExcelComparerToolService(
    [FromKeyedServices(typeof(ExcelComparerToolService))]
    ToolView toolView) : IToolService
{
    public string Title => "Excel Comparer";
    public ToolView Control { get; } = toolView;

    public override string ToString() => Title;
}