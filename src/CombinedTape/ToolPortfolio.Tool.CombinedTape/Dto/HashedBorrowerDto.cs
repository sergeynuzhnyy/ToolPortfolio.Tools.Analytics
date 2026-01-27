namespace ToolPortfolio.Tool.CombinedTape.Dto;

public class HashedBorrowerDto : IEquatable<HashedBorrowerDto>
{
    public int Id { get; init; }
    public string Hash { get; init; } = string.Empty;

    
    public bool Equals(HashedBorrowerDto? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Hash == other.Hash;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((HashedBorrowerDto)obj);
    }

    public override int GetHashCode()
    {
        return Hash.GetHashCode();
    }
}