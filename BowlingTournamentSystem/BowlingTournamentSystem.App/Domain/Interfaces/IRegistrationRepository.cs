using BowlingTournamentSystem.App.Domain.Entities;

namespace BowlingTournamentSystem.App.Domain.Interfaces;

public interface IRegistrationRepository
{
    Task<TournamentRegistration?> GetByIdAsync(int registrationId);
    Task<TournamentRegistration> AddAsync(TournamentRegistration registration);
    Task UpdateAsync(TournamentRegistration registration);
    Task<bool> IsTeamRegisteredForTournamentAsync(int teamId, int tournamentId);
    Task<IEnumerable<TournamentRegistration>> GetRegistrationsByTournamentAsync(int tournamentId);
    Task<IEnumerable<TournamentRegistration>> GetRegistrationsByTeamAsync(int teamId);
    Task<int> GetConfirmedRegistrationCountAsync(int tournamentId);
    Task<IEnumerable<TournamentRegistration>> GetWaitlistByTournamentAsync(int tournamentId);
    Task<int> GetWaitlistCountAsync(int tournamentId);
    Task<int> GetActiveRegistrationCountAsync(int tournamentId);
    Task<TournamentRegistration?> GetNextWaitlistRegistrationAsync(int tournamentId);
    Task<int> PromoteNextFromWaitlistAsync(int tournamentId);
    Task ReorderWaitlistAsync(int tournamentId, int startingPosition);
    Task<int> GetPendingRegistrationCountAsync(int tournamentId);
    Task<int> GetPaidRegistrationCountAsync(int tournamentId);
}