using BowlingTournamentSystem.App.ViewModels;

namespace BowlingTournamentSystem.App.ViewModels;

public sealed class TournamentDetailsViewModel
{
    public int TournamentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime TournamentDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int CurrentRegistrations { get; set; }
    public int WaitlistCount { get; set; }
    public bool RegistrationOpen { get; set; }
    public string DisplayDate => TournamentDate.ToString("yyyy-MM-dd HH:mm");
    public string DisplayCapacity => $"{CurrentRegistrations} / {Capacity}";
    public List<RegisteredTeamViewModel> RegisteredTeams { get; set; } = new();
    public List<WaitlistViewModel> Waitlist { get; set; } = new();
    public List<DivisionCapacityDisplay> DivisionCapacities { get; set; } = new();
}

public sealed class DivisionCapacityDisplay
{
    public string DivisionName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int CurrentCount { get; set; }
    public string Display => $"{CurrentCount} / {Capacity}";
}