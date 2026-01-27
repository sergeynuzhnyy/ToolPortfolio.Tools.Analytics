using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Tool.Models;

namespace ToolPortfolio.Tool.TapeComparer.Common;

public record TapeComparerRequest : ToolRequest
{
    public ToolFileInfo Tape1ToolFile { get; init; } = null!;
    public ToolFileInfo Tape2ToolFile { get; init; } = null!;
    public ToolFolderInfo ResultToolFolder { get; init; } = null!;
}