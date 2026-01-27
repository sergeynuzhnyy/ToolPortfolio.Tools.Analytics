namespace ToolPortfolio.Tool.Contracts.ExcelComparer.Dto;

public class ExcelComparerTemplateDto
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = "";
    public IReadOnlyList<ExcelWorksheetDto> Worksheets { get; init; } = [];


    public ExcelComparerTemplateDto()
    {
    }

    public ExcelComparerTemplateDto(ExcelComparerTemplateDto template)
    {
        Id = template.Id;
        Name = template.Name;
        Worksheets = template.Worksheets.Select(worksheet => new ExcelWorksheetDto(worksheet)).ToList();
    }
}