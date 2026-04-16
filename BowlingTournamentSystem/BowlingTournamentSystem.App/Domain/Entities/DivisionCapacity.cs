namespace BowlingTournamentSystem.App.Domain.Entities;

public sealed class DivisionCapacity
{
    public int DivisionCapacityId { get; set; }
    public int TournamentId { get; set; }
    public string DivisionName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Tournament Tournament { get; set; } = null!;
}