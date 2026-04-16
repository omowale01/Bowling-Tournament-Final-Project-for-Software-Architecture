using Microsoft.EntityFrameworkCore;
using BowlingTournamentSystem.App.Persistence;
using BowlingTournamentSystem.App.Domain.Enums;
using BowlingTournamentSystem.App.Queries;
using BowlingTournamentSystem.App.ViewModels;

namespace BowlingTournamentSystem.App.Persistence.Queries;

public sealed class GetTournamentTeamsQuery : IGetTournamentTeamsQuery
{
    private readonly AppDbContext _context;

    public GetTournamentTeamsQuery(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RegisteredTeamViewModel>> ExecuteAsync(int tournamentId)
    {
        
        return await _context.TournamentRegistrations
            .Include(r => r.Team)
            .Where(r => r.TournamentId == tournamentId &&
                        r.Status == RegistrationStatus.Confirmed)  
            .OrderBy(r => r.RegisteredOn)
            .Select(r => new RegisteredTeamViewModel
            {
                TeamId = r.TeamId,
                TeamName = r.Team.TeamName,
                RegisteredOn = r.RegisteredOn,
                PaymentStatus = r.PaymentStatus.ToString(),
                IsConfirmed = r.Status == RegistrationStatus.Confirmed
            })
            .ToListAsync();
    }
}