using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Contracts.Interfaces;
using ToolPortfolio.Tool.Interfaces;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.UI.TapeComparer.ViewModels;
using ToolPortfolio.Tool.UI.TapeComparer.Views;
using ToolPortfolio.Tool.ViewModels;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.TapeComparer;

public class TapeComparerPlugin : IToolPlugin
{
    public void Register(IServiceCollection services)
    {
        services.AddTransient<IToolService, TapeComparerToolService>()
            .AddKeyedTransient<IToolViewModel, TapeComparerViewModel>(typeof(TapeComparerToolService))
            .AddKeyedTransient(typeof(ToolView), typeof(TapeComparerToolService), (sp, _) =>
            {
                TapeComparerView view = new()
                {
                    DataContext = sp.GetRequiredKeyedService(typeof(IToolViewModel), typeof(TapeComparerToolService))
                };
                return view;
            });
    }
}