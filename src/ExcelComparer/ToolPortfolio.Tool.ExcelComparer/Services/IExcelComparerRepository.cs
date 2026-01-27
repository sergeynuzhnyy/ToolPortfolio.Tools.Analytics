using System.Data;
using ToolPortfolio.Tool.Contracts.ExcelComparer.Dto;

namespace ToolPortfolio.Tool.ExcelComparer.Services;

public interface IExcelComparerRepository
{
    Task<ICollection<ExcelComparerTemplateDto>> GetExcelComparerTemplatesAsync(IDbTransaction? transaction = null,
        CancellationToken ct = default);

    Task InsertExcelComparerTemplatesAsync(ICollection<ExcelComparerTemplateDto> templates, IDbTransaction? transaction = null,
        CancellationToken ct = default);

    Task RemoveExcelComparerTemplatesAsync(ICollection<ExcelComparerTemplateDto> template, IDbTransaction? transaction = null,
        CancellationToken ct = default);
}