using Microsoft.EntityFrameworkCore;
using BowlingTournamentSystem.App.Persistence;
using BowlingTournamentSystem.App.Domain.Enums;
using BowlingTournamentSystem.App.Queries;
using BowlingTournamentSystem.App.ViewModels;

namespace BowlingTournamentSystem.App.Persistence.Queries;

public sealed class GetTournamentDetailsQuery : IGetTournamentDetailsQuery
{
    private readonly AppDbContext _context;

    public GetTournamentDetailsQuery(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TournamentDetailsViewModel?> ExecuteAsync(int tournamentId)
    {
        // Get tournament basic info
        var tournament = await _context.Tournaments
            .FirstOrDefaultAsync(t => t.TournamentId == tournamentId);

        if (tournament == null)
            return null;

        // Get counts
        var currentRegistrations = await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && !r.WaitlistPosition.HasValue && r.Status != RegistrationStatus.Cancelled);

        var waitlistCount = await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && r.WaitlistPosition.HasValue && r.Status != RegistrationStatus.Cancelled);

        // Get active teams
        var activeRegistrations = await _context.TournamentRegistrations
            .Include(r => r.Team)
            .Where(r => r.TournamentId == tournamentId && !r.WaitlistPosition.HasValue && r.Status != RegistrationStatus.Cancelled)
            .OrderBy(r => r.RegisteredOn)
            .ToListAsync();

        var activeTeams = activeRegistrations.Select(r => new RegisteredTeamViewModel
        {
            TeamId = r.TeamId,
            TeamName = r.Team.TeamName,
            DivisionName = r.DivisionName,
            RegisteredOn = r.RegisteredOn,
            PaymentStatus = r.PaymentStatus.ToString(),
            IsConfirmed = r.Status == RegistrationStatus.Confirmed
        }).ToList();

        // Get waitlist
        var waitlistRegistrations = await _context.TournamentRegistrations
            .Include(r => r.Team)
            .Where(r => r.TournamentId == tournamentId && r.WaitlistPosition.HasValue && r.Status != RegistrationStatus.Cancelled)
            .OrderBy(r => r.WaitlistPosition)
            .ToListAsync();

        var waitlist = waitlistRegistrations.Select(r => new WaitlistViewModel
        {
            RegistrationId = r.RegistrationId,
            TeamId = r.TeamId,
            TeamName = r.Team.TeamName,
            DivisionName = r.DivisionName,
            RegisteredOn = r.RegisteredOn,
            WaitlistPosition = r.WaitlistPosition ?? 0,
            PaymentStatus = r.PaymentStatus.ToString(),
            WaitlistAddedOn = r.WaitlistAddedOn
        }).ToList();

        // Get division capacities
        var divisions = await _context.DivisionCapacities
            .Where(d => d.TournamentId == tournamentId)
            .ToListAsync();

        var divisionCapacities = new List<DivisionCapacityDisplay>();

        foreach (var div in divisions)
        {
            var divisionCount = await _context.TournamentRegistrations
                .CountAsync(r => r.TournamentId == tournamentId &&
                                 r.DivisionName == div.DivisionName &&
                                 !r.WaitlistPosition.HasValue &&
                                 r.Status != RegistrationStatus.Cancelled);

            divisionCapacities.Add(new DivisionCapacityDisplay
            {
                DivisionName = div.DivisionName,
                Capacity = div.Capacity,
                CurrentCount = divisionCount
            });
        }

        var result = new TournamentDetailsViewModel
        {
            TournamentId = tournament.TournamentId,
            Name = tournament.Name,
            TournamentDate = tournament.TournamentDate,
            Location = tournament.Location,
            Capacity = tournament.Capacity,
            CurrentRegistrations = currentRegistrations,
            WaitlistCount = waitlistCount,
            RegistrationOpen = tournament.RegistrationOpen,
            RegisteredTeams = activeTeams,
            Waitlist = waitlist,
            DivisionCapacities = divisionCapacities
        };

        return result;
    }
}