using ToolPortfolio.Contracts.Models;
using ToolPortfolio.Tool.Models;

namespace ToolPortfolio.Tool.ScheduledBalance.Common;

public record ScheduledBalanceRequest : ToolRequest
{
    public DateTime? CutoffDate { get; init; }
    public string Username { get; init; } = null!;
    public string Password { get; init; } = null!;
    public ToolFolderInfo ResultToolFolder { get; init; } = null!;
}