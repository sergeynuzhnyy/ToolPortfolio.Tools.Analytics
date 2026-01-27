using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.CombinedTape.Models;

[ToolTable(Name = "Rating Agency Grades Detail", TitleFirstColumnMainHeader = ["Loan ID"])]
public class LoanMissionGrades : IEquatable<LoanMissionGrades>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan ID")] 
    public string LoanId { get; set; }

    [ToolField(Header = "Overall Final Loan Grade")]
    public string OverallFinalLoanGrade { get; set; }

    [ToolIgnore]
    public int Grade => OverallFinalLoanGrade switch
    {
        "A" => 1,
        "B" => 2,
        "C" => 3,
        "D" => 4,
        "E" => 5,
        "F" => 6,
        "G" => 7,
        "H" => 8,
        _ => throw new Exception($"Unknown value 'Overall Final Loan Grade' = '{OverallFinalLoanGrade}'")
    };
    
#pragma warning disable  CS8618

    #endregion


    #region IEquatable

    public bool Equals(LoanMissionGrades? other)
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
        return Equals((LoanMissionGrades)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();

    #endregion

    public override string ToString() => LoanId;
}