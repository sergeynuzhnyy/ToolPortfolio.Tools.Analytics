namespace ToolPortfolio.Tool.ExcelComparer.Models;

public partial class ExcelComparerTemplate : IEquatable<ExcelComparerTemplate>
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = "";
    public IReadOnlyList<ExcelWorksheet> Worksheets { get; init; } = [];


    public bool Equals(ExcelComparerTemplate? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id.Equals(other.Id) && Name == other.Name;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((ExcelComparerTemplate)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name);
    }

    public override string ToString() => Name;
}