namespace BowlingTournamentSystem.App.ViewModels;

public sealed class RegisteredTeamViewModel
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string DivisionName { get; set; } = string.Empty;
    public DateTime RegisteredOn { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public bool IsConfirmed { get; set; }
}