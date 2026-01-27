using System.Data;
using ToolPortfolio.Tool.Contracts.ScheduledBalance.Dto;

namespace ToolPortfolio.Tool.ScheduledBalance.Services;

public interface IScheduledBalanceRepository
{
    Task<ICollection<LoanScheduledBalanceDto>> QodbcGetScheduledBalancesAsync(
        ScheduledBalanceRequestDto request,
        IDbTransaction? transaction = null, 
        CancellationToken token = default);
}