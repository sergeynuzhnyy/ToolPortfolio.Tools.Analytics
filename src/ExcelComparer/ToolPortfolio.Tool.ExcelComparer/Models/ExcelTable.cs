using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.ExcelComparer.Models;

public class ExcelTable : ToolTable
{
    public sealed override string Name { get; init; }

    public ExcelTable() : this("Excel Object") { }
    public ExcelTable(string name)
    {
        Name = name;
    }
}