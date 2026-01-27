using ToolPortfolio.Contracts.Models;

namespace ToolPortfolio.Tool.ExcelComparer.Models;

public class ExcelWorksheet : IEquatable<ExcelWorksheet>
{
    public string Name { get; init; } = string.Empty;
    public bool IgnoreWorksheet { get; init; } = false;
    public bool CompareData { get; init; } = true;
    public bool HasSecondaryHeader { get; init; } = false;
    public DataComparer ComparerWorksheetName { get; init; } = DataComparer.StartsWith;
    public IReadOnlyList<ExcelHeader> Headers { get; init; } = [];

    
    public bool Equals(ExcelWorksheet? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Name == other.Name;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((ExcelWorksheet)obj);
    }

    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }
}