using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Tool.Models;

namespace ToolPortfolio.Tool.CombinedTape.Common;

public record CombinedTapeRequest : ToolRequest
{
    public ToolFileInfo MaxwellToolFile { get; init; } = null!;
    public ToolFileInfo MissionToolFile { get; init; } = null!;
    public ToolFileInfo OpusToolFile { get; init; } = null!;
    public ToolFileInfo ClarifiiToolFile { get; init; } = null!;
    public ToolFolderInfo ResultToolFolder { get; init; } = null!;
    public ToolFileInfo SecuritizationToolFile { get; init; } = null!;
    public ToolFileInfo ServicingToolFile { get; init; } = null!;
    public ToolFileInfo FicoToolFile { get; init; } = null!;
}