using BowlingTournamentSystem.App.Domain.Entities;
using BowlingTournamentSystem.App.Domain.Enums;
using BowlingTournamentSystem.App.Domain.Interfaces;
using BowlingTournamentSystem.App.Domain.Results;

namespace BowlingTournamentSystem.App.Domain.Services;

public sealed class TeamService : ITeamService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IRegistrationRepository _registrationRepository;

    public TeamService(ITeamRepository teamRepository, IRegistrationRepository registrationRepository)
    {
        _teamRepository = teamRepository;
        _registrationRepository = registrationRepository;
    }

    public async Task<TeamValidationResult> CreateTeamAsync(string teamName, string? divisionId)
    {
        if (string.IsNullOrWhiteSpace(teamName))
        {
            return TeamValidationResult.Failure("Team name is required.");
        }

        var team = new Team
        {
            TeamName = teamName,
            DivisionId = divisionId,
            PlayerCount = 0,
            CreatedAt = DateTime.UtcNow
        };

        var savedTeam = await _teamRepository.AddAsync(team);
        return TeamValidationResult.Success(savedTeam.TeamId);
    }

    public async Task<OperationResult> AddPlayerToTeamAsync(int teamId, string playerName, string email, string city, string province)
    {
        var team = await _teamRepository.GetTeamWithPlayersAsync(teamId);
        if (team == null) return OperationResult.Failure("Team not found.");

        if (team.Players.Count >= 4) return OperationResult.Failure("Team already has the maximum of 4 players.");

        var player = new Player
        {
            PlayerName = playerName,
            Email = email,
            City = city,
            Province = province,
            TeamId = teamId
        };

        team.Players.Add(player);
        team.PlayerCount = team.Players.Count;
        team.UpdatedAt = DateTime.UtcNow;
        await _teamRepository.UpdateAsync(team);

        return OperationResult.Success("Player added successfully.");
    }

    public async Task<OperationResult> RemovePlayerFromTeamAsync(int teamId, int playerId)
    {
        var team = await _teamRepository.GetTeamWithPlayersAsync(teamId);
        if (team == null) return OperationResult.Failure("Team not found.");

        var player = team.Players.FirstOrDefault(p => p.PlayerId == playerId);
        if (player == null) return OperationResult.Failure("Player not found on this team.");

        team.Players.Remove(player);
        team.PlayerCount = team.Players.Count;
        team.UpdatedAt = DateTime.UtcNow;
        await _teamRepository.UpdateAsync(team);

        return OperationResult.Success("Player removed successfully.");
    }

    public async Task<OperationResult> MarkTeamAsPaidAsync(int teamId)
    {
        var registrations = await _registrationRepository.GetRegistrationsByTeamAsync(teamId);
        foreach (var registration in registrations.Where(r => r.Status != RegistrationStatus.Cancelled))
        {
            registration.PaymentStatus = PaymentStatus.Paid;
            registration.PaymentDate = DateTime.UtcNow;
            if (!registration.WaitlistPosition.HasValue && registration.Status == RegistrationStatus.Pending)
            {
                registration.Confirm();
            }
            await _registrationRepository.UpdateAsync(registration);
        }
        return OperationResult.Success("Team marked as paid.");
    }

    public async Task<OperationResult> MarkTeamAsUnpaidAsync(int teamId)
    {
        var registrations = await _registrationRepository.GetRegistrationsByTeamAsync(teamId);
        foreach (var registration in registrations.Where(r => r.Status != RegistrationStatus.Cancelled))
        {
            registration.PaymentStatus = PaymentStatus.Unpaid;
            registration.PaymentDate = null;
            if (registration.Status == RegistrationStatus.Confirmed)
            {
                registration.Status = RegistrationStatus.Pending;
            }
            await _registrationRepository.UpdateAsync(registration);
        }
        return OperationResult.Success("Team marked as unpaid.");
    }

    public async Task<PaymentStatus?> GetTeamPaymentStatusAsync(int teamId)
    {
        var registrations = await _registrationRepository.GetRegistrationsByTeamAsync(teamId);
        var activeRegistration = registrations.FirstOrDefault(r => r.Status != RegistrationStatus.Cancelled);
        return activeRegistration?.PaymentStatus;
    }
}