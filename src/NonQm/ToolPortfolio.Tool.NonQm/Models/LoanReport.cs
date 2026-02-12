using ToolPortfolio.Contracts.Attributes;

namespace ToolPortfolio.Tool.NonQm.Models;

[ToolTable(TitleFirstColumnMainHeader = ["Loan"])]
public class LoanReport
{
    #region Properties
    
#pragma warning disable  CS8618

    [ToolField(Header = "Loan")]
    public string LoanId { get; set; }
    
    [ToolField(Header = "Prin Bal")]
    public decimal? PrincipalBalance { get; set; }
    
    [ToolField(Header = "Prop State")]
    public string PropertyState { get; set; }
    
    [ToolField(Header = "Prop Zip")]
    public string PropertyZip { get; set; }
    
    [ToolField(Header = "Orig LTV")]
    public decimal OriginalLtv { get; set; }
    
    [ToolField(Header = "CLTV")]
    public decimal Cltv { get; set; }
    
    [ToolField(Header = "Borr Credit Score")]
    public int? BorrowerCreditScore { get; set; }
    
    [ToolField(Header = "Int Rate")]
    public decimal InterestRate { get; set; }
    
    [ToolField(Header = "DD Conditions Status")]
    public string? DdConditionsStatus { get; set; }
    
    [ToolField(Header = "DD Firm")]
    public string? DdFirm { get; set; }
    
    [ToolField(Header = "Due Date")]
    public DateTime? DueDate { get; set; }
    
    [ToolField(Header = "Loan Product")]
    public string? LoanProduct { get; set; }
    
    [ToolField(Header = "Loan Plan Name")]
    public string? LoanPlanName { get; set; }
    
    [ToolField(Header = "Occupancy Type")]
    public string OccupancyType { get; set; }
    
    [ToolField(Header = "Loan Purp Type")]
    public string? LoanPurpType { get; set; }
    
    [ToolField(Header = "Refinance Type")]
    public string? RefinanceType { get; set; }
    
    [ToolField(Header = "Origination Channel")]
    public string? OriginationChannel { get; set; }
    
    [ToolField(Header = "Residence")]
    public string? Residence { get; set; }
    
    [ToolField(Header = "DSCR")]
    public decimal? Dscr { get; set; }
    
    [ToolField(Header = "DTI")]
    public decimal Dti { get; set; }
    
    [ToolField(Header = "Documentation Type")]
    public string DocumentationType { get; set; }
    
    [ToolField(Header = "Investor Name")]
    public string InvestorName { get; set; }
    
    [ToolField(Header = "Loan Owner")]
    public string? LoanOwner { get; set; }
    
    [ToolField(Header = "Prepay Years", IsRequired = false)]
    public int? PrepayYears { get; set; }
    
    [ToolField(Header = "Prepay Month", IsRequired = false)]
    public int? PrepayMonth { get; set; }
    
    [ToolField(Header = "Lien")]
    public int Lien { get; set; }
    
    [ToolField(Header = "STR")]
    public string? ShortTermRental { get; set; }
    
    [ToolField(Header = "SP_MSA")]
    public string? SpMsa { get; set; }
    
    [ToolField(Header = "ITIN")]
    public string Itin { get; set; }
    
    [ToolField(Header = "Prop Class")]
    public string? PropertyClass { get; set; }
    
    [ToolField(Header = "Rem Term Calc")]
    public int RemTermCalc { get; set; }
    
    [ToolField(Header = "Term")]
    public int Term { get; set; }
    
    [ToolField(Header = "Current Warehouse Bank", IsRequired = false)]
    public string? CurrentWarehouseBank { get; set; }
    
    [ToolField(Header = "Loan Profile")]
    public string? LoanProfile { get; set; }
    
    [ToolField(Header = "Originator")]
    public string? Originator { get; set; }
    
#pragma warning disable  CS8618

    #endregion
}