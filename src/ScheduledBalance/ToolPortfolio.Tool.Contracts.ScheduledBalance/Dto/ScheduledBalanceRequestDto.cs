namespace ToolPortfolio.Tool.Contracts.ScheduledBalance.Dto;

public class ScheduledBalanceRequestDto
{
    public DateTime? CutoffDate { get; init; }
    public string Username { get; init; } = null!;
    public string Password { get; init; } = null!;
}