using System.Data;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ToolPortfolio.Core.Models;
using ToolPortfolio.Core.Services;
using ToolPortfolio.Tool.Contracts.ExcelComparer.Dto;
using ToolPortfolio.Tool.ExcelComparer.Services;

namespace ToolPortfolio.Tool.Infrastructure.ExcelComparer.Repositories;

public class ExcelComparerRepository : IExcelComparerRepository
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<ExcelComparerRepository> _logger;

    public ExcelComparerRepository(
        [FromKeyedServices(DbContextType.Local)] IDbContext dbContext,
        ILogger<ExcelComparerRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }


    public async Task<ICollection<ExcelComparerTemplateDto>> GetExcelComparerTemplatesAsync(
        IDbTransaction? transaction = null,
        CancellationToken ct = default)
    {
        const string prefix = "[EXCEL COMPARER TEMPLATES DAPPER]";

        try
        {
            await using var connection = await _dbContext.GetOpenConnectionAsync(null, ct).ConfigureAwait(false);
            const string query = "SELECT template.Id " +
                                 "     , template.Name " +
                                 "     , worksheet.Id AS worksheetSplit " +
                                 "     , worksheet.Id " +
                                 "     , worksheet.Name " +
                                 "     , worksheet.IgnoreWorksheet " +
                                 "     , worksheet.CompareData " +
                                 "     , worksheet.HasSecondaryHeader " +
                                 "     , worksheet.ComparerWorksheetName " +
                                 "     , NULL AS headerSplit " +
                                 "     , header.Id " +
                                 "     , header.Header " +
                                 "     , header.SecondaryHeader " +
                                 "     , NULL AS renamedHeaderSplit " +
                                 "     , renamedHeader.Id " +
                                 "     , renamedHeader.Header " +
                                 "     , renamedHeader.SecondaryHeader " +
                                 "FROM EXCEL_COMPARER_TEMPLATE template " +
                                 "LEFT JOIN EXCEL_WORKSHEET worksheet ON template.Id = worksheet.TemplateId " +
                                 "LEFT JOIN EXCEL_HEADER header ON worksheet.Id = header.WorksheetId " +
                                 "LEFT JOIN EXCEL_HEADER renamedHeader ON header.Id = renamedHeader.ParentHeaderId ";

            var result = (await connection
                    .QueryAsync<
                        ExcelComparerTemplateDto, 
                        ExcelWorksheetDto?, 
                        ExcelHeaderDto?, 
                        ExcelHeaderDto?,
                        (ExcelComparerTemplateDto Template, ExcelWorksheetDto? Worksheet, ExcelHeaderDto? Header, ExcelHeaderDto? RenamedHeader)>(
                        query,
                        (template, worksheet, header, renamedHeader) => (template, worksheet, header, renamedHeader),
                        splitOn: "worksheetSplit, headerSplit, renamedHeaderSplit")
                    .ConfigureAwait(false))
                .ToArray();
            
            var templates = result
                .GroupBy(itemByTemplate => itemByTemplate.Template.Id)
                .Select(groupByTemplate => new ExcelComparerTemplateDto
                {
                    Id = groupByTemplate.Key,
                    Name = groupByTemplate.First().Template.Name,
                    Worksheets = groupByTemplate
                        .Where(itemByWorksheet => itemByWorksheet.Worksheet is not null)
                        .GroupBy(itemByWorksheet => itemByWorksheet.Worksheet!.Id)
                        .Select(groupByWorksheet => new ExcelWorksheetDto
                        {
                            Id = groupByWorksheet.Key,
                            Name = groupByWorksheet.First().Worksheet!.Name,
                            IgnoreWorksheet = groupByWorksheet.First().Worksheet!.IgnoreWorksheet,
                            CompareData = groupByWorksheet.First().Worksheet!.CompareData,
                            HasSecondaryHeader = groupByWorksheet.First().Worksheet!.HasSecondaryHeader,
                            ComparerWorksheetName = groupByWorksheet.First().Worksheet!.ComparerWorksheetName,
                            Headers = groupByWorksheet
                                .Where(itemByHeader => itemByHeader.Header is not null)
                                .GroupBy(itemByHeader => itemByHeader.Header!.Id)
                                .Select(groupByHeader =>
                                {
                                    var hasRenamedHeader = !string.IsNullOrWhiteSpace(groupByHeader.First().RenamedHeader?.Header);
                                    var header = new ExcelHeaderDto
                                    {
                                        Header = groupByHeader.First().Header!.Header,
                                        SecondaryHeader = groupByHeader.First().Header!.SecondaryHeader,
                                        RenamedHeader = hasRenamedHeader
                                            ? new ExcelHeaderDto(groupByHeader.First().RenamedHeader!)
                                            : null
                                    };
                                    return header;
                                })
                                .ToList()
                        }).ToList()
                }).ToArray();

            return templates;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{prefix} [GET] {message}", prefix, ex.Message);
            throw;
        }
    }

    public async Task InsertExcelComparerTemplatesAsync(
        ICollection<ExcelComparerTemplateDto> templates,
        IDbTransaction? transaction = null,
        CancellationToken ct = default)
    {
        const string prefix = "[EXCEL COMPARER TEMPLATES DAPPER]";

        try
        {
            await using var connection = await _dbContext.GetOpenConnectionAsync(null, ct).ConfigureAwait(false);
            await using var insertTransaction = await connection.BeginTransactionAsync(ct);

            const string queryTemplates =
                "INSERT OR IGNORE INTO EXCEL_COMPARER_TEMPLATE (Id, Name) VALUES (@Id, @Name);";
            await connection.ExecuteAsync(
                queryTemplates,
                templates.Select(template => new { template.Id, template.Name }),
                transaction: transaction ?? insertTransaction);

            const string queryWorksheets =
                "INSERT OR IGNORE INTO EXCEL_WORKSHEET (Id, Name, IgnoreWorksheet, CompareData, HasSecondaryHeader, ComparerWorksheetName, TemplateId) " +
                "VALUES (@Id, @Name, @IgnoreWorksheet, @CompareData, @HasSecondaryHeader, @ComparerWorksheetName, @TemplateId);";
            var worksheetItems = templates.SelectMany(template => template.Worksheets.Select(worksheet => new
            {
                Id = Guid.NewGuid(),
                worksheet.Name,
                worksheet.IgnoreWorksheet,
                worksheet.CompareData,
                worksheet.HasSecondaryHeader,
                worksheet.ComparerWorksheetName,
                TemplateId = template.Id,
                worksheet.Headers
            })).ToArray();
            await connection.ExecuteAsync(
                queryWorksheets,
                worksheetItems,
                transaction: transaction ?? insertTransaction);

            const string queryHeaders =
                "INSERT OR IGNORE INTO EXCEL_HEADER (Id, Header, SecondaryHeader, WorksheetId) " +
                "VALUES (@Id, @Header, @SecondaryHeader, @WorksheetId);";
            var headerItems = worksheetItems.SelectMany(worksheet => worksheet.Headers.Select(header => new
            {
                Id = Guid.NewGuid(),
                header.Header,
                header.SecondaryHeader,
                WorksheetId = worksheet.Id,
                header.RenamedHeader
            })).ToArray();
            await connection.ExecuteAsync(
                queryHeaders,
                headerItems,
                transaction: transaction ?? insertTransaction);

            const string queryRenamedHeaders =
                "INSERT OR IGNORE INTO EXCEL_HEADER (Id, Header, SecondaryHeader, ParentHeaderId) " +
                "VALUES (@Id, @Header, @SecondaryHeader, @ParentHeaderId);";
            var renamedHeaderItems = headerItems.Where(header => header.RenamedHeader is not null)
                .Select(header => new
                {
                    Id = Guid.NewGuid(),
                    header.RenamedHeader!.Header,
                    header.RenamedHeader.SecondaryHeader,
                    ParentHeaderId = header.Id
                }).ToArray();
            await connection.ExecuteAsync(
                queryRenamedHeaders,
                renamedHeaderItems,
                transaction: transaction ?? insertTransaction);
            
            await insertTransaction.CommitAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{prefix} [INSERT] {message}", prefix, ex.Message);
            throw;
        }
    }

    public async Task RemoveExcelComparerTemplatesAsync(
        ICollection<ExcelComparerTemplateDto> templates,
        IDbTransaction? transaction = null,
        CancellationToken ct = default)
    {
        const string prefix = "[EXCEL COMPARER TEMPLATES DAPPER]";

        try
        {
            await using var connection = await _dbContext.GetOpenConnectionAsync(null, ct).ConfigureAwait(false);
            const string query = "DELETE FROM EXCEL_COMPARER_TEMPLATE WHERE Id = @Id;";

            await connection.ExecuteAsync(query, templates.Select(template => new { template.Id }),
                transaction: transaction);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{prefix} [REMOVE] {message}", prefix, ex.Message);
            throw;
        }
    }
}