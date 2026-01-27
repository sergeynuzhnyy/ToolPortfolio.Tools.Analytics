using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.ExcelComparer.Models;

public class ToolComparerLog
{
    #region Properties
    
#pragma warning disable  CS8618

    public int Hash { get; init; }
    public ExcelWorksheet Worksheet { get; init; }
    public string Header { get; init; }
    public ToolTable ToolTable1 { get; init; }
    public ToolTable ToolTable2 { get; init; }
    public ToolField ToolField1 { get; init; }
    public ToolField ToolField2 { get; init; }
    public ToolObject ToolObject1 { get; init; }
    public ToolObject ToolObject2 { get; init; }
    public string OldValue { get; init; }
    public string NewValue { get; init; }
    
#pragma warning disable  CS8618

    #endregion
    
}