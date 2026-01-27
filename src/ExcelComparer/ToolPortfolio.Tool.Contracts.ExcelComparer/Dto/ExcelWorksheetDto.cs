using ToolPortfolio.Contracts.Models;

namespace ToolPortfolio.Tool.Contracts.ExcelComparer.Dto;

public class ExcelWorksheetDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = "";
    public bool IgnoreWorksheet { get; init; } = false;
    public bool CompareData { get; init; } = true;
    public bool HasSecondaryHeader { get; init; } = false;
    public DataComparer ComparerWorksheetName { get; init; } = DataComparer.StartsWith;
    public IReadOnlyList<ExcelHeaderDto> Headers { get; init; } = [];

    
    public ExcelWorksheetDto()
    {
    }
    
    public ExcelWorksheetDto(ExcelWorksheetDto worksheet)
    {
        Name = worksheet.Name;
        IgnoreWorksheet = worksheet.IgnoreWorksheet;
        CompareData = worksheet.CompareData;
        HasSecondaryHeader = worksheet.HasSecondaryHeader;
        Headers = worksheet.Headers.Select(header => new ExcelHeaderDto(header)).ToList();
    }
}