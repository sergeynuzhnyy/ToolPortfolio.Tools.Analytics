using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Tool.Models;

namespace ToolPortfolio.Tool.AsfStrats.Common;

public record AsfStratsRequest : ToolRequest
{
    public ToolFileInfo AsfToolFile { get; init; } = null!;
    public ToolFileInfo MaxwellToolFile { get; init; } = null!;
    public ToolFileInfo MissionToolFile { get; init; } = null!;
    public ToolFileInfo OpusToolFile { get; init; } = null!;
    public ToolFileInfo ClarifiiToolFile { get; init; } = null!;
    public ToolFolderInfo ResultToolFolder { get; init; } = null!;
}