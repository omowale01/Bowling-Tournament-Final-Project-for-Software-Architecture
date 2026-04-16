using BowlingTournamentSystem.App.ViewModels;

namespace BowlingTournamentSystem.App.Queries;

public interface IGetRegistrationsListQuery
{
    Task<List<RegistrationListViewModel>> ExecuteAsync(int tournamentId);
}