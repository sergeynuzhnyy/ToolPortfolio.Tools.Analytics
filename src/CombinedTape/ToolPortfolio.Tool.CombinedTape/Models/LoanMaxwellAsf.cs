using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanMaxwellAsf : ToolTable
{
    public override string Name { get; init; } = "ASF Report";
    public override string[] TitleFirstColumnMainHeader { get; init; } = [ "Primary Servicer" ];

    public sealed override HashSet<ToolField>? PrimaryFields { get; init; }

    public LoanMaxwellAsf()
    {
        PrimaryFields =
        [
            new ToolField(this, "Loan Number")
        ];
    }
}