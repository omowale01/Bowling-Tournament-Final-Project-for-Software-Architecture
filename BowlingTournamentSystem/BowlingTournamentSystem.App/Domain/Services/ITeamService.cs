using BowlingTournamentSystem.App.Domain.Enums;
using BowlingTournamentSystem.App.Domain.Results;

namespace BowlingTournamentSystem.App.Domain.Services;

public interface ITeamService
{
    Task<TeamValidationResult> CreateTeamAsync(string teamName, string? divisionId);
    Task<OperationResult> AddPlayerToTeamAsync(int teamId, string playerName, string email, string city, string province);
    Task<OperationResult> RemovePlayerFromTeamAsync(int teamId, int playerId);
    Task<OperationResult> MarkTeamAsPaidAsync(int teamId);
    Task<OperationResult> MarkTeamAsUnpaidAsync(int teamId);
    Task<PaymentStatus?> GetTeamPaymentStatusAsync(int teamId);
}