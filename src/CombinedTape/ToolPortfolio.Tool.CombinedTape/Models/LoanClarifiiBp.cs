using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanClarifiiBp : ToolTable
{
    public override string Name { get; init; } = "Business Purpose";//Rating Agency Grades Summary
    public override string[] TitleFirstColumnMainHeader { get; init; } = [ "Loan ID" ];

    public sealed override HashSet<ToolField>? PrimaryFields { get; init; }

    public LoanClarifiiBp()
    {
        PrimaryFields =
        [
            new ToolField(this, "Loan ID")
        ];
    }
}