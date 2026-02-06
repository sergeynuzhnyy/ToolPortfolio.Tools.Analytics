using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Tool.Models;

namespace ToolPortfolio.Tool.AsfToPortfolio.Common;

public record AsfToPortfolioRequest : ToolRequest
{
    public ToolFileInfo AsfToolFile { get; init; } = null!;
    public bool IsOriginalLoanAmount { get; init; }
    public DateTime? DateReport { get; init; }
    public ToolFileInfo GeomapToolFile { get; init; } = null!;
    public ToolFileInfo MaxwellToolFile { get; init; } = null!;
    public ToolFileInfo MissionToolFile { get; init; } = null!;
    public ToolFileInfo OpusToolFile { get; init; } = null!;
    public ToolFileInfo ClarifiiToolFile { get; init; } = null!;
    public ToolFolderInfo ResultToolFolder { get; init; } = null!;
}