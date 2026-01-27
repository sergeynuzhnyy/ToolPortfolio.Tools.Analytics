using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Contracts.Interfaces;
using ToolPortfolio.Tool.ExcelComparer.Services;
using ToolPortfolio.Tool.Infrastructure.ExcelComparer.Repositories;
using ToolPortfolio.Tool.Interfaces;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.UI.ExcelComparer;
using ToolPortfolio.Tool.UI.ExcelComparer.ViewModels;
using ToolPortfolio.Tool.UI.ExcelComparer.Views;
using ToolPortfolio.Tool.ViewModels;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.ExcelComparer;

public class ExcelComparerPlugin : IToolPlugin
{
    public void Register(IServiceCollection services)
    {
        services.AddTransient<ExcelComparerTemplateViewModel>()
            .AddTransient<Func<ExcelComparerTemplateViewModel>>(sp => sp.GetRequiredService<ExcelComparerTemplateViewModel>)
            
            .AddTransient<IToolService, ExcelComparerToolService>()
            .AddTransient<IExcelComparerRepository, ExcelComparerRepository>()
            .AddKeyedTransient<IToolViewModel, ExcelComparerViewModel>(typeof(ExcelComparerToolService))
            .AddKeyedTransient(typeof(ToolView), typeof(ExcelComparerToolService), (sp, _) =>
            {
                ExcelComparerView view = new()
                {
                    DataContext = sp.GetRequiredKeyedService(typeof(IToolViewModel), typeof(ExcelComparerToolService))
                };
                return view;
            });
    }
}