using System.Security.Cryptography;
using System.Text;
using ToolPortfolio.Contracts.Attributes;
using ToolPortfolio.Shared.Extensions;

namespace ToolPortfolio.Tool.CombinedTape.Models;

[ToolTable(TitleFirstColumnMainHeader = ["Loan"])]
public class LoanSecuritization : IEquatable<LoanSecuritization>
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan")]
    public string LoanId { get; set; }
    
    
    [ToolField(Header = "Borr Name")]
    public string? BorrowerName { get; set; }
    
    
    [ToolField(Header = "Borrower 1 Name")]
    public string? Borrower1Name { get; set; }
    
    [ToolField(Header = "Borrower 1 SSN")]
    public string? Borrower1Ssn { get; set; }
    
    [ToolField(Header = "Borrower 1 Birthday", IsRequired = false)]
    public DateTime? Borrower1Birthday { get; set; }
    
    
    [ToolField(Header = "Borrower 2 Name")]
    public string? Borrower2Name { get; set; }
    
    [ToolField(Header = "Borrower 2 SSN")]
    public string? Borrower2Ssn { get; set; }
    
    [ToolField(Header = "Borrower 2 Birthday", IsRequired = false)]
    public DateTime? Borrower2Birthday { get; set; }
    
    
    [ToolField(Header = "Co Borrower Name")]
    public string? CoBorrowerName { get; set; }
    
    [ToolField(Header = "Co Borrower SSN")]
    public string? CoBorrowerSsn { get; set; }
    
    [ToolField(Header = "Co Borrower Birthday", IsRequired = false)]
    public DateTime? CoBorrowerBirthday { get; set; }
    
    
    [ToolField(Header = "ITIN")]
    public string Itin { get; set; }
    
#pragma warning disable  CS8618

    #endregion


    public (string Borrower, string? Birthday, string? Ssn) GetBorrowerInfo()
    {
        var success = false;
        var borrower = "";
        var birthday = "";
        var ssn = "";
        
        if (!BorrowerName.IsNullOrWhiteSpace())
        {
            if (BorrowerName.EqualsIgnoreCase(Borrower1Name))
            {
                borrower = Borrower1Name!;
                birthday = Borrower1Birthday?.ToString("MM/dd/yyyy");
                ssn = Borrower1Ssn;

                success = true;
            }
            else if (BorrowerName.EqualsIgnoreCase(Borrower2Name))
            {
                borrower = Borrower2Name!;
                birthday = Borrower2Birthday?.ToString("MM/dd/yyyy");
                ssn = Borrower2Ssn;

                success = true;
            }
            else if (BorrowerName.EqualsIgnoreCase(CoBorrowerName))
            {
                borrower = CoBorrowerName!;
                birthday = CoBorrowerBirthday?.ToString("MM/dd/yyyy");
                ssn = CoBorrowerSsn;

                success = true;
            }
            
            if (success) return (borrower, birthday, ssn);
        }
        
        if (!Borrower1Name.IsNullOrWhiteSpace())
        {
            borrower = Borrower1Name!;
            birthday = Borrower1Birthday?.ToString("MM/dd/yyyy");
            ssn = Borrower1Ssn;
        }
        else if (!Borrower2Name.IsNullOrWhiteSpace())
        {
            borrower = Borrower2Name!;
            birthday = Borrower2Birthday?.ToString("MM/dd/yyyy");
            ssn = Borrower2Ssn;
        }
        else if (!CoBorrowerName.IsNullOrWhiteSpace())
        {
            borrower = CoBorrowerName!;
            birthday = CoBorrowerBirthday?.ToString("MM/dd/yyyy");
            ssn = CoBorrowerSsn;
        }
        else
        {
            borrower = BorrowerName ?? "";
        }
        
        return (borrower, birthday, ssn);
    }

    public string GetBorrowerHashDataBase64()
    {
        var sb = new StringBuilder();
        var info = GetBorrowerInfo();
        var data = $"{info.Borrower}{info.Birthday}{info.Ssn}"
            .Replace("|PENDING|", "", StringComparison.OrdinalIgnoreCase)
            .ToLower();

        foreach (var c in data)
        {
            if (char.IsLetterOrDigit(c))
            {
                sb.Append(c);
            }
        }

        var shortBytes = SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString()));
        return Convert.ToBase64String(shortBytes);
    }

    
    #region IEquatable
    
    public bool Equals(LoanSecuritization? other)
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
        return Equals((LoanSecuritization)obj);
    }

    public override int GetHashCode() => LoanId.GetHashCode();

    #endregion
    
    public override string ToString() => LoanId;
}