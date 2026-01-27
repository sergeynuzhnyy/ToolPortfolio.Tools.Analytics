using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Contracts.Interfaces;
using ToolPortfolio.Tool.Interfaces;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.UI.SecondaryTrading.ViewModels;
using ToolPortfolio.Tool.UI.SecondaryTrading.Views;
using ToolPortfolio.Tool.ViewModels;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.SecondaryTrading;

public class SecondaryTradingPlugin : IToolPlugin
{
    public void Register(IServiceCollection services)
    {
        services.AddTransient<IToolService, SecondaryTradingToolService>()
            .AddKeyedTransient<IToolViewModel, SecondaryTradingViewModel>(typeof(SecondaryTradingToolService))
            .AddKeyedTransient(typeof(ToolView), typeof(SecondaryTradingToolService), (sp, _) =>
            {
                SecondaryTradingView view = new()
                {
                    DataContext =
                        sp.GetRequiredKeyedService(typeof(IToolViewModel), typeof(SecondaryTradingToolService))
                };
                return view;
            });
    }
}