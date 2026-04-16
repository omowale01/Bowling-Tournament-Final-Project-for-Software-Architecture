using Microsoft.EntityFrameworkCore;
using BowlingTournamentSystem.App.Persistence;
using BowlingTournamentSystem.App.Domain.Enums;
using BowlingTournamentSystem.App.Queries;
using BowlingTournamentSystem.App.ViewModels; 

namespace BowlingTournamentSystem.App.Persistence.Queries;

public sealed class GetTournamentListQuery : IGetTournamentListQuery
{
    private readonly AppDbContext _context;

    public GetTournamentListQuery(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TournamentListViewModel>> ExecuteAsync()
    {
        return await _context.Tournaments
            .OrderBy(t => t.TournamentDate)
            .Select(t => new TournamentListViewModel
            {
                TournamentId = t.TournamentId,
                Name = t.Name,
                TournamentDate = t.TournamentDate,
                Location = t.Location,
                Capacity = t.Capacity,
                CurrentRegistrations = _context.TournamentRegistrations
                    .Count(r => r.TournamentId == t.TournamentId && r.Status == RegistrationStatus.Confirmed),
                RegistrationOpen = t.RegistrationOpen
            })
            .ToListAsync();
    }
}