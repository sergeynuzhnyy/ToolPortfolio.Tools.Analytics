using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Contracts.Interfaces;
using ToolPortfolio.Tool.Interfaces;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.UI.AsfToPortfolio;
using ToolPortfolio.Tool.UI.AsfToPortfolio.ViewModels;
using ToolPortfolio.Tool.UI.AsfToPortfolio.Views;
using ToolPortfolio.Tool.ViewModels;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.AsfToPortfolio;

public class AsfToPortfolioPlugin : IToolPlugin
{
    public void Register(IServiceCollection services)
    {
        services.AddTransient<IToolService, AsfToPortfolioToolService>()
            .AddKeyedTransient<IToolViewModel, AsfToPortfolioViewModel>(typeof(AsfToPortfolioToolService))
            .AddKeyedTransient(typeof(ToolView), typeof(AsfToPortfolioToolService), (sp, _) =>
            {
                AsfToPortfolioView view = new()
                {
                    DataContext = sp.GetRequiredKeyedService(typeof(IToolViewModel), typeof(AsfToPortfolioToolService))
                };
                return view;
            });
    }
}