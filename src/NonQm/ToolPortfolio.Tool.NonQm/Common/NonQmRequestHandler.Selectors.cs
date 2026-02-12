using ToolPortfolio.Shared.Extensions;
using ToolPortfolio.Tool.NonQm.Models;

namespace ToolPortfolio.Tool.NonQm.Common;

public partial class NonQmRequestHandler
{
    private Selector[] GetSelectors() =>
    [
        new("Geo Breakdown (top 10)", true, AggregationType.Top10WithIncludeOther,
            _states
                .Select(state => new KeyValuePair<string, Func<LoanNonQm, bool>>
                (
                    state,
                    loan => loan.State.EqualsIgnoreCase(state)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),

        
        new("MSA Breakdown (top 10)", true, AggregationType.Top10WithIncludeOther,
            _msa
                .Select(msa => new KeyValuePair<string, Func<LoanNonQm, bool>>
                (
                    msa,
                    loan => loan.Msa.EqualsIgnoreCase(msa)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),

        
        new("S&P MSA Breakdown (top 10)", true, AggregationType.Top10WithIncludeOther,
            _spMsa
                .Select(msa => new KeyValuePair<string, Func<LoanNonQm, bool>>
                (
                    msa,
                    loan => loan.SpMsa.EqualsIgnoreCase(msa)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("DD Breakdown", 
            _ddStatuses
                .Select(ddStatus => new KeyValuePair<string, Func<LoanNonQm, bool>>
                (
                    ddStatus,
                    loan => loan.DdConditionsStatus.EqualsIgnoreCase(ddStatus)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("DQ Breakdown", false, new Dictionary<string, Func<LoanNonQm, bool>>
        {
            { "Not Available", loan => loan.DqStatus is -1 },
            { "Current", loan => loan.DqStatus is 0 },
            { "30 days DQ", loan => loan.DqStatus is 1 },
            { "60 days DQ", loan => loan.DqStatus is 2 },
            { "90+ days DQ", loan => loan.DqStatus is 3 },
        }),

        
        new("Originator (top 10)", true, AggregationType.Top10WithIncludeOther,
            _originators
                .Select(originator => new KeyValuePair<string, Func<LoanNonQm, bool>>
                (
                    originator[
                        ..(originator.IndexOfAny('[', '(') == -1
                            ? originator.Length
                            : originator.IndexOfAny('[', '('))].Trim(),
                    loan => loan.Originator.EqualsIgnoreCase(originator)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Loan Product",new Dictionary<string, Func<LoanNonQm, bool>>
        {
            { "Non-QM First Lien", loan => (loan.LoanProfile.ContainsIgnoreCase("Non-QM") || loan.LoanProfile.ContainsIgnoreCase("NonQM")) && loan.LienPosition == 1  },
            { "Non-QM Second Lien", loan => (loan.LoanProfile.ContainsIgnoreCase("Non-QM") || loan.LoanProfile.ContainsIgnoreCase("NonQM")) && loan.LienPosition == 2 },
            { "Prime Jumbo", loan => loan.LoanProfile.ContainsIgnoreCase("CONV") || loan.LoanProfile.ContainsIgnoreCase("Jumbo") },
            { "Lite Doc", loan => loan.LoanProfile.ContainsIgnoreCase("LiteDoc") },
            { "Not Available", loan => loan.LoanProfile.ContainsIgnoreCase("Not Applicable") },
        }),
        

        new("Program Breakdown", 
            _documentationTypes
                .Select(dt => new KeyValuePair<string, Func<LoanNonQm, bool>>
                (
                    dt,
                    loan => loan.DocumentationType.EqualsIgnoreCase(dt)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("LTV Breakdown", false, Extensions.Range(0, 95, 5)
            .Select(range => new KeyValuePair<string, Func<LoanNonQm, bool>>(
                range switch
                {
                    { IsFirst: true } => $"<= {range.End:#,0.00}",
                    { IsLast: true } => $"> {range.Start + 0.01m:#,0.00}",
                    _ => $"{range.Start + 0.01m:#,0.00} - {range.End:#,0.00}"
                },

                loan => range switch
                {
                    { IsFirst: true } => loan.Ltv * 100 <= range.End,
                    { IsLast: true } => loan.Ltv * 100 > range.Start,
                    _ => loan.Ltv * 100 > range.Start && loan.Ltv * 100 <= range.End
                }
            )).ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("CLTV Breakdown", false, Extensions.Range(0, 95, 5)
            .Select(range => new KeyValuePair<string, Func<LoanNonQm, bool>>(
                range switch
                {
                    { IsFirst: true } => $"<= {range.End:#,0.00}",
                    { IsLast: true } => $"> {range.Start + 0.01m:#,0.00}",
                    _ => $"{range.Start + 0.01m:#,0.00} - {range.End:#,0.00}"
                },

                loan => range switch
                {
                    { IsFirst: true } => loan.Cltv * 100 <= range.End,
                    { IsLast: true } => loan.Cltv * 100 > range.Start,
                    _ => loan.Cltv * 100 > range.Start && loan.Cltv * 100 <= range.End
                }
            )).ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("FICO Breakdown", false, Extensions.Range(0 - 25, 1000 - 25, 25)
            .Select(range => new KeyValuePair<string, Func<LoanNonQm, bool>>(
                range switch
                {
                    { IsFirst: true } => "Not Available",
                    _ => $"{range.Start + 1} - {range.End}"
                },

                loan => range switch
                {
                    { IsFirst: true } => loan.BorrowerCreditScore is null or 0,
                    _ => loan.BorrowerCreditScore > range.Start && loan.BorrowerCreditScore <= range.End
                }
            )).ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("GWAC Breakdown", false, Extensions.Range(0 - 0.5m, 15, 0.5m)
            .Select(range => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                range switch
                {
                    { IsFirst: true } => "0",
                    { IsLast: true } => $"> {range.Start}",
                    _ => $"{range.Start + 0.001m:#,0.000} - {range.End:#,0.000}"
                },

                loan => range switch
                {
                    { IsFirst: true } => loan.InterestRate == 0,
                    { IsLast: true } => loan.InterestRate > range.Start / 100m,
                    _ => loan.InterestRate > range.Start / 100m && loan.InterestRate <= range.End / 100m
                }
            )).ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Occupancy Breakdown",
            _occupancies
                .Select(occupancy => new KeyValuePair<string, Func<LoanNonQm, bool>>
                (
                    occupancy,
                    loan => loan.OccupancyType.EqualsIgnoreCase(occupancy)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Lien", new Dictionary<string, Func<LoanNonQm, bool>>
        {
            { "First", loan => loan.LienPosition == 1 },
            { "Second", loan => loan.LienPosition == 2 },
        }),
        

        new("Purpose Breakdown", _purposes
            .Select(purpose => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                purpose,
                loan => loan.LoanPurpose.EqualsIgnoreCase(purpose)
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Channel Breakdown", _channels
            .Select(channel => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                channel,
                loan => loan.Channel.EqualsIgnoreCase(channel)
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Residence Breakdown", _residences
            .Select(residence => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                residence,
                loan => loan.Residence.EqualsIgnoreCase(residence)
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),

        
        new("DSCR Breakdown", false, Extensions.Range(0 - 0.25m, 5, 0.25m)
            .Select(range => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                range switch
                {
                    { IsFirst: true } => "Not Applicable",
                    { IsLast: true } => $">= {range.Start:#,0.00}",
                    _ => $"{range.Start:#,0.00} - {range.End - 0.01m:#,0.00}"
                },
                
                loan => range switch
                {
                    { IsFirst: true } => loan.Dscr is null or 0,
                    { IsLast: true } => loan.Dscr >= 5,
                    { Start: 0 } => loan.Dscr > range.Start && loan.Dscr < range.End,
                    _ => loan.Dscr >= range.Start && loan.Dscr < range.End
                }

            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("DTI Breakdown", false, Extensions.Range(0 - 5, 55, 5)
            .Select(range => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                range switch
                {
                    { IsFirst: true } => "Not Applicable",
                    { IsLast: true } => $"> {range.Start:#,0.00}",
                    _ => $"{range.Start + 0.01m:#,0.00} - {range.End:#,0.00}"
                },
                
                loan => range switch
                {
                    { IsFirst: true } => loan.Dti is 0,
                    { IsLast: true } => loan.Dti > 55,
                    _ => loan.Dti > range.Start && loan.Dti <= range.End
                }
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Investor Name", _investors
            .Select(investor => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                investor,
                loan => loan.InvestorName.EqualsIgnoreCase(investor)
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Current Warehouse Bank", _currentWarehouseBanks
            .Select(warehouseBank => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                warehouseBank,
                loan => loan.CurrentWarehouseBank.EqualsIgnoreCase(warehouseBank)
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Loan Owner", _loanOwners
            .Select(owner => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                owner,
                loan => loan.LoanOwner.EqualsIgnoreCase(owner)
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Principal Balance Breakdown", false, Extensions.Range(0 - 50_000, 5_000_000, 
                i => i >= 2_000_000 ? 1_000_000 : i >= 1_000_000 ? 250_000 : 50_000)
            .Select(range => new KeyValuePair<string, Func<LoanNonQm, bool>>(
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
        

        new("Prepayment Penalty Breakdown", false, new Dictionary<string, Func<LoanNonQm, bool>>
        {
            { "Not Applicable", loan => loan.PrepayMonth is null or 0 },
            { "6 Months", loan => loan.PrepayMonth == 6 },
            { "1 Year", loan => loan.PrepayMonth is 12 },
            { "2 Year", loan => loan.PrepayMonth is 24 },
            { "3 Year", loan => loan.PrepayMonth is 36 or 37 },
            { "4 Year", loan => loan.PrepayMonth is 48 },
            { "5 Year", loan => loan.PrepayMonth is 60 or 61 or 62 }
        }),
        

        new("Short Term Rental Breakdown", new Dictionary<string, Func<LoanNonQm, bool>>
        {
            { "Yes", loan => loan.ShortTermRental.EqualsIgnoreCase("Yes") },
            { "No", loan => loan.ShortTermRental.EqualsIgnoreCase("No") },
            { "Not Applicable", loan => !loan.ShortTermRental.EqualsIgnoreCase("Yes") 
                                        && !loan.ShortTermRental.EqualsIgnoreCase("No") },
        }),
        

        new("ITIN", new Dictionary<string, Func<LoanNonQm, bool>>
        {
            { "Yes", loan => loan.Itin.EqualsIgnoreCase("Yes") || loan.Itin.EqualsIgnoreCase("Y") },
            { "No", loan => loan.Itin.EqualsIgnoreCase("No") || loan.Itin.EqualsIgnoreCase("N") },
            { "Not Applicable", loan => !loan.Itin.EqualsIgnoreCase("Yes") 
                                        && !loan.Itin.EqualsIgnoreCase("No") 
                                        && !loan.Itin.EqualsIgnoreCase("N") 
                                        && !loan.Itin.EqualsIgnoreCase("Y") },
        }),

        
        new("DSCR Non-Zero Breakdown", false, Extensions.Range(0, 5, 0.25m)
            .Select(range => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                range switch
                {
                    { IsFirst: true } => $"{range.Start + 0.01m:#,0.00} - {range.End - 0.01m:#,0.00}",
                    { IsLast: true } => $">= {range.Start:#,0.00}",
                    _ => $"{range.Start:#,0.00} - {range.End - 0.01m:#,0.00}"
                },
                
                loan => range switch
                {
                    { IsFirst: true } => loan.Dscr > range.Start && loan.Dscr < range.End,
                    { IsLast: true } => loan.Dscr >= 5,
                    _ => loan.Dscr >= range.Start && loan.Dscr < range.End,
                }
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("DTI Non-Zero Breakdown", false, Extensions.Range(0, 55, 5)
            .Select(range => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                range switch
                {
                    { IsLast: true } => $"> {range.Start}",
                    _ => $"{range.Start + 0.01m:#,0.00} - {range.End:#,0.00}"
                },
                
                loan => range switch
                {
                    { IsLast: true } => loan.Dti > range.Start,
                    _ => loan.Dti > range.Start && loan.Dti <= range.End
                }
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Seasoning Breakdown", false, Extensions.Range(0, 24, i => i >= 6 ? 6 : 1)
            .Select(range => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                range switch
                {
                    { IsLast: true } => $"> {range.Start}",
                    _ => $"{range.Start} - {range.End}"
                },
                
                loan => range switch
                {
                    { IsLast: true } => loan.Seasoning > range.Start,
                    _ => loan.Seasoning >= range.Start && loan.Seasoning < range.End
                }
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        

        new("Property Type Breakdown", _propertyClasses
            .Select(pClass => new KeyValuePair<string, Func<LoanNonQm, bool>>
            (
                pClass,
                loan => loan.PropertyClass.EqualsIgnoreCase(pClass)
            ))
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
        
        
        new("Geo Breakdown",
            _states
                .Select(state => new KeyValuePair<string, Func<LoanNonQm, bool>>
                (
                    state,
                    loan => loan.State.EqualsIgnoreCase(state)
                ))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)),
    ];
}