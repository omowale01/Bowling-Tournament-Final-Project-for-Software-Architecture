using Microsoft.EntityFrameworkCore;
using BowlingTournamentSystem.App.Persistence;
using BowlingTournamentSystem.App.Domain.Enums;
using BowlingTournamentSystem.App.Queries;
using BowlingTournamentSystem.App.ViewModels;

namespace BowlingTournamentSystem.App.Persistence.Queries;

public sealed class GetRegistrationsListQuery : IGetRegistrationsListQuery
{
    private readonly AppDbContext _context;

    public GetRegistrationsListQuery(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RegistrationListViewModel>> ExecuteAsync(int tournamentId)
    {
        return await _context.TournamentRegistrations
            .Include(r => r.Team)
            .Where(r => r.TournamentId == tournamentId && r.Status != RegistrationStatus.Cancelled)
            .OrderBy(r => r.RegisteredOn)
            .Select(r => new RegistrationListViewModel
            {
                RegistrationId = r.RegistrationId,
                TeamId = r.TeamId,
                TeamName = r.Team.TeamName,
                DivisionName = r.DivisionName,
                RegisteredOn = r.RegisteredOn,
                Status = r.Status.ToString(),
                PaymentStatus = r.PaymentStatus.ToString(),
                WaitlistPosition = r.WaitlistPosition
            })
            .ToListAsync();
    }
}