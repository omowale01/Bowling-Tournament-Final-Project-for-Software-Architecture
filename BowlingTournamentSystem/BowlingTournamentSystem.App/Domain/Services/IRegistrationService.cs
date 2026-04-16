using BowlingTournamentSystem.App.Domain.Results;

namespace BowlingTournamentSystem.App.Domain.Services;

public interface IRegistrationService
{
    Task<RegistrationResult> RegisterTeamForTournamentAsync(int teamId, int tournamentId, string divisionName, DateTime registrationDate);
    Task<OperationResult> CancelRegistrationAsync(int registrationId);
    Task<OperationResult> ConfirmRegistrationAsync(int registrationId);
    Task<OperationResult> UpdatePaymentStatusAsync(int teamId, int tournamentId, bool isPaid);
}