namespace BowlingTournamentSystem.App.ViewModels;

public sealed class WaitlistViewModel
{
    public int RegistrationId { get; set; }
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string DivisionName { get; set; } = string.Empty;
    public DateTime RegisteredOn { get; set; }
    public int WaitlistPosition { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTime? WaitlistAddedOn { get; set; }
}