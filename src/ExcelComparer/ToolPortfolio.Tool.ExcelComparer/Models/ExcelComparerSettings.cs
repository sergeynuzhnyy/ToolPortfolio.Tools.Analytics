namespace ToolPortfolio.Tool.ExcelComparer.Models;

public record ExcelComparerSettings
{
    public TemplateComparerEnum TemplateComparer { get; init; } = TemplateComparerEnum.Asf;
    public ExcelComparerTemplate? Template { get; init; } = null;
    public bool CompareOnlyScheme { get; init; } = false;
    public bool IgnoreCase { get; init; } = false;
    public bool IgnoreMissingWorksheets { get; init; } = false;
    public bool IgnoreOrderWorksheets { get; init; } = false;
    public bool IgnoreMissingColumns { get; init; } = false;
    public bool IgnoreOrderColumns { get; init; } = false;
    public bool IgnoreMissingValues { get; init; } = true;
    public bool IgnoreOrderValues { get; init; } = true;
    
}