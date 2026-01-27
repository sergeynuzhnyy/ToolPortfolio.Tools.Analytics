using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Contracts.Interfaces;
using ToolPortfolio.Tool.CombinedTape.Services;
using ToolPortfolio.Tool.Infrastructure.CombinedTape.Repositories;
using ToolPortfolio.Tool.Interfaces;
using ToolPortfolio.Tool.UI.CombinedTape;
using ToolPortfolio.Tool.UI.CombinedTape.ViewModels;
using ToolPortfolio.Tool.UI.CombinedTape.Views;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.ViewModels;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.CombinedTape;

public class CombinedTapePlugin : IToolPlugin
{
    public void Register(IServiceCollection services)
    {
        services.AddTransient<IToolService, CombinedTapeToolService>()
            .AddTransient<ICombinedTapeRepository, CombinedTapeRepository>()
            .AddKeyedTransient<IToolViewModel, CombinedTapeViewModel>(typeof(CombinedTapeToolService))
            .AddKeyedTransient(typeof(ToolView), typeof(CombinedTapeToolService), (sp, _) =>
            {
                CombinedTapeView view = new()
                {
                    DataContext = sp.GetRequiredKeyedService(typeof(IToolViewModel), typeof(CombinedTapeToolService))
                };
                return view;
            });
    }
}