using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.Levels.Models;

[ToolTable(Name = "Rating Agency Grades Summary", TitleFirstColumnMainHeader = ["Loan ID"])]
public class LoanClarifiiGrading : IEquatable<LoanClarifiiGrading>
{
#pragma warning disable  CS8618
    
    [ToolField(Header = "Investor Loan ID")]
    public string LoanId { get; init; }
    
    [ToolField(Header = "Final Credit Loan Grades S&P")]
    public string FinalCreditGrade { get; set; }
    
    [ToolField(Header = "Final Property Loan Grades S&P")]
    public string FinalValuationGrade { get; set; }
    
    [ToolField(Header = "Final Compliance Loan Grades S&P")]
    public string FinalComplianceGrade { get; set; }

#pragma warning restore CS8618

    public bool Equals(LoanClarifiiGrading? other)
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
        return Equals((LoanClarifiiGrading)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();

    public override string ToString() => LoanId;
}