using BowlingTournamentSystem.App.ViewModels;

namespace BowlingTournamentSystem.App.Queries;

public interface IGetTournamentTeamsQuery
{
    Task<List<RegisteredTeamViewModel>> ExecuteAsync(int tournamentId);
}