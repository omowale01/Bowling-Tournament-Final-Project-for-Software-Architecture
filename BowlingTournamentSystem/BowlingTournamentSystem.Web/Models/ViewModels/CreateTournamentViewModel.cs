namespace BowlingTournamentSystem.Web.Models.ViewModels;

public sealed class CreateTournamentViewModel
{
    public int TournamentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime TournamentDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public bool RegistrationOpen { get; set; }
    public List<DivisionCapacityInput> DivisionCapacities { get; set; } = new();
}

public sealed class DivisionCapacityInput
{
    public string DivisionName { get; set; } = string.Empty;
    public int Capacity { get; set; }
}