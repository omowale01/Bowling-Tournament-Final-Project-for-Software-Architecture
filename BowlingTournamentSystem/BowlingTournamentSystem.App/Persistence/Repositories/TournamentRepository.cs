using Microsoft.EntityFrameworkCore;
using BowlingTournamentSystem.App.Domain.Entities;
using BowlingTournamentSystem.App.Domain.Enums;
using BowlingTournamentSystem.App.Domain.Interfaces;

namespace BowlingTournamentSystem.App.Persistence.Repositories;

public sealed class TournamentRepository : ITournamentRepository
{
    private readonly AppDbContext _context;

    public TournamentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Tournament?> GetByIdAsync(int tournamentId)
    {
        return await _context.Tournaments.FirstOrDefaultAsync(t => t.TournamentId == tournamentId);
    }

    public async Task<Tournament?> GetTournamentWithDivisionsAsync(int tournamentId)
    {
        return await _context.Tournaments
            .Include(t => t.DivisionCapacities)
            .FirstOrDefaultAsync(t => t.TournamentId == tournamentId);
    }

    public async Task<IEnumerable<Tournament>> GetAllAsync()
    {
        return await _context.Tournaments.OrderBy(t => t.TournamentDate).ToListAsync();
    }

    public async Task<Tournament> AddAsync(Tournament tournament)
    {
        tournament.CreatedAt = DateTime.UtcNow;
        await _context.Tournaments.AddAsync(tournament);
        await _context.SaveChangesAsync();
        return tournament;
    }

    public async Task UpdateAsync(Tournament tournament)
    {
        tournament.UpdatedAt = DateTime.UtcNow;
        _context.Tournaments.Update(tournament);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int tournamentId)
    {
        var tournament = await GetByIdAsync(tournamentId);
        if (tournament != null)
        {
            _context.Tournaments.Remove(tournament);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int tournamentId)
    {
        return await _context.Tournaments.AnyAsync(t => t.TournamentId == tournamentId);
    }

    public async Task<int> GetCurrentRegistrationCountAsync(int tournamentId)
    {
        return await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && r.Status == RegistrationStatus.Confirmed);
    }

    public async Task<int> GetDivisionRegistrationCountAsync(int tournamentId, string divisionName)
    {
        return await _context.TournamentRegistrations
            .Where(r => r.TournamentId == tournamentId &&
                        r.DivisionName == divisionName &&
                        !r.WaitlistPosition.HasValue &&
                        r.Status != RegistrationStatus.Cancelled)
            .CountAsync();
    }

    public async Task<DivisionCapacity?> GetDivisionCapacityAsync(int tournamentId, string divisionName)
    {
        return await _context.DivisionCapacities
            .FirstOrDefaultAsync(d => d.TournamentId == tournamentId && d.DivisionName == divisionName);
    }

    public async Task AddDivisionCapacityAsync(DivisionCapacity divisionCapacity)
    {
        divisionCapacity.CreatedAt = DateTime.UtcNow;
        await _context.DivisionCapacities.AddAsync(divisionCapacity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateDivisionCapacityAsync(DivisionCapacity divisionCapacity)
    {
        divisionCapacity.UpdatedAt = DateTime.UtcNow;
        _context.DivisionCapacities.Update(divisionCapacity);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveDivisionCapacitiesAsync(int tournamentId)
    {
        var capacities = _context.DivisionCapacities.Where(d => d.TournamentId == tournamentId);
        _context.DivisionCapacities.RemoveRange(capacities);
        await _context.SaveChangesAsync();
    }
}