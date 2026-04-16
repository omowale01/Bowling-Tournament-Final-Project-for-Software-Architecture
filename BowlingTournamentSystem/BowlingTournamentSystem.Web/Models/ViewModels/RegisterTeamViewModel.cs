using Microsoft.AspNetCore.Mvc.Rendering;

namespace BowlingTournamentSystem.Web.Models.ViewModels;

public sealed class RegisterTeamViewModel
{
    public int? TournamentId { get; set; }
    public int? TeamId { get; set; }
    public string? SelectedDivision { get; set; }
    public List<SelectListItem> Tournaments { get; set; } = new();
    public List<SelectListItem> Teams { get; set; } = new();
    public List<SelectListItem> Divisions { get; set; } = new();
    public string? Message { get; set; }
    public bool IsSuccess { get; set; }
    public int? RegistrationId { get; set; }
}