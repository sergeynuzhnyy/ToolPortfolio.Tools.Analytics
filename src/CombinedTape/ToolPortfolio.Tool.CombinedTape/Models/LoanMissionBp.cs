using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanMissionBp : ToolTable
{
    public override string Name { get; init; } = "Bus Purp";
    public override string[] TitleFirstColumnMainHeader { get; init; } = [ "Loan ID" ];

    public sealed override HashSet<ToolField>? PrimaryFields { get; init; }

    public LoanMissionBp()
    {
        PrimaryFields =
        [
            new ToolField(this, "Loan ID")
        ];
    }
}