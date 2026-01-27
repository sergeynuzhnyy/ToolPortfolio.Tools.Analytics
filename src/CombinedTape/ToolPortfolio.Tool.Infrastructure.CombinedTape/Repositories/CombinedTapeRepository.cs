using System.Collections.ObjectModel;
using System.Data;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Core.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Infrastructure.Repositories;
using ToolPortfolio.Tool.CombinedTape.Dto;
using ToolPortfolio.Tool.CombinedTape.Services;

namespace ToolPortfolio.Tool.Infrastructure.CombinedTape.Repositories;

public class CombinedTapeRepository : ICombinedTapeRepository
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<CombinedTapeRepository> _logger;

    public CombinedTapeRepository(
        [FromKeyedServices(DbContextType.Local)] IDbContext dbContext,
        ILogger<CombinedTapeRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }
    
    
    public async Task<ICollection<HashedBorrowerDto>> GetHashedBorrowerCollectionAsync(
        IDbTransaction? transaction = null,
        CancellationToken ct = default)
    {
        const string prefix = "[HASHED BORROWERS DAPPER]";

        try
        {
            await using var connection = await _dbContext.GetOpenConnectionAsync(null, ct).ConfigureAwait(false);
            const string query = "SELECT Id, Hash FROM HASHED_BORROWERS";
            var borrowers = await connection.QueryAsync<HashedBorrowerDto>(query, transaction: transaction)
                .ConfigureAwait(false);
            return new Collection<HashedBorrowerDto>(borrowers.ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{prefix} [GET] {message}", prefix, ex.Message);
            throw;
        }
    }

    public async Task InsertHashedBorrowersAsync(
        ICollection<HashedBorrowerDto> borrowers,
        IDbTransaction? transaction = null,
        CancellationToken ct = default)
    {
        const string prefix = "[HASHED BORROWERS DAPPER]";

        try
        {
            await using var connection = await _dbContext.GetOpenConnectionAsync(null, ct).ConfigureAwait(false);
            const string query = "INSERT OR IGNORE INTO HASHED_BORROWERS (Hash) VALUES (@Hash);";

            await connection.ExecuteAsync(query, borrowers, transaction: transaction);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{prefix} [INSERT] {message}", prefix, ex.Message);
            throw;
        }
    }
}