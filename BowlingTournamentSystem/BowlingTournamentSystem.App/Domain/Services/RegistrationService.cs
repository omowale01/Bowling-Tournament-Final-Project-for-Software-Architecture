using BowlingTournamentSystem.App.Domain.Entities;
using BowlingTournamentSystem.App.Domain.Enums;
using BowlingTournamentSystem.App.Domain.Interfaces;
using BowlingTournamentSystem.App.Domain.Results;

namespace BowlingTournamentSystem.App.Domain.Services;

public sealed class RegistrationService : IRegistrationService
{
    private readonly ITournamentRepository _tournamentRepository;
    private readonly ITeamRepository _teamRepository;
    private readonly IRegistrationRepository _registrationRepository;

    public RegistrationService(
        ITournamentRepository tournamentRepository,
        ITeamRepository teamRepository,
        IRegistrationRepository registrationRepository)
    {
        _tournamentRepository = tournamentRepository;
        _teamRepository = teamRepository;
        _registrationRepository = registrationRepository;
    }

    public async Task<RegistrationResult> RegisterTeamForTournamentAsync(int teamId, int tournamentId, string divisionName, DateTime registrationDate)
    {
        var tournament = await _tournamentRepository.GetTournamentWithDivisionsAsync(tournamentId);
        if (tournament == null)
            return RegistrationResult.Failure(RegistrationOutcome.TournamentNotFound, "Tournament not found.");

        if (!tournament.CanAcceptRegistration())
            return RegistrationResult.Failure(RegistrationOutcome.TournamentClosed, "Tournament is not accepting registrations.");

        var team = await _teamRepository.GetTeamWithPlayersAsync(teamId);
        if (team == null)
            return RegistrationResult.Failure(RegistrationOutcome.TeamNotFound, "Team not found.");

        if (!team.HasExactlyFourPlayers())
            return RegistrationResult.Failure(RegistrationOutcome.InvalidTeamComposition, $"Team must have exactly 4 players. Current: {team.Players.Count}");

        if (await _registrationRepository.IsTeamRegisteredForTournamentAsync(teamId, tournamentId))
            return RegistrationResult.Failure(RegistrationOutcome.AlreadyRegistered, "Team already registered.");

        var divisionCapacity = tournament.GetDivisionCapacity(divisionName);
        if (divisionCapacity == null)
            return RegistrationResult.Failure(RegistrationOutcome.InvalidDivision, $"Division '{divisionName}' is not valid for this tournament.");

        var teamRegistrations = await _registrationRepository.GetRegistrationsByTeamAsync(teamId);
        var isTeamPaid = teamRegistrations.Any(r => r.PaymentStatus == PaymentStatus.Paid);

        var currentTournamentCount = await _registrationRepository.GetActiveRegistrationCountAsync(tournamentId);
        var currentDivisionCount = await _tournamentRepository.GetDivisionRegistrationCountAsync(tournamentId, divisionName);

        bool isTournamentFull = tournament.IsFull(currentTournamentCount);
        bool isDivisionFull = tournament.IsDivisionFull(divisionName, currentDivisionCount);

        TournamentRegistration registration;

        if (!isTournamentFull && !isDivisionFull)
        {
            registration = new TournamentRegistration
            {
                TournamentId = tournamentId,
                TeamId = teamId,
                DivisionName = divisionName,
                RegisteredOn = registrationDate,
                Status = isTeamPaid ? RegistrationStatus.Confirmed : RegistrationStatus.Pending,
                PaymentStatus = isTeamPaid ? PaymentStatus.Paid : PaymentStatus.Unpaid,
                PaymentDate = isTeamPaid ? DateTime.UtcNow : null,
                WaitlistPosition = null,
                CreatedAt = DateTime.UtcNow
            };

            var saved = await _registrationRepository.AddAsync(registration);
            string message = isTeamPaid ? "Team registered and confirmed!" : "Team registered! Mark payment to confirm.";
            return RegistrationResult.Success(saved.RegistrationId, message);
        }
        else
        {
            var waitlistCount = await _registrationRepository.GetWaitlistCountAsync(tournamentId);
            var waitlistPosition = waitlistCount + 1;

            registration = new TournamentRegistration
            {
                TournamentId = tournamentId,
                TeamId = teamId,
                DivisionName = divisionName,
                RegisteredOn = registrationDate,
                Status = RegistrationStatus.Pending,
                PaymentStatus = isTeamPaid ? PaymentStatus.Paid : PaymentStatus.Unpaid,
                PaymentDate = isTeamPaid ? DateTime.UtcNow : null,
                WaitlistPosition = waitlistPosition,
                WaitlistAddedOn = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            var saved = await _registrationRepository.AddAsync(registration);
            string reason = isTournamentFull ? "tournament is full" : $"{divisionName} division is full";
            string message = $"Tournament {reason}. Team added to waitlist at position {waitlistPosition}.";
            return RegistrationResult.Success(saved.RegistrationId, message);
        }
    }

    public async Task<OperationResult> CancelRegistrationAsync(int registrationId)
    {
        var registration = await _registrationRepository.GetByIdAsync(registrationId);
        if (registration == null) return OperationResult.Failure("Registration not found.");

        var tournamentId = registration.TournamentId;
        var wasConfirmed = registration.Status == RegistrationStatus.Confirmed;
        var wasWaitlisted = registration.WaitlistPosition.HasValue;

        registration.Cancel();
        await _registrationRepository.UpdateAsync(registration);

        if (wasConfirmed)
        {
            var promoted = await PromoteNextEligibleFromWaitlistAsync(tournamentId);
            if (promoted)
                return OperationResult.Success("Registration cancelled. A team from the waitlist has been promoted.");
            return OperationResult.Success("Registration cancelled. No eligible teams on waitlist.");
        }

        if (wasWaitlisted)
        {
            await _registrationRepository.ReorderWaitlistAsync(tournamentId, registration.WaitlistPosition ?? 1);
            return OperationResult.Success("Waitlisted registration cancelled.");
        }

        return OperationResult.Success("Registration cancelled successfully.");
    }

    public async Task<OperationResult> ConfirmRegistrationAsync(int registrationId)
    {
        var registration = await _registrationRepository.GetByIdAsync(registrationId);
        if (registration == null) return OperationResult.Failure("Registration not found.");

        if (!registration.CanBeConfirmed())
            return OperationResult.Failure("Registration cannot be confirmed. Payment required.");

        registration.Confirm();
        await _registrationRepository.UpdateAsync(registration);
        return OperationResult.Success("Registration confirmed successfully.");
    }

    public async Task<OperationResult> UpdatePaymentStatusAsync(int teamId, int tournamentId, bool isPaid)
    {
        var registrations = await _registrationRepository.GetRegistrationsByTeamAsync(teamId);
        var tournamentRegistration = registrations.FirstOrDefault(r => r.TournamentId == tournamentId);
        if (tournamentRegistration == null) return OperationResult.Failure("Registration not found.");

        if (isPaid)
        {
            tournamentRegistration.PaymentStatus = PaymentStatus.Paid;
            tournamentRegistration.PaymentDate = DateTime.UtcNow;
            if (!tournamentRegistration.WaitlistPosition.HasValue && tournamentRegistration.Status == RegistrationStatus.Pending)
                tournamentRegistration.Confirm();
        }
        else
        {
            tournamentRegistration.PaymentStatus = PaymentStatus.Unpaid;
            tournamentRegistration.PaymentDate = null;
            if (tournamentRegistration.Status == RegistrationStatus.Confirmed)
                tournamentRegistration.Status = RegistrationStatus.Pending;
        }

        tournamentRegistration.UpdatedAt = DateTime.UtcNow;
        await _registrationRepository.UpdateAsync(tournamentRegistration);
        return OperationResult.Success($"Payment status updated to {(isPaid ? "Paid" : "Unpaid")}.");
    }

    private async Task<bool> PromoteNextEligibleFromWaitlistAsync(int tournamentId)
    {
        var waitlist = await _registrationRepository.GetWaitlistByTournamentAsync(tournamentId);
        var tournament = await _tournamentRepository.GetTournamentWithDivisionsAsync(tournamentId);
        if (tournament == null || !waitlist.Any()) return false;

        var currentTournamentCount = await _registrationRepository.GetActiveRegistrationCountAsync(tournamentId);

        foreach (var waitlistReg in waitlist.OrderBy(w => w.WaitlistPosition))
        {
            var currentDivisionCount = await _tournamentRepository.GetDivisionRegistrationCountAsync(tournamentId, waitlistReg.DivisionName);
            bool tournamentHasSpace = !tournament.IsFull(currentTournamentCount);
            bool divisionHasSpace = !tournament.IsDivisionFull(waitlistReg.DivisionName, currentDivisionCount);

            if (tournamentHasSpace && divisionHasSpace)
            {
                waitlistReg.WaitlistPosition = null;
                waitlistReg.WaitlistAddedOn = null;
                waitlistReg.Status = waitlistReg.PaymentStatus == PaymentStatus.Paid ? RegistrationStatus.Confirmed : RegistrationStatus.Pending;
                waitlistReg.UpdatedAt = DateTime.UtcNow;
                await _registrationRepository.UpdateAsync(waitlistReg);
                await _registrationRepository.ReorderWaitlistAsync(tournamentId, 1);
                return true;
            }
        }
        return false;
    }
}