namespace BowlingTournamentSystem.App.Domain.Entities;

public sealed class Player
{
    public int PlayerId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public int TeamId { get; set; }

    public Team Team { get; set; } = null!;
}