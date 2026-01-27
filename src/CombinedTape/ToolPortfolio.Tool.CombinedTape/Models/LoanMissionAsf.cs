using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanMissionAsf : ToolTable
{
    public override string Name { get; init; } = "ASF Report";
    public override string[] TitleFirstColumnMainHeader { get; init; } = [ "Primary Servicer" ];

    public sealed override HashSet<ToolField>? PrimaryFields { get; init; }

    public LoanMissionAsf()
    {
        PrimaryFields =
        [
            new ToolField(this, "Loan Number")
        ];
    }
}