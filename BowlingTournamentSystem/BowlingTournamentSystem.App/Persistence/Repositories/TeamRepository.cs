using Microsoft.EntityFrameworkCore;
using BowlingTournamentSystem.App.Domain.Entities;
using BowlingTournamentSystem.App.Domain.Interfaces;

namespace BowlingTournamentSystem.App.Persistence.Repositories;

public sealed class TeamRepository : ITeamRepository
{
    private readonly AppDbContext _context;

    public TeamRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Team?> GetByIdAsync(int teamId)
    {
        return await _context.Teams.FirstOrDefaultAsync(t => t.TeamId == teamId);
    }

    public async Task<Team?> GetTeamWithPlayersAsync(int teamId)
    {
        return await _context.Teams
            .Include(t => t.Players)
            .FirstOrDefaultAsync(t => t.TeamId == teamId);
    }

    public async Task<IEnumerable<Team>> GetAllAsync()
    {
        return await _context.Teams.OrderBy(t => t.TeamName).ToListAsync();
    }

    public async Task<Team> AddAsync(Team team)
    {
        team.CreatedAt = DateTime.UtcNow;
        await _context.Teams.AddAsync(team);
        await _context.SaveChangesAsync();
        return team;
    }

    public async Task UpdateAsync(Team team)
    {
        team.UpdatedAt = DateTime.UtcNow;
        _context.Teams.Update(team);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int teamId)
    {
        var team = await GetByIdAsync(teamId);
        if (team != null)
        {
            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int teamId)
    {
        return await _context.Teams.AnyAsync(t => t.TeamId == teamId);
    }
}