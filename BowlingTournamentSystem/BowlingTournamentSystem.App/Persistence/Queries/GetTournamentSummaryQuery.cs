using Microsoft.EntityFrameworkCore;
using BowlingTournamentSystem.App.Persistence;
using BowlingTournamentSystem.App.Domain.Enums;
using BowlingTournamentSystem.App.Queries;
using BowlingTournamentSystem.App.ViewModels;

namespace BowlingTournamentSystem.App.Persistence.Queries;

public sealed class GetTournamentSummaryQuery : IGetTournamentSummaryQuery
{
    private readonly AppDbContext _context;

    public GetTournamentSummaryQuery(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TournamentSummaryViewModel?> ExecuteAsync(int tournamentId)
    {
        // First get the tournament basic info
        var tournament = await _context.Tournaments
            .FirstOrDefaultAsync(t => t.TournamentId == tournamentId);

        if (tournament == null)
            return null;

        // Then get all counts separately
        var confirmedCount = await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && r.Status == RegistrationStatus.Confirmed);

        var pendingCount = await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && r.Status == RegistrationStatus.Pending && !r.WaitlistPosition.HasValue);

        var waitlistCount = await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && r.WaitlistPosition.HasValue);

        var paidCount = await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && r.PaymentStatus == PaymentStatus.Paid && !r.WaitlistPosition.HasValue);

        var unpaidCount = await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && r.PaymentStatus == PaymentStatus.Unpaid && !r.WaitlistPosition.HasValue);

        var activeCount = await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && !r.WaitlistPosition.HasValue && r.Status != RegistrationStatus.Cancelled);

        var availableSpots = tournament.Capacity - activeCount;
        if (availableSpots < 0) availableSpots = 0;

        // Get division summaries separately
        var divisions = await _context.DivisionCapacities
            .Where(d => d.TournamentId == tournamentId)
            .ToListAsync();

        var divisionSummaries = new List<DivisionSummary>();

        foreach (var division in divisions)
        {
            var divisionCount = await _context.TournamentRegistrations
                .CountAsync(r => r.TournamentId == tournamentId &&
                                 r.DivisionName == division.DivisionName &&
                                 !r.WaitlistPosition.HasValue &&
                                 r.Status != RegistrationStatus.Cancelled);

            divisionSummaries.Add(new DivisionSummary
            {
                DivisionName = division.DivisionName,
                Capacity = division.Capacity,
                CurrentCount = divisionCount
            });
        }

        var summary = new TournamentSummaryViewModel
        {
            TournamentId = tournament.TournamentId,
            Name = tournament.Name,
            TournamentDate = tournament.TournamentDate,
            Location = tournament.Location,
            Capacity = tournament.Capacity,
            ConfirmedRegistrations = confirmedCount,
            PendingRegistrations = pendingCount,
            WaitlistCount = waitlistCount,
            PaidRegistrations = paidCount,
            UnpaidRegistrations = unpaidCount,
            AvailableSpots = availableSpots,
            DivisionSummaries = divisionSummaries
        };

        return summary;
    }
}