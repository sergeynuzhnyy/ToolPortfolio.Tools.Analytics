using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.CombinedTape.Models;

[ToolTable(Name = "Grading Report", TitleFirstColumnMainHeader = ["Loan ID"])]
public class LoanMaxwellGrades : IEquatable<LoanMaxwellGrades>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan ID")] 
    public string LoanId { get; set; }

    [ToolField(Header = "Final Loan Grade (Fitch)")]
    public string FinalLoanGradeFitch { get; set; }

    [ToolIgnore]
    public int Grade => FinalLoanGradeFitch switch
    {
        "A" => 1,
        "B" => 2,
        "C" => 3,
        "D" => 4,
        "E" => 5,
        "F" => 6,
        "G" => 7,
        "H" => 8,
        _ => throw new Exception($"Unknown value 'Final Loan Grade (Fitch)' = '{FinalLoanGradeFitch}'")
    };
    
#pragma warning disable  CS8618

    #endregion
    
    
    #region IEquatable
    
    public bool Equals(LoanMaxwellGrades? other)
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
        return Equals((LoanMaxwellGrades)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();

    #endregion
    
    public override string ToString() => LoanId;
}