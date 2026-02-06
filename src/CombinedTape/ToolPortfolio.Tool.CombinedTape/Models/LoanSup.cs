using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanSup : ToolTable
{
    public override string Name { get; init; } = "SUP";
    public sealed override Dictionary<ToolField, ToolField>? RenameFields { get; init; }
    public sealed override HashSet<ToolField>? ExcludeFields { get; init; }
    public sealed override HashSet<ToolField>? PrimaryFields { get; init; }

    public LoanSup()
    {
        PrimaryFields =
        [
            new ToolField(this, "Loan ID")
        ];

        ExcludeFields =
        [
            new ToolField(this, "Annual HOA Costs"),
            new ToolField(this, "Borrower 1 Credit Report Date"),
            new ToolField(this, "Borrower 2 Credit Report Date"),
            new ToolField(this, "Borrower 3 Credit Report Date"),
            new ToolField(this, "Borrower 4 Credit Report Date"),
            new ToolField(this, "Borrower Date of Resident Since/Valid Date"),
            new ToolField(this, "Co Borrower 2 Date of Resident Since/Valid Date"),
            new ToolField(this, "Co Borrower 3 Date of Resident Since/Valid Date"),
            new ToolField(this, "Co Borrower Date of Resident Since/Valid Date"),
            new ToolField(this, "Condo Warrantability Flag"),
            new ToolField(this, "Guideline Product Name"),
            new ToolField(this, "Other Lien Type"),
            new ToolField(this, "Qualified Total Primary Housing DTI (Front)"),
            new ToolField(this, "Qualifying HCLTV"),
            new ToolField(this, "HOA Questionnaire Flag"),
            new ToolField(this, "Most Recent Co Borrower 2 FICO"),
            new ToolField(this, "Most Recent Co Borrower 3 FICO"),
            new ToolField(this, "Updated Credit Report Flag"),
            new ToolField(this, "Updated Credit Report Date"),
            new ToolField(this, "Updated FICO Method"),
            new ToolField(this, "Primary Wage Earner Updated FICO Equifax"),
            new ToolField(this, "Primary Wage Earner Updated FICO Experian"),
            new ToolField(this, "Primary Wage Earner Updated FICO Transunion"),
            new ToolField(this, "Secondary Wage Earner Updated FICO Equifax"),
            new ToolField(this, "Secondary Wage Earner Updated FICO Experian"),
            new ToolField(this, "Secondary Wage Earner Updated FICO Transunion"),
            new ToolField(this, "Updated Primary Borrower FICO"),
            new ToolField(this, "Updated Co Borrower FICO"),
            new ToolField(this, "Updated Co Borrower 2 FICO"),
            new ToolField(this, "Updated Co Borrower 3 FICO"),
            new ToolField(this, "Updated Qualifying FICO"),
            new ToolField(this, "Prior Mortgage/Rent Lates 30d in 0-12m"),
            new ToolField(this, "Prior Mortgage/Rent Lates 60d in 0-12m"),
            new ToolField(this, "Prior Mortgage/Rent Lates 90d in 0-12m"),
            new ToolField(this, "Prior Mortgage/Rent Lates 120d+ in 0-12m"),
            new ToolField(this, "Prior Mortgage/Rent Lates 30d in 13-24m"),
            new ToolField(this, "Prior Mortgage/Rent Lates 60d in 13-24m"),
            new ToolField(this, "Prior Mortgage/Rent Lates 90d in 13-24m"),
            new ToolField(this, "Prior Mortgage/Rent Lates 120d+ in 13-24m"),
            new ToolField(this, "Subordinate Lien Max Draw Amount (HELOC)"),
            new ToolField(this, "Leasehold Lease Expiration Date"),
            new ToolField(this, "Liquid / Cash Reserves (ASF)"),
            new ToolField(this, "E-Note Flag"),
            new ToolField(this, "O&E in lieu of Title Insurance"),
            new ToolField(this, "Business Purpose Flag"),
            new ToolField(this, "Borrower Note Executed As"),
            new ToolField(this, "Co Borrower Note Executed As"),
            new ToolField(this, "Co Borrower 2 Note Executed As"),
            new ToolField(this, "Co Borrower 3 Note Executed As"),
            new ToolField(this, "Most Recent Updated Credit Report Date"),
            new ToolField(this, "Most Recent Updated Co Borrower 2 FICO"),
            new ToolField(this, "Most Recent Updated Co Borrower 3 FICO"),
            new ToolField(this, "Liquid / Cash Reserves"),
            new ToolField(this, "Prior Mortgage/Rent Late 30d in 24m "),
            new ToolField(this, "Prior Mortgage/Rent Late 60d in 24m "),
            new ToolField(this, "Prior Mortgage/Rent Late 90d in 24m "),
            new ToolField(this, " Co Borrower Verified Citizenship Designation"),
            new ToolField(this, " Co Borrower Photo ID State of Issuance"),
            new ToolField(this, " Co Borrower 2 Verified Citizenship Designation"),
            new ToolField(this, " Co Borrower 2 Photo ID State of Issuance"),
            new ToolField(this, " Co Borrower 3 Verified Citizenship Designation"),
            new ToolField(this, " Co Borrower 3 Photo ID State of Issuance"),
            
            // OPUS and Clarifii
            new ToolField(this, "Subordinate Lien 2 Type"),
            new ToolField(this, "Subordinate Lien 2 Max Draw Amount (HELOC)"),
            new ToolField(this, "Subordinate Lien 3 Type"),
            new ToolField(this, "Subordinate Lien 3 Max Draw Amount (HELOC)"),
            new ToolField(this, "Maturity Date"),
            new ToolField(this, "Borrower 1 Trust Name"),
            new ToolField(this, "Borrower 2 Trust Name"),
            new ToolField(this, "Borrower 3 Trust Name"),
            new ToolField(this, "Borrower 4 Trust Name"),
        ];

        RenameFields = new Dictionary<ToolField, ToolField>
        {
            {
                new ToolField(this, "Borrower Photo Identification Other Type"), 
                new ToolField(this, "Borrower Photo Identification \"Other\" Type")
            },
            {
                new ToolField(this, "Investor Loan ID"), 
                new ToolField(this, "Customer Loan ID")
            },
            {
                new ToolField(this, "SellerLoan ID"), 
                new ToolField(this, "Seller Loan ID")
            },
        };
    }
}