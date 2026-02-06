using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Tool.Models;

namespace ToolPortfolio.Tool.NonQm.Common;

public record NonQmRequest : ToolRequest
{
    public ToolFileInfo LoanStatusToolFile { get; init; } = null!;
    public DateTime? DateReport { get; init; }
    public ToolFileInfo GeomapToolFile { get; init; } = null!;
    public ToolFileInfo MaxwellToolFile { get; init; } = null!;
    public ToolFileInfo MissionToolFile { get; init; } = null!;
    public ToolFileInfo OpusToolFile { get; init; } = null!;
    public ToolFileInfo ClarifiiToolFile { get; init; } = null!;
    public ToolFolderInfo ResultToolFolder { get; init; } = null!;
}