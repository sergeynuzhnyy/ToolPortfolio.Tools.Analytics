using System.Globalization;

namespace ToolPortfolio.Tool.AsfStrats.Models;

internal class Location : IEquatable<Location>
{
    private readonly string _city;
    private readonly string _state;

    public string City => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(_city.ToLower());
    public string State => CultureInfo.CurrentCulture.TextInfo.ToUpper(_state);

    internal Location(string city, string state)
    {
        _city = city;
        _state = state;
    }


    public override string ToString() => $"{City}, {State}";

    public bool Equals(Location? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return ToString() == other.ToString();
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Location)obj);
    }

    public override int GetHashCode() => ToString().GetHashCode();
}