using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Tool.ExcelComparer.Models;
using ToolPortfolio.Tool.Models;

namespace ToolPortfolio.Tool.ExcelComparer.Common;

public record ExcelComparerRequest : ToolRequest
{
    public ToolFileInfo Tape1ToolFile { get; init; } = null!;
    public ToolFileInfo Tape2ToolFile { get; init; } = null!;
    public ToolFolderInfo ResultToolFolder { get; init; } = null!;
    public ExcelComparerSettings Settings { get; init; } = null!;
}