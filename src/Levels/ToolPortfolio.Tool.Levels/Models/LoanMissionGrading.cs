using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.Levels.Models;

[ToolTable(Name = "Rating Agency Grades", TitleFirstColumnMainHeader = ["Loan ID"], HasSecondaryHeader = true,
    TitleFirstColumnSecondaryHeader = ["LOAN INFORMATION"])]
public class LoanMissionGrading : IEquatable<LoanMissionGrading>
{
#pragma warning disable  CS8618

    [ToolField(Header = "Loan ID", SecondaryHeader = "LOAN INFORMATION")]
    public string LoanId { get; init; }
    
    [ToolField(Header = "S&P", SecondaryHeader = "FINAL CREDIT LOAN GRADES")]
    public string FinalCreditGrade { get; set; }
    
    [ToolField(Header = "S&P", SecondaryHeader = "FINAL PROPERTY LOAN GRADES")]
    public string FinalValuationGrade { get; set; }
    
    [ToolField(Header = "S&P", SecondaryHeader = "FINAL COMPLIANCE LOAN GRADES")]
    public string FinalComplianceGrade { get; set; }

#pragma warning restore CS8618

    
    public bool Equals(LoanMissionGrading? other)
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
        return Equals((LoanMissionGrading)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();

    public override string ToString() => LoanId;
}