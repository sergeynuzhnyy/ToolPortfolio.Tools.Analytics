using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using ToolPortfolio.Contracts.Interfaces;
using ToolPortfolio.Shared.Extensions;

namespace ToolPortfolio.Tool.ExcelComparer.Models;

public class ExcelHeader : IEquatable<ExcelHeader>
{
    public string Header { get; init; }
    public string? SecondaryHeader { get; init; }
    public ExcelHeader? RenamedHeader { get; init; }

    public string ActualHeader => RenamedHeader is not null ? RenamedHeader.Header : Header;
    public string? ActualSecondaryHeader => RenamedHeader is not null ? RenamedHeader.SecondaryHeader : SecondaryHeader;

    public ExcelHeader() : this(string.Empty)
    {
    }

    public ExcelHeader(string header, string? secondaryHeader = "", ExcelHeader? renamedHeader = null)
    {
        Header = header;
        SecondaryHeader = secondaryHeader;
        RenamedHeader = renamedHeader;
    }

    public bool Equals(ExcelHeader? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Header.EqualsIgnoreCase(other.Header) && SecondaryHeader.EqualsIgnoreCase(other.SecondaryHeader);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((ExcelHeader)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Header, SecondaryHeader);
    }

    public override string ToString() => SecondaryHeader.IsNullOrWhiteSpace() ? Header : $"{SecondaryHeader}.{Header}";
}