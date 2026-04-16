namespace BowlingTournamentSystem.Web.Models.ViewModels;

public sealed class EditTeamViewModel
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string? DivisionId { get; set; }
}