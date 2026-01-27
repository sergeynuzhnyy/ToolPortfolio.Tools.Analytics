using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Tool.Models;

namespace ToolPortfolio.Tool.SecondaryTrading.Common;

public record SecondaryTradingRequest : ToolRequest
{
    public ToolFolderInfo FilesToolFolder { get; init; } = null!;
    public ToolFolderInfo ResultToolFolder { get; init; } = null!;
}