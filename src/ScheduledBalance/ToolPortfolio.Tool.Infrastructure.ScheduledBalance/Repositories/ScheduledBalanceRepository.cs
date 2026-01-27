using System.Collections.ObjectModel;
using System.Data;
using System.Reflection;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Core.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Infrastructure.Repositories;
using ToolPortfolio.Tool.Contracts.ScheduledBalance.Dto;
using ToolPortfolio.Tool.ScheduledBalance.Services;

namespace ToolPortfolio.Tool.Infrastructure.ScheduledBalance.Repositories;

public class ScheduledBalanceRepository : IScheduledBalanceRepository
{
    private readonly IDbContext _dbContext;
    private readonly IFileHelperService _fileHelperService;
    private readonly ILogger<ScheduledBalanceRepository> _logger;

    public ScheduledBalanceRepository(
        [FromKeyedServices(DbContextType.Qodbc)] IDbContext dbContext,
        IFileHelperService fileHelperService,
        ILogger<ScheduledBalanceRepository> logger)
    {
        _dbContext = dbContext;
        _fileHelperService = fileHelperService;
        _logger = logger;
    }
    
    
    public async Task<ICollection<LoanScheduledBalanceDto>> QodbcGetScheduledBalancesAsync(
        ScheduledBalanceRequestDto request,
        IDbTransaction? transaction = null,
        CancellationToken token = default)
    {
        const string prefix = "[SCHEDULED BALANCES DAPPER]";

        try
        {
            var asm = Assembly.GetExecutingAssembly();
            var fileBytes = await _fileHelperService
                .GetEmbeddedResourceAsync(asm, "scheduled_balance.min.sql.zip", token).ConfigureAwait(false);
            var queryBytes = await _fileHelperService.UnzipOneFileAsync(fileBytes, token).ConfigureAwait(false);
            var query = await _fileHelperService.ReadAllTextAsync(queryBytes, token).ConfigureAwait(false);

            var parameters = new DynamicParameters();
            parameters.Add(
                name: "@cutoff_date",
                value: request.CutoffDate ?? DateTime.Now,
                dbType: DbType.DateTime,
                direction: ParameterDirection.Input);

            ConnectionParameters connectionParameters = new(request.Username, request.Password);
            await using var connection = await _dbContext
                .GetOpenConnectionAsync(connectionParameters, token)
                .ConfigureAwait(false);

            var result = await connection.QueryAsync<LoanScheduledBalanceDto>(
                new CommandDefinition(
                    commandText: query,
                    parameters: parameters,
                    commandTimeout: 600,
                    cancellationToken: token)).ConfigureAwait(false);

            return new Collection<LoanScheduledBalanceDto>(result.ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{prefix} {message}", prefix, ex.Message);
            throw;
        }
    }
}