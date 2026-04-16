namespace BowlingTournamentSystem.App.Domain.Entities;

public sealed class Team
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string? DivisionId { get; set; }
    public int PlayerCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Player> Players { get; set; } = new List<Player>();

    public bool HasExactlyFourPlayers()
    {
        return Players.Count == 4;
    }

    public bool CanRegisterForTournament()
    {
        return HasExactlyFourPlayers();
    }
}