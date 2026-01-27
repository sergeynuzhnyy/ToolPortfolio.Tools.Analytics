using ToolPortfolio.Shared.Extensions;

namespace ToolPortfolio.Tool.AsfToPortfolio.Models;

public class LoanPortfolio
{
    public string LoanId { get; init; }
    public decimal PrincipalBalance { get; set; }
    public string State { get; set; }
    public string PostalCode { get; set; }
    public decimal OriginalLtv { get; set; }
    public decimal OriginalCltv { get; set; }
    public int? MostRecentPrimaryBorrowerFico { get; set; }
    public decimal CurrentInterestRate { get; set; }
    public int Occupancy { get; set; }
    public int LoanPurpose { get; set; }
    public int Channel { get; set; }
    public decimal OriginatorDti { get; set; }
    public int LienPosition { get; set; }
    public string DocumentLevel { get; set; }
    public string BorrowerOriginatorCitizenshipDesignation { get; set; }
    public decimal TprDscr { get; set; }

    public string Msa { get; set; }
    public int Seasoning { get; set; }

    public decimal? ValueForLtv { get; set; }

    
    
    public LoanPortfolio(
        bool isOriginalLoanAmount, 
        LoanAsf loanAsf, 
        LoanSup loanSup, 
        HashSet<Geomap> geomaps,
        LoanValuation? loanValuation = null)
    {
        ValueForLtv = loanValuation?.ValueForLtv;

        LoanId = loanAsf.LoanId;
        PrincipalBalance = isOriginalLoanAmount ? loanAsf.OriginalLoanAmount : loanAsf.CurrentLoanAmount;
        State = loanAsf.State;
        PostalCode = loanAsf.PostalCode;
        OriginalLtv = ValueForLtv is null
            ? loanAsf.OriginalLtv
            : Math.Round(loanAsf.OriginalLoanAmount / ValueForLtv.Value, 12);
        OriginalCltv = ValueForLtv is null
            ? loanAsf.OriginalCltv
            : Math.Round(
                (loanAsf.OriginalLoanAmount + (loanAsf.SeniorLoanAmounts ?? 0) + (loanAsf.JuniorMortgageBalance ?? 0)) /
                ValueForLtv.Value, 12);
        MostRecentPrimaryBorrowerFico = loanAsf.MostRecentPrimaryBorrowerFico;
        CurrentInterestRate = loanAsf.CurrentInterestRate;
        Occupancy = loanAsf.Occupancy;
        LoanPurpose = loanAsf.LoanPurpose;
        Channel = loanAsf.Channel;
        OriginatorDti = loanAsf.OriginatorDti;
        LienPosition = loanAsf.LienPosition;

        DocumentLevel = loanSup.DocumentLevel switch
        {
            { } dl when dl.ContainsIgnoreCase("1099") => "1099",
            { } dl when dl.ContainsIgnoreCase("12M") => "12M Bank Statement",
            { } dl when dl.ContainsIgnoreCase("1Y PL")
                        || dl.ContainsIgnoreCase("1Y P&L")
                        || dl.ContainsIgnoreCase("1Y CPA") => "1Y CPA P&L",
            { } dl when dl.ContainsIgnoreCase("2Y PL")
                        || dl.ContainsIgnoreCase("2Y P&L") => "2Y CPA P&L",
            { } dl when dl.ContainsIgnoreCase("1Y Full") => "1Y Full Doc",
            { } dl when dl.ContainsIgnoreCase("24M") => "24M Bank Statement",
            { } dl when dl.ContainsIgnoreCase("2Y Full") => "2Y Full Doc",
            { } dl when dl.ContainsIgnoreCase("Asset Utilization") => "Asset Utilization",
            { } dl when dl.ContainsIgnoreCase("Conventional ") => "Conventional",
            { } dl when dl.ContainsIgnoreCase("Foreign National DSCR") => "Foreign National DSCR",
            { } dl when dl.ContainsIgnoreCase("Foreign National") => "Foreign National",
            { } dl when dl.ContainsIgnoreCase("DSCR") => "DSCR",
            { } dl when dl.ContainsIgnoreCase("FHLMC") => "FHLMC",
            { } dl when dl.ContainsIgnoreCase("Prime Jumbo") => "Prime Jumbo",
            { } dl when dl.ContainsIgnoreCase("WVOE") => "WVOE",
            { } dl => dl
        };
        BorrowerOriginatorCitizenshipDesignation = loanSup.BorrowerOriginatorCitizenshipDesignation;
        TprDscr = loanSup.TprDscr;

        Msa = Geomap.GetMsaFromZip(geomaps, PostalCode) ?? "Empty";
        Seasoning = Math.Max(0, loanAsf.InterestPaidThroughDate.DateDifferenceInMonth(loanAsf.FirstPaymentDateOfLoan) + 1);
    }
}