using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanBp : ToolTable
{
    public override string Name { get; init; } = "BP";
    public sealed override Dictionary<ToolField, ToolField>? RenameFields { get; init; }
    public sealed override HashSet<ToolField>? ExcludeFields { get; init; }
    public sealed override HashSet<ToolField>? PrimaryFields { get; init; }

    public LoanBp()
    {
        PrimaryFields =
        [
            new ToolField(this, "Loan ID")
        ];

        ExcludeFields =
        [
            new ToolField(this, "Customer Loan ID"),
            new ToolField(this, "Deed Vesting if not Borrower"),
            new ToolField(this, "Default Interest Rate"),
            new ToolField(this, "Default Interest Rate Present"),
            new ToolField(this, "Guideline Author"),
            new ToolField(this, "Guideline Name"),
            new ToolField(this, "HOA Flag"),
            new ToolField(this, "HOA Monthly Premium Amount"),
            new ToolField(this, "Investor Loan ID"),
            new ToolField(this, "Loan Program Date"),
            new ToolField(this, "Monthly Insurance Cost"),
            new ToolField(this, "Monthly Property Tax"),
            new ToolField(this, "Originator Name"),
            new ToolField(this, "Property Address"),
            new ToolField(this, "Property City"),
            new ToolField(this, "Property County"),
            new ToolField(this, "Property State"),
            new ToolField(this, "Property Zip"),
            new ToolField(this, "Qualifying Credit Score"),
            
            // OPUS
            new ToolField(this, "Primary Appraisal Occupancy"),
        ];

        RenameFields = new Dictionary<ToolField, ToolField>
        {
            {
                new ToolField(this, "Actual Short Term Rent Amount"), 
                new ToolField(this, "Short Term Rent Amount")
            },
            {
                new ToolField(this, "Actual Short Term Rent Source"), 
                new ToolField(this, "Short Term Rent Source")
            },
            {
                new ToolField(this, "Blanket Mortgage/ Cross Collateral Flag"), 
                new ToolField(this, "Blanket Mortgage/Cross Collateral Flag")
            },
            {
                new ToolField(this, "Utilites"), 
                new ToolField(this, "Utilities")
            },
        };
    }
}