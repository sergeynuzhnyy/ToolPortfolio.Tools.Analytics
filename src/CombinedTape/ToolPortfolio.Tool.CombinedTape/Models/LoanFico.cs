using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanFico : IEquatable<LoanFico>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "LoanNumber")] 
    public string LoanId { get; set; }

    [ToolField(Header = "B1XpScore")] 
    public decimal B1XpScore { get; set; }

    [ToolField(Header = "B1EfScore")] 
    public decimal B1EfScore { get; set; }

    [ToolField(Header = "B1TuScore")] 
    public decimal B1TuScore { get; set; }

    [ToolField(Header = "B2XpScore")] 
    public decimal B2XpScore { get; set; }

    [ToolField(Header = "B2EfScore")] 
    public decimal B2EfScore { get; set; }

    [ToolField(Header = "B2TuScore")] 
    public decimal B2TuScore { get; set; }

    [ToolIgnore]
    public decimal Median1 => GetFicoScore([ B1XpScore, B1EfScore, B1TuScore ]);
    [ToolIgnore]
    public decimal Median2 => GetFicoScore([ B2XpScore, B2EfScore, B2TuScore ]);
    
#pragma warning disable  CS8618

    #endregion


    private decimal GetFicoScore(decimal[] values)
    {
        Array.Sort(values);
        var middle = values[1];
        return middle != 0 
            ? middle 
            : values[2] != 0 
                ? values[2] 
                : 0;
    }
    
    
    #region IEquatable
    
    public bool Equals(LoanFico? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return LoanId == other.LoanId;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((LoanFico)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();

    #endregion
    
    public override string ToString() => LoanId;
}