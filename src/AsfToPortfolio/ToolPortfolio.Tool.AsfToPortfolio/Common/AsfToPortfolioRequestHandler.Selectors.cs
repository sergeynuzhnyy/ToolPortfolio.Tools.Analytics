using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.AsfToPortfolio.Models;

namespace ToolPortfolio.Tool.AsfToPortfolio.Common;

public partial class AsfToPortfolioRequestHandler
{
    private Selector[] GetSelectors() =>
    [
        new("Geo Breakdown", true, AggregationType.Top10WithIncludeOther,
            _states
                .Select(state => new KeyValuePair<string, Func<LoanPortfolio, bool>>
                (
                    state,
                    loan => loan.State.EqualsIgnoreCase(state)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),

        
        new("MSA Breakdown (top 10)", true, AggregationType.Top10WithIncludeOther,
            _msa
                .Select(msa => new KeyValuePair<string, Func<LoanPortfolio, bool>>
                (
                    msa,
                    loan => loan.Msa.EqualsIgnoreCase(msa)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Program Breakdown", true,
            _documentLevels
                .Select(dl => new KeyValuePair<string, Func<LoanPortfolio, bool>>
                (
                    dl,
                    loan => loan.DocumentLevel.EqualsIgnoreCase(dl)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("LTV Breakdown", false, Extensions.Range(0, 95, 5)
            .Select(range => new KeyValuePair<string, Func<LoanPortfolio, bool>>(
                range switch
                {
                    { IsFirst: true } => $"<= {range.End:#,0.00}",
                    { IsLast: true } => $"> {range.Start + 0.01m:#,0.00}",
                    _ => $"{range.Start + 0.01m:#,0.00} - {range.End:#,0.00}"
                },

                loan => range switch
                {
                    { IsFirst: true } => loan.OriginalLtv * 100 <= range.End,
                    { IsLast: true } => loan.OriginalLtv * 100 > range.Start,
                    _ => loan.OriginalLtv * 100 > range.Start && loan.OriginalLtv * 100 <= range.End
                }
            )).ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("FICO Breakdown", false, Extensions.Range(0 - 25, 1000 - 25, 25)
            .Select(range => new KeyValuePair<string, Func<LoanPortfolio, bool>>(
                range switch
                {
                    { IsFirst: true } => "Not Available",
                    _ => $"{range.Start + 1} - {range.End}"
                },

                loan => range switch
                {
                    { IsFirst: true } => loan.MostRecentPrimaryBorrowerFico is null or 0,
                    _ => loan.MostRecentPrimaryBorrowerFico > range.Start && loan.MostRecentPrimaryBorrowerFico <= range.End
                }
            )).ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("GWAC Breakdown", false, Extensions.Range(0 - 0.5m, 15, 0.5m)
            .Select(range => new KeyValuePair<string, Func<LoanPortfolio, bool>>
            (
                range switch
                {
                    { IsFirst: true } => "0",
                    { IsLast: true } => $"> {range.Start}",
                    _ => $"{range.Start + 0.001m:#,0.000} - {range.End:#,0.000}"
                },

                loan => range switch
                {
                    { IsFirst: true } => loan.CurrentInterestRate == 0,
                    { IsLast: true } => loan.CurrentInterestRate > range.Start / 100m,
                    _ => loan.CurrentInterestRate > range.Start / 100m && loan.CurrentInterestRate <= range.End / 100m
                }
            )).ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Occupancy Breakdown", new Dictionary<string, Func<LoanPortfolio, bool>>
        {
            { "Primary Residence", loan => loan.Occupancy == 1 },
            { "Investment", loan => loan.Occupancy == 3 },
            { "Secondary Residence", loan => loan.Occupancy == 2 },
        }),
        

        new("Lien", new Dictionary<string, Func<LoanPortfolio, bool>>
        {
            { "First", loan => loan.LienPosition == 1 },
            { "Second", loan => loan.LienPosition == 2 },
        }),
        

        new("Purpose Breakdown", new Dictionary<string, Func<LoanPortfolio, bool>>
        {
            { "Purchase", loan => loan.LoanPurpose is 6 or 7},
            { "Cash-Out Refinance", loan => loan.LoanPurpose < 5 },
            { "Rate/Term Refinance", loan => loan.LoanPurpose > 7 },
        }),
        

        new("Channel Breakdown", new Dictionary<string, Func<LoanPortfolio, bool>>
        {
            { "Wholesale", loan => loan.Channel == 2 },
            { "Correspondent", loan => loan.Channel > 2 },
            { "Retail", loan => loan.Channel == 1 },
        }),
        

        new("Residence Breakdown", new Dictionary<string, Func<LoanPortfolio, bool>>
        {
            { "US Citizen", loan => loan.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("US Citizen") },
            { "Non Permanent Resident Alien", loan => loan.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Non Permanent Resident Alien") },
            { "Permanent Resident Alien", loan => loan.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Permanent Resident Alien") },
            { "Foreign National", loan => loan.BorrowerOriginatorCitizenshipDesignation.EqualsIgnoreCase("Foreign National") },
        }),

        
        new("DSCR Breakdown", false, Extensions.Range(0 - 0.25m, 5, 0.25m)
            .Select(range => new KeyValuePair<string, Func<LoanPortfolio, bool>>
            (
                range switch
                {
                    { IsFirst: true } => "Not Applicable",
                    { IsLast: true } => $">= {range.Start:#,0.00}",
                    _ => $"{range.Start:#,0.00} - {range.End - 0.01m:#,0.00}"
                },
                
                loan => range switch
                {
                    { IsFirst: true } => loan.TprDscr is 0,
                    { IsLast: true } => loan.TprDscr >= 5,
                    { Start: 0 } => loan.TprDscr > range.Start && loan.TprDscr < range.End,
                    _ => loan.TprDscr >= range.Start && loan.TprDscr < range.End
                }

            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("DTI Breakdown", false, Extensions.Range(0 - 0.05m, 0.55m, 0.05m)
            .Select(range => new KeyValuePair<string, Func<LoanPortfolio, bool>>
            (
                range switch
                {
                    { IsFirst: true } => "Not Applicable",
                    { IsLast: true } => $"> {range.Start:#,0.00}",
                    _ => $"{range.Start + 0.01m:#,0.00} - {range.End:#,0.00}"
                },
                
                loan => range switch
                {
                    { IsFirst: true } => loan.OriginatorDti is 0,
                    { IsLast: true } => loan.OriginatorDti > range.Start,
                    _ => loan.OriginatorDti > range.Start && loan.OriginatorDti <= range.End
                }
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Principal Balance Breakdown", false, Extensions.Range(0 - 50_000, 5_000_000, 
                i => i >= 2_000_000 ? 1_000_000 : i >= 1_000_000 ? 250_000 : 50_000)
            .Select(range => new KeyValuePair<string, Func<LoanPortfolio, bool>>(
                range switch
                {
                    { IsFirst: true } => "Not Applicable",
                    { IsLast: true } => $"> {range.Start:#,0.00}",
                    _ => $"{range.Start + 0.01m:#,0.00} - {range.End:#,0.00}"
                },

                loan => range switch
                {
                    { IsFirst: true } => loan.PrincipalBalance == 0,
                    { IsLast: true } => loan.PrincipalBalance > range.Start,
                    _ => loan.PrincipalBalance > range.Start && loan.PrincipalBalance <= range.End
                } 
            )).ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),

        
        new("DSCR Breakdown Not-Null", false, Extensions.Range(0, 5, 0.25m)
            .Select(range => new KeyValuePair<string, Func<LoanPortfolio, bool>>
            (
                range switch
                {
                    { IsFirst: true } => $"{range.Start + 0.01m:#,0.00} - {range.End - 0.01m:#,0.00}",
                    { IsLast: true } => $">= {range.Start:#,0.00}",
                    _ => $"{range.Start:#,0.00} - {range.End - 0.01m:#,0.00}"
                },
                
                loan => range switch
                {
                    { IsFirst: true } => loan.TprDscr > range.Start && loan.TprDscr < range.End,
                    { IsLast: true } => loan.TprDscr >= 5,
                    _ => loan.TprDscr >= range.Start && loan.TprDscr < range.End,
                }

            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("DTI Breakdown Not-Null", false, Extensions.Range(0, 0.55m, 0.05m)
            .Select(range => new KeyValuePair<string, Func<LoanPortfolio, bool>>
            (
                range switch
                {
                    { IsLast: true } => $"> {range.Start}",
                    _ => $"{range.Start + 0.01m:#,0.00} - {range.End:#,0.00}"
                },
                
                loan => range switch
                {
                    { IsLast: true } => loan.OriginatorDti > range.Start,
                    _ => loan.OriginatorDti > range.Start && loan.OriginatorDti <= range.End
                }
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
    ];
}