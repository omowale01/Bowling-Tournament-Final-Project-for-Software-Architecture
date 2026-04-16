namespace BowlingTournamentSystem.App.ViewModels;

public sealed class TournamentSummaryViewModel
{
    public int TournamentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime TournamentDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int ConfirmedRegistrations { get; set; }
    public int PendingRegistrations { get; set; }
    public int WaitlistCount { get; set; }
    public int PaidRegistrations { get; set; }
    public int UnpaidRegistrations { get; set; }
    public int AvailableSpots { get; set; }
    public string DisplayDate => TournamentDate.ToString("yyyy-MM-dd HH:mm");
    public string DisplayCapacity => $"{ConfirmedRegistrations} / {Capacity}";
    public double PercentFull => Capacity > 0 ? (double)ConfirmedRegistrations / Capacity * 100 : 0;
    public List<DivisionSummary> DivisionSummaries { get; set; } = new();
}

public sealed class DivisionSummary
{
    public string DivisionName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int CurrentCount { get; set; }
    public string Display => $"{CurrentCount} / {Capacity}";
}