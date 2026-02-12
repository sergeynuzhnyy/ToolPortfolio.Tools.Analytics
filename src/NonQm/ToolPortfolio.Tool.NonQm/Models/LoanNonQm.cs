using ToolPortfolio.Shared.Extensions;

namespace ToolPortfolio.Tool.NonQm.Models;

public class LoanNonQm
{
    public string LoanId { get; set; }
    public decimal PrincipalBalance { get; set; }
    public string State { get; set; }
    public string PostalCode { get; set; }
    public decimal Ltv { get; set; }
    public decimal Cltv { get; set; }
    public int? BorrowerCreditScore { get; set; }
    public decimal InterestRate { get; set; }
    public string DdConditionsStatus { get; set; }
    public DateTime? DueDate { get; set; }
    public string OccupancyType { get; set; }
    public string LoanPurpose { get; set; }
    public string? RefinanceType { get; set; }
    public string Channel { get; set; }
    public string Residence { get; set; }
    public decimal? Dscr { get; set; }
    public decimal Dti { get; set; }
    public string DocumentationType { get; set; }
    public string InvestorName { get; set; }
    public string LoanOwner { get; set; }
    public int? PrepayMonth { get; set; }
    public int LienPosition { get; set; }
    public string? ShortTermRental { get; set; }
    public string SpMsa { get; set; }
    public string Itin { get; set; }
    public string PropertyClass { get; set; }
    public string CurrentWarehouseBank { get; set; }
    public string LoanProfile { get; set; }
    public string Originator { get; set; }
    
    public string Msa { get; set; }
    public int DqStatus { get; set; }
    public int Seasoning { get; set; }

    public decimal? ValueForLtv { get; set; }
    
    
    
    public LoanNonQm(
        LoanReport loanReport, 
        HashSet<Geomap> geomaps, 
        DateTime dateReport,
        LoanTape? loanTape = null)
    {
        LoanId = loanReport.LoanId;
        PrincipalBalance = loanReport.PrincipalBalance ?? 0;
        State = loanReport.PropertyState;
        PostalCode = loanReport.PropertyZip;
        Ltv = loanTape?.Ltv ?? loanReport.OriginalLtv;
        Cltv = loanTape?.Cltv ?? loanReport.Cltv;
        BorrowerCreditScore = loanReport.BorrowerCreditScore;
        InterestRate = loanReport.InterestRate;
        DdConditionsStatus = loanReport.DdConditionsStatus.IsNullOrWhiteSpace()
            ? "Not Applicable"
            : loanReport.DdConditionsStatus!;
        DueDate = loanReport.DueDate;
        OccupancyType = loanReport.OccupancyType;
        LoanPurpose = (loanReport.LoanPurpType.EqualsIgnoreCase("Refinance")
            ? loanReport.RefinanceType
            : loanReport.LoanPurpType) ?? "Not Applicable";
        RefinanceType = loanReport.RefinanceType;
        Channel = loanReport.OriginationChannel ?? "Not Applicable";
        Residence = loanReport.Residence ?? "Not Applicable";
        Dscr = loanReport.Dscr;
        Dti = loanReport.Dti;
        DocumentationType = loanReport.DocumentationType;
        InvestorName = loanReport.InvestorName;
        LoanOwner = loanReport.LoanOwner ?? "Not Applicable";
        PrepayMonth = loanReport.PrepayMonth ?? loanReport.PrepayYears * 12;
        LienPosition = loanReport.Lien;
        ShortTermRental = loanReport.ShortTermRental;
        SpMsa = loanReport.SpMsa ?? "Not Applicable";
        Itin = loanReport.Itin;
        PropertyClass = loanReport.PropertyClass ?? "Not Applicable";
        CurrentWarehouseBank = loanReport.CurrentWarehouseBank ?? "Not Applicable";
        LoanProfile = loanReport.LoanProfile ?? "Not Applicable";
        Originator = loanReport.Originator ?? "Not Applicable";
        
        Msa = Geomap.GetMsaFromZip(geomaps, PostalCode) ?? "Not Applicable";
        DqStatus = DueDate is null
            ? -1
            : (dateReport - DueDate.Value).Days switch
            {
                < 30 => 0,
                < 60 => 1,
                < 90 => 2,
                _ => 3
            };
        Seasoning = loanReport.Term - loanReport.RemTermCalc;
    }
}