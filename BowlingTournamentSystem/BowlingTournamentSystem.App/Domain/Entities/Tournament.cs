namespace BowlingTournamentSystem.App.Domain.Entities;

public sealed class Tournament
{
    public int TournamentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime TournamentDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public bool RegistrationOpen { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<DivisionCapacity> DivisionCapacities { get; set; } = new List<DivisionCapacity>();

    public bool IsFull(int currentRegistrationCount)
    {
        return currentRegistrationCount >= Capacity;
    }

    public bool CanAcceptRegistration()
    {
        return RegistrationOpen && TournamentDate > DateTime.UtcNow;
    }

    public bool IsDivisionFull(string divisionName, int currentDivisionCount)
    {
        var divisionCapacity = DivisionCapacities.FirstOrDefault(d => d.DivisionName == divisionName);
        if (divisionCapacity == null) return false;
        return currentDivisionCount >= divisionCapacity.Capacity;
    }

    public int? GetDivisionCapacity(string divisionName)
    {
        return DivisionCapacities.FirstOrDefault(d => d.DivisionName == divisionName)?.Capacity;
    }
}