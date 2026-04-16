using BowlingTournamentSystem.App.ViewModels;

namespace BowlingTournamentSystem.App.Queries;

public interface IGetTournamentDetailsQuery
{
    Task<TournamentDetailsViewModel?> ExecuteAsync(int tournamentId);
}