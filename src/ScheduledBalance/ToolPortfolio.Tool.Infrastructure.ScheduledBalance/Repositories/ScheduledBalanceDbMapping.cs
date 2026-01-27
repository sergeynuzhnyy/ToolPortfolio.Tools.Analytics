using Dapper;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.Contracts.ScheduledBalance.Dto;

namespace ToolPortfolio.Tool.Infrastructure.ScheduledBalance.Repositories;

public class ScheduledBalanceDbMapping : IStartupTask
{
    public Task RunAsync(CancellationToken ct = default)
    {
        SqlMapper.SetTypeMap(typeof(LoanScheduledBalanceDto),
            new CustomPropertyTypeMap(typeof(LoanScheduledBalanceDto),
                (type, column) =>
                    type.GetProperties().First(property => property.GetHeader().EqualsIgnoreCase(column))
                    ?? throw new Exception($"[SqlMapper] Invalid Column Name '{column}' in '{type.Name}'")
            ));
        
        return Task.CompletedTask;
    }
}