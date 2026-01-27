using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanAsf : ToolTable
{
    public override string Name { get; init; } = "ASF";
    public sealed override Dictionary<ToolField, ToolField>? RenameFields { get; init; }
    public sealed override HashSet<ToolField>? PrimaryFields { get; init; }

    public LoanAsf()
    {
        PrimaryFields =
        [
            new ToolField(this, "Loan Number")
        ];

        RenameFields = new Dictionary<ToolField, ToolField>
        {
            {
                new ToolField(this, "All Borrowers Self Employment Flag"), 
                new ToolField(this, "Self Employment Flag")
            },
            {
                new ToolField(this, "Borrower Asset Verification"),
                new ToolField(this, "Borrower Asset Verification Level")
            },
            {
                new ToolField(this, "Borrower Employment Verification"),
                new ToolField(this, "Borrower Employment Verification Level")
            },
            {
                new ToolField(this, "Borrower Income Verification"),
                new ToolField(this, "Borrower Income Verification Level")
            },
            {
                new ToolField(this, "Co Borrower Asset Verification"),
                new ToolField(this, "Co Borrower Asset Verification Level")
            },
            {
                new ToolField(this, "Co Borrower Employment Verification"),
                new ToolField(this, "Co Borrower Employment Verification Level")
            },
            {
                new ToolField(this, "Co Borrower Income Verification"),
                new ToolField(this, "Co Borrower Income Verification Level")
            },
            {
                new ToolField(this, "TPR Verified DTI"), 
                new ToolField(this, "Originator DTI")
            }
        };
    }
}