using System.Text.Json;
using System.Text.Json.Serialization;
using ToolPortfolio.Shared.Extensions;

namespace ToolPortfolio.Tool.AsfToPortfolio.Models;

public class Geomap : IEquatable<Geomap>
{
    #region Properties
    
#pragma warning disable  CS8618
    
    [JsonPropertyName("ZIPCODE")]
    public int ZipCode { get; init; } 
    
    [JsonPropertyName("CBSA")]
    public string? Cbsa { get; set; } 
    
#pragma warning disable  CS8618

    #endregion

    #region IEquatable
    
    public bool Equals(Geomap? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return ZipCode == other.ZipCode;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Geomap)obj);
    }

    public override int GetHashCode() => ZipCode.GetHashCode();

    #endregion

    public override string ToString() => $"ZIPCODE {ZipCode}, CBSA {Cbsa}";


    public static Geomap[] GetLocations(byte[] data) =>
        JsonSerializer.Deserialize<Geomap[]>(data)
            ?? throw new Exception("Can't deserialize locations");


    public static string? GetMsaFromZip(HashSet<Geomap> geomaps, string zip)
    {
        if (zip.Contains('-'))
        {
            zip = zip.Split('-')[0];
        }

        var zipCode = zip.TryGetInt();
        return zipCode is null ? null : GetMsaFromZip(geomaps, zipCode.Value);
    }

    public static string? GetMsaFromZip(HashSet<Geomap> geomaps, int zip) =>
        geomaps.TryGetValue(new Geomap { ZipCode = zip }, out var geomap)
        && !string.IsNullOrWhiteSpace(geomap.Cbsa)
            ? geomap.Cbsa.Replace("Metropolitan Statistical Area", "MSA")
            : null;
}