using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Contracts.Interfaces;
using ToolPortfolio.Tool.Interfaces;
using ToolPortfolio.Tool.UI.Levels.ViewModels;
using ToolPortfolio.Tool.UI.Levels.Views;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.ViewModels;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.Levels;

public class LevelsPlugin : IToolPlugin
{
    public void Register(IServiceCollection services)
    {
        services.AddTransient<IToolService, LevelsToolService>()
            .AddKeyedTransient<IToolViewModel, LevelsViewModel>(typeof(LevelsToolService))
            .AddKeyedTransient(typeof(ToolView), typeof(LevelsToolService), (sp, _) =>
            {
                LevelsView view = new()
                {
                    DataContext = sp.GetRequiredKeyedService(typeof(IToolViewModel), typeof(LevelsToolService))
                };
                return view;
            });
    }
}