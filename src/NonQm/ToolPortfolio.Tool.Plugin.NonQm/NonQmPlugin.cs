using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Contracts.Interfaces;
using ToolPortfolio.Tool.Interfaces;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.UI.NonQm;
using ToolPortfolio.Tool.UI.NonQm.ViewModels;
using ToolPortfolio.Tool.UI.NonQm.Views;
using ToolPortfolio.Tool.ViewModels;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.NonQm;

public class NonQmPlugin : IToolPlugin
{
    public void Register(IServiceCollection services)
    {
        services.AddTransient<IToolService, NonQmToolService>()
            .AddKeyedTransient<IToolViewModel, NonQmViewModel>(typeof(NonQmToolService))
            .AddKeyedTransient(typeof(ToolView), typeof(NonQmToolService), (sp, _) =>
            {
                NonQmView view = new()
                {
                    DataContext = sp.GetRequiredKeyedService(typeof(IToolViewModel), typeof(NonQmToolService))
                };
                return view;
            });
    }
}