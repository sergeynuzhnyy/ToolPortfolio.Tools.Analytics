namespace ToolPortfolio.Tool.NonQm.Models;

public class LoanTape : IEquatable<LoanTape>
{
    #region Properties
    
#pragma warning disable  CS8618

    public string LoanId { get; init; }
    public decimal Ltv { get; init; }
    public decimal Cltv { get; init; }
    
#pragma warning disable  CS8618

    #endregion

    public LoanTape(LoanAsf loanAsf, LoanValuation loanValuation)
    {
        Ltv = Math.Round(loanAsf.OriginalLoanAmount / loanValuation.ValueForLtv, 12);
        Cltv = Math.Round(
            (loanAsf.OriginalLoanAmount + (loanAsf.SeniorLoanAmounts ?? 0) + (loanAsf.JuniorMortgageBalance ?? 0)) /
            loanValuation.ValueForLtv, 12);
    }
    
    #region IEquatable

    public bool Equals(LoanTape? other)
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
        return Equals((LoanTape)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();
    
    #endregion

    public override string ToString() => LoanId;
}