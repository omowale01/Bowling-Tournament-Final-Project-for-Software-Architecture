using BowlingTournamentSystem.App.Domain.Entities;

namespace BowlingTournamentSystem.App.Domain.Interfaces;

public interface ITeamRepository
{
    Task<Team?> GetByIdAsync(int teamId);
    Task<IEnumerable<Team>> GetAllAsync();
    Task<Team> AddAsync(Team team);
    Task UpdateAsync(Team team);
    Task DeleteAsync(int teamId);
    Task<bool> ExistsAsync(int teamId);
    Task<Team?> GetTeamWithPlayersAsync(int teamId);
}