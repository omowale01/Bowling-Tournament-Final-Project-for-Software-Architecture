using BowlingTournamentSystem.App.Domain.Results;

namespace BowlingTournamentSystem.App.Domain.Services;

public interface ITournamentService
{
    Task<OperationResult> CreateTournamentAsync(
        string name,
        DateTime tournamentDate,
        string location,
        int capacity,
        Dictionary<string, int>? divisionCapacities = null);

    Task<OperationResult> UpdateTournamentAsync(
        int tournamentId,
        string name,
        DateTime tournamentDate,
        string location,
        int capacity,
        bool registrationOpen,
        Dictionary<string, int>? divisionCapacities = null);

    Task<OperationResult> DeleteTournamentAsync(int tournamentId);
    Task<OperationResult> OpenRegistrationAsync(int tournamentId);
    Task<OperationResult> CloseRegistrationAsync(int tournamentId);
}