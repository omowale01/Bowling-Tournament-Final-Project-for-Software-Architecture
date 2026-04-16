using Microsoft.EntityFrameworkCore;
using BowlingTournamentSystem.App.Domain.Entities;
using BowlingTournamentSystem.App.Domain.Enums;
using BowlingTournamentSystem.App.Domain.Interfaces;

namespace BowlingTournamentSystem.App.Persistence.Repositories;

public sealed class RegistrationRepository : IRegistrationRepository
{
    private readonly AppDbContext _context;

    public RegistrationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TournamentRegistration?> GetByIdAsync(int registrationId)
    {
        return await _context.TournamentRegistrations
            .Include(r => r.Tournament)
            .Include(r => r.Team)
            .FirstOrDefaultAsync(r => r.RegistrationId == registrationId);
    }

    public async Task<TournamentRegistration> AddAsync(TournamentRegistration registration)
    {
        registration.CreatedAt = DateTime.UtcNow;
        await _context.TournamentRegistrations.AddAsync(registration);
        await _context.SaveChangesAsync();
        return registration;
    }

    public async Task UpdateAsync(TournamentRegistration registration)
    {
        registration.UpdatedAt = DateTime.UtcNow;
        _context.TournamentRegistrations.Update(registration);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> IsTeamRegisteredForTournamentAsync(int teamId, int tournamentId)
    {
        return await _context.TournamentRegistrations
            .AnyAsync(r => r.TeamId == teamId &&
                           r.TournamentId == tournamentId &&
                           r.Status != RegistrationStatus.Cancelled);
    }

    public async Task<IEnumerable<TournamentRegistration>> GetRegistrationsByTournamentAsync(int tournamentId)
    {
        return await _context.TournamentRegistrations
            .Include(r => r.Team)
            .Where(r => r.TournamentId == tournamentId)
            .OrderBy(r => r.RegisteredOn)
            .ToListAsync();
    }

    public async Task<IEnumerable<TournamentRegistration>> GetRegistrationsByTeamAsync(int teamId)
    {
        return await _context.TournamentRegistrations
            .Include(r => r.Tournament)
            .Where(r => r.TeamId == teamId)
            .OrderBy(r => r.RegisteredOn)
            .ToListAsync();
    }

    public async Task<int> GetConfirmedRegistrationCountAsync(int tournamentId)
    {
        return await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId && r.Status == RegistrationStatus.Confirmed);
    }

    public async Task<IEnumerable<TournamentRegistration>> GetWaitlistByTournamentAsync(int tournamentId)
    {
        return await _context.TournamentRegistrations
            .Include(r => r.Team)
            .Where(r => r.TournamentId == tournamentId &&
                        r.WaitlistPosition.HasValue &&
                        r.Status != RegistrationStatus.Cancelled)
            .OrderBy(r => r.WaitlistPosition)
            .ToListAsync();
    }

    public async Task<int> GetWaitlistCountAsync(int tournamentId)
    {
        return await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId &&
                             r.WaitlistPosition.HasValue &&
                             r.Status != RegistrationStatus.Cancelled);
    }

    public async Task<int> GetActiveRegistrationCountAsync(int tournamentId)
    {
        return await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId &&
                             !r.WaitlistPosition.HasValue &&
                             r.Status != RegistrationStatus.Cancelled);
    }

    public async Task<TournamentRegistration?> GetNextWaitlistRegistrationAsync(int tournamentId)
    {
        return await _context.TournamentRegistrations
            .Where(r => r.TournamentId == tournamentId && r.WaitlistPosition.HasValue && r.Status != RegistrationStatus.Cancelled)
            .OrderBy(r => r.WaitlistPosition)
            .FirstOrDefaultAsync();
    }

    public async Task<int> PromoteNextFromWaitlistAsync(int tournamentId)
    {
        var nextWaitlist = await GetNextWaitlistRegistrationAsync(tournamentId);
        if (nextWaitlist == null) return 0;

        nextWaitlist.WaitlistPosition = null;
        nextWaitlist.WaitlistAddedOn = null;
        nextWaitlist.Status = nextWaitlist.PaymentStatus == PaymentStatus.Paid
            ? RegistrationStatus.Confirmed
            : RegistrationStatus.Pending;
        nextWaitlist.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await ReorderWaitlistAsync(tournamentId, 1);
        return nextWaitlist.RegistrationId;
    }

    public async Task ReorderWaitlistAsync(int tournamentId, int startingPosition)
    {
        var waitlist = await _context.TournamentRegistrations
            .Where(r => r.TournamentId == tournamentId && r.WaitlistPosition.HasValue && r.Status != RegistrationStatus.Cancelled)
            .OrderBy(r => r.WaitlistPosition)
            .ToListAsync();

        int position = startingPosition;
        foreach (var reg in waitlist)
        {
            reg.WaitlistPosition = position++;
            reg.UpdatedAt = DateTime.UtcNow;
        }
        await _context.SaveChangesAsync();
    }

    public async Task<int> GetPendingRegistrationCountAsync(int tournamentId)
    {
        return await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId &&
                             r.Status == RegistrationStatus.Pending &&
                             !r.WaitlistPosition.HasValue);
    }

    public async Task<int> GetPaidRegistrationCountAsync(int tournamentId)
    {
        return await _context.TournamentRegistrations
            .CountAsync(r => r.TournamentId == tournamentId &&
                             r.PaymentStatus == PaymentStatus.Paid &&
                             !r.WaitlistPosition.HasValue);
    }
}