using System.Data;
using ToolPortfolio.Tool.CombinedTape.Dto;

namespace ToolPortfolio.Tool.CombinedTape.Services;

public interface ICombinedTapeRepository
{
    Task<ICollection<HashedBorrowerDto>> GetHashedBorrowerCollectionAsync(IDbTransaction? transaction = null,
        CancellationToken ct = default);

    Task InsertHashedBorrowersAsync(ICollection<HashedBorrowerDto> borrowers, IDbTransaction? transaction = null,
        CancellationToken ct = default);
}