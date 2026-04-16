namespace BowlingTournamentSystem.Web.Models.ViewModels;

public sealed class AddPlayerViewModel
{
    public int TeamId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string? Message { get; set; }
}