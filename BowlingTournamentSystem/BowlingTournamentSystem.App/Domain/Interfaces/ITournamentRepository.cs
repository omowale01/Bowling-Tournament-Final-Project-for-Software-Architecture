using BowlingTournamentSystem.App.Domain.Entities;

namespace BowlingTournamentSystem.App.Domain.Interfaces;

public interface ITournamentRepository
{
    Task<Tournament?> GetByIdAsync(int tournamentId);
    Task<Tournament?> GetTournamentWithDivisionsAsync(int tournamentId);
    Task<IEnumerable<Tournament>> GetAllAsync();
    Task<Tournament> AddAsync(Tournament tournament);
    Task UpdateAsync(Tournament tournament);
    Task DeleteAsync(int tournamentId);
    Task<bool> ExistsAsync(int tournamentId);
    Task<int> GetCurrentRegistrationCountAsync(int tournamentId);
    Task<int> GetDivisionRegistrationCountAsync(int tournamentId, string divisionName);
    Task<DivisionCapacity?> GetDivisionCapacityAsync(int tournamentId, string divisionName);
    Task AddDivisionCapacityAsync(DivisionCapacity divisionCapacity);
    Task UpdateDivisionCapacityAsync(DivisionCapacity divisionCapacity);
    Task RemoveDivisionCapacitiesAsync(int tournamentId);
}