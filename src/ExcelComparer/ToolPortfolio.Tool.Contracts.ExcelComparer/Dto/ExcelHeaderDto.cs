namespace ToolPortfolio.Tool.Contracts.ExcelComparer.Dto;

public class ExcelHeaderDto
{
    public Guid Id { get; init; }
    public string Header { get; init; }
    public string? SecondaryHeader { get; init; }
    public ExcelHeaderDto? RenamedHeader { get; init; }

    public ExcelHeaderDto()
    {
        Id = Guid.NewGuid();
        Header = string.Empty;
    }
    
    public ExcelHeaderDto(ExcelHeaderDto header)
    {
        Header = header.Header;
        SecondaryHeader = header.SecondaryHeader;
        if (header.RenamedHeader is not null)
        {
            RenamedHeader = new ExcelHeaderDto(header.RenamedHeader);
        }
    }
}