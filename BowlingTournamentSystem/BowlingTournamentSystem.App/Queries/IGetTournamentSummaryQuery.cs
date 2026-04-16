using BowlingTournamentSystem.App.ViewModels;

namespace BowlingTournamentSystem.App.Queries;

public interface IGetTournamentSummaryQuery
{
    Task<TournamentSummaryViewModel?> ExecuteAsync(int tournamentId);
}