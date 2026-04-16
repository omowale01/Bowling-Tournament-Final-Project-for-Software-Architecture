namespace BowlingTournamentSystem.App.ViewModels;

public sealed class TournamentListViewModel
{
    public int TournamentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime TournamentDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int CurrentRegistrations { get; set; }
    public bool RegistrationOpen { get; set; }
    public string DisplayDate => TournamentDate.ToString("yyyy-MM-dd HH:mm");
    public string DisplayCapacity => $"{CurrentRegistrations} / {Capacity}";
}