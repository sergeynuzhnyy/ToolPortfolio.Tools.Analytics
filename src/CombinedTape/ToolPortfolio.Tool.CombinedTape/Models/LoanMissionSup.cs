using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanMissionSup : ToolTable
{
    public override string Name { get; init; } = "Supplement Data";
    public override string[] TitleFirstColumnMainHeader { get; init; } = [ "Loan ID" ];

    public sealed override HashSet<ToolField>? PrimaryFields { get; init; }

    public LoanMissionSup()
    {
        PrimaryFields =
        [
            new ToolField(this, "Loan ID")
        ];
    }
}