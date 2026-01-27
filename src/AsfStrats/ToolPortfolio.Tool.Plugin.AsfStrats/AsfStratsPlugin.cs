using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Contracts.Interfaces;
using ToolPortfolio.Tool.Interfaces;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.UI.AsfStrats;
using ToolPortfolio.Tool.UI.AsfStrats.ViewModels;
using ToolPortfolio.Tool.UI.AsfStrats.Views;
using ToolPortfolio.Tool.ViewModels;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.AsfStrats;

public class AsfStratsPlugin : IToolPlugin
{
    public void Register(IServiceCollection services)
    {
        services.AddTransient<IToolService, AsfStratsToolService>()
            .AddKeyedTransient<IToolViewModel, AsfStratsViewModel>(typeof(AsfStratsToolService))
            .AddKeyedTransient(typeof(ToolView), typeof(AsfStratsToolService), (sp, _) =>
            {
                AsfStratsView view = new()
                {
                    DataContext = sp.GetRequiredKeyedService(typeof(IToolViewModel), typeof(AsfStratsToolService))
                };
                return view;
            });
    }
}