using BowlingTournamentSystem.App.ViewModels;

namespace BowlingTournamentSystem.App.Queries;

public interface IGetTournamentListQuery
{
    Task<List<TournamentListViewModel>> ExecuteAsync();
}