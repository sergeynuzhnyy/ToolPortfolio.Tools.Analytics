using System.Runtime.Loader;
using Microsoft.Extensions.DependencyInjection;
using ToolPortfolio.Contracts.Interfaces;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Infrastructure.Repositories;
using ToolPortfolio.Tool.Infrastructure.ScheduledBalance.Repositories;
using ToolPortfolio.Tool.Interfaces;
using ToolPortfolio.Tool.ScheduledBalance.Services;
using ToolPortfolio.Tool.Services;
using ToolPortfolio.Tool.UI.ScheduledBalance;
using ToolPortfolio.Tool.UI.ScheduledBalance.ViewModels;
using ToolPortfolio.Tool.UI.ScheduledBalance.Views;
using ToolPortfolio.Tool.ViewModels;
using ToolPortfolio.Tool.Views;

namespace ToolPortfolio.Tool.Plugin.ScheduledBalance;

public class ScheduledBalancePlugin : IToolPlugin
{
    public void Register(IServiceCollection services)
    {
        services.AddTransient<IToolService, ScheduledBalanceToolService>()
            .AddTransient<IScheduledBalanceRepository, ScheduledBalanceRepository>()
            .AddSingleton<IStartupTask, ScheduledBalanceDbMapping>()
            .AddKeyedTransient(typeof(IToolViewModel), typeof(ScheduledBalanceToolService), typeof(ScheduledBalanceViewModel))
            .AddKeyedTransient(typeof(ToolView), typeof(ScheduledBalanceToolService), (sp, _) =>
            {
                ScheduledBalanceView view = new()
                {
                    DataContext =
                        sp.GetRequiredKeyedService(typeof(IToolViewModel), typeof(ScheduledBalanceToolService))
                };
                return view;
            });
    }
}