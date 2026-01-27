using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.CombinedTape.Models;

[ToolTable(
    Name = "Rating Agency Grades",
    TitleFirstColumnMainHeader = ["Loan ID"],
    HasSecondaryHeader = true,
    TitleFirstColumnSecondaryHeader = ["LOAN INFORMATION"])]
public class LoanOpusGrades : IEquatable<LoanOpusGrades>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan ID", SecondaryHeader = "LOAN INFORMATION")] 
    public string LoanId { get; set; }

    [ToolField(Header = "Fitch", SecondaryHeader = "FINAL OVERALL LOAN GRADES")]
    public string FinalOverallLoanGradesFitch { get; set; }

    [ToolIgnore]
    public int Grade => FinalOverallLoanGradesFitch switch
    {
        "A" => 1,
        "B" => 2,
        "C" => 3,
        "D" => 4,
        "E" => 5,
        "F" => 6,
        "G" => 7,
        "H" => 8,
        _ => throw new Exception($"Unknown value 'Final Overall Loan Grades - Fitch' = '{FinalOverallLoanGradesFitch}'")
    };
    
#pragma warning disable  CS8618

    #endregion


    #region IEquatable

    public bool Equals(LoanOpusGrades? other)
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
        return Equals((LoanOpusGrades)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();

    #endregion

    public override string ToString() => LoanId;
}