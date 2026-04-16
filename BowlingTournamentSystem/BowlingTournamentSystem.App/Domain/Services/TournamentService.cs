using BowlingTournamentSystem.App.Domain.Entities;
using BowlingTournamentSystem.App.Domain.Interfaces;
using BowlingTournamentSystem.App.Domain.Results;

namespace BowlingTournamentSystem.App.Domain.Services;

public sealed class TournamentService : ITournamentService
{
    private readonly ITournamentRepository _tournamentRepository;
    private readonly IRegistrationRepository _registrationRepository;

    public TournamentService(ITournamentRepository tournamentRepository, IRegistrationRepository registrationRepository)
    {
        _tournamentRepository = tournamentRepository;
        _registrationRepository = registrationRepository;
    }

    public async Task<OperationResult> CreateTournamentAsync(
    string name,
    DateTime tournamentDate,
    string location,
    int capacity,
    Dictionary<string, int>? divisionCapacities = null)
    {
        if (string.IsNullOrWhiteSpace(name)) return OperationResult.Failure("Tournament name is required.");
        if (tournamentDate <= DateTime.UtcNow) return OperationResult.Failure("Tournament date must be in the future.");
        if (string.IsNullOrWhiteSpace(location)) return OperationResult.Failure("Location is required.");
        if (capacity <= 0) return OperationResult.Failure("Capacity must be greater than 0.");

        // NEW: Validate division capacities sum EXACTLY equals tournament capacity
        if (divisionCapacities == null || !divisionCapacities.Any())
        {
            return OperationResult.Failure("At least one division capacity is required.");
        }

        var totalDivisionCapacity = divisionCapacities.Values.Sum();
        if (totalDivisionCapacity != capacity)
        {
            return OperationResult.Failure($"Total division capacity ({totalDivisionCapacity}) must equal tournament capacity ({capacity}). Please adjust division capacities.");
        }

        var tournament = new Tournament
        {
            Name = name.Trim(),
            TournamentDate = tournamentDate,
            Location = location.Trim(),
            Capacity = capacity,
            RegistrationOpen = true,
            CreatedAt = DateTime.UtcNow,
            DivisionCapacities = new List<DivisionCapacity>()
        };

        var savedTournament = await _tournamentRepository.AddAsync(tournament);

        foreach (var divCap in divisionCapacities)
        {
            var divisionCapacity = new DivisionCapacity
            {
                TournamentId = savedTournament.TournamentId,
                DivisionName = divCap.Key,
                Capacity = divCap.Value,
                CreatedAt = DateTime.UtcNow
            };
            await _tournamentRepository.AddDivisionCapacityAsync(divisionCapacity);
        }

        return OperationResult.Success($"Tournament '{savedTournament.Name}' created successfully.");
    }

    public async Task<OperationResult> UpdateTournamentAsync(
     int tournamentId,
     string name,
     DateTime tournamentDate,
     string location,
     int capacity,
     bool registrationOpen,
     Dictionary<string, int>? divisionCapacities = null)
    {
        var tournament = await _tournamentRepository.GetTournamentWithDivisionsAsync(tournamentId);
        if (tournament == null) return OperationResult.Failure("Tournament not found.");

        if (string.IsNullOrWhiteSpace(name)) return OperationResult.Failure("Tournament name is required.");
        if (tournamentDate <= DateTime.UtcNow) return OperationResult.Failure("Tournament date must be in the future.");
        if (string.IsNullOrWhiteSpace(location)) return OperationResult.Failure("Location is required.");
        if (capacity <= 0) return OperationResult.Failure("Capacity must be greater than 0.");

        // NEW: Validate division capacities sum EXACTLY equals tournament capacity
        if (divisionCapacities == null || !divisionCapacities.Any())
        {
            return OperationResult.Failure("At least one division capacity is required.");
        }

        var totalDivisionCapacity = divisionCapacities.Values.Sum();
        if (totalDivisionCapacity != capacity)
        {
            return OperationResult.Failure($"Total division capacity ({totalDivisionCapacity}) must equal tournament capacity ({capacity}). Please adjust division capacities.");
        }

        var currentRegistrations = await _registrationRepository.GetConfirmedRegistrationCountAsync(tournamentId);
        if (capacity < currentRegistrations)
        {
            return OperationResult.Failure($"Cannot reduce capacity to {capacity} because there are already {currentRegistrations} registered teams.");
        }

        tournament.Name = name.Trim();
        tournament.TournamentDate = tournamentDate;
        tournament.Location = location.Trim();
        tournament.Capacity = capacity;
        tournament.RegistrationOpen = registrationOpen;
        tournament.UpdatedAt = DateTime.UtcNow;

        await _tournamentRepository.UpdateAsync(tournament);

        await _tournamentRepository.RemoveDivisionCapacitiesAsync(tournamentId);
        foreach (var divCap in divisionCapacities)
        {
            var divisionCapacity = new DivisionCapacity
            {
                TournamentId = tournamentId,
                DivisionName = divCap.Key,
                Capacity = divCap.Value,
                CreatedAt = DateTime.UtcNow
            };
            await _tournamentRepository.AddDivisionCapacityAsync(divisionCapacity);
        }

        return OperationResult.Success($"Tournament '{tournament.Name}' updated successfully.");
    }

    public async Task<OperationResult> DeleteTournamentAsync(int tournamentId)
    {
        var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);
        if (tournament == null) return OperationResult.Failure("Tournament not found.");

        var registrations = await _registrationRepository.GetRegistrationsByTournamentAsync(tournamentId);
        if (registrations.Any())
        {
            return OperationResult.Failure("Cannot delete tournament with existing registrations. Cancel all registrations first.");
        }

        await _tournamentRepository.DeleteAsync(tournamentId);
        return OperationResult.Success($"Tournament '{tournament.Name}' deleted successfully.");
    }

    public async Task<OperationResult> OpenRegistrationAsync(int tournamentId)
    {
        var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);
        if (tournament == null) return OperationResult.Failure("Tournament not found.");
        if (tournament.RegistrationOpen) return OperationResult.Failure("Registration is already open.");

        tournament.RegistrationOpen = true;
        tournament.UpdatedAt = DateTime.UtcNow;
        await _tournamentRepository.UpdateAsync(tournament);

        return OperationResult.Success($"Registration opened for tournament '{tournament.Name}'.");
    }

    public async Task<OperationResult> CloseRegistrationAsync(int tournamentId)
    {
        var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);
        if (tournament == null) return OperationResult.Failure("Tournament not found.");
        if (!tournament.RegistrationOpen) return OperationResult.Failure("Registration is already closed.");

        tournament.RegistrationOpen = false;
        tournament.UpdatedAt = DateTime.UtcNow;
        await _tournamentRepository.UpdateAsync(tournament);

        return OperationResult.Success($"Registration closed for tournament '{tournament.Name}'.");
    }
}