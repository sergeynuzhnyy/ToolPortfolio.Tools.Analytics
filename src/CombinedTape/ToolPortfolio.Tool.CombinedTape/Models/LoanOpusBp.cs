using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanOpusBp : ToolTable
{
    public override string Name { get; init; } = "Business Purpose";
    public override string[] TitleFirstColumnMainHeader { get; init; } = [ "Loan ID" ];

    public sealed override HashSet<ToolField>? PrimaryFields { get; init; }

    public LoanOpusBp()
    {
        PrimaryFields =
        [
            new ToolField(this, "Loan ID")
        ];
    }
}