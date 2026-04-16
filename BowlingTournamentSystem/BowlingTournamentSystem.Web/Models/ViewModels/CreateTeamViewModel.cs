namespace BowlingTournamentSystem.Web.Models.ViewModels;

public sealed class CreateTeamViewModel
{
    public string TeamName { get; set; } = string.Empty;
    public string? DivisionId { get; set; }
    public string? Message { get; set; }
}