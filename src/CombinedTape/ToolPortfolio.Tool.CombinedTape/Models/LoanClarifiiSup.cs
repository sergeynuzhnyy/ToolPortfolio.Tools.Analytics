using ToolPortfolio.Contracts.Models.ToolObject;

namespace ToolPortfolio.Tool.CombinedTape.Models;

public class LoanClarifiiSup : ToolTable
{
    public override string Name { get; init; } = "Supplemental Data";
    public override string[] TitleFirstColumnMainHeader { get; init; } = [ "Loan ID" ];

    public sealed override HashSet<ToolField>? PrimaryFields { get; init; }

    public LoanClarifiiSup()
    {
        PrimaryFields =
        [
            new ToolField(this, "Loan ID")
        ];
    }
}