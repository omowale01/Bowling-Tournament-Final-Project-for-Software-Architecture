namespace BowlingTournamentSystem.App.Domain.Results;

public enum RegistrationOutcome
{
    Success = 0,
    TournamentNotFound = 1,
    TournamentClosed = 2,
    TournamentFull = 3,
    TeamNotFound = 4,
    InvalidTeamComposition = 5,
    AlreadyRegistered = 6,
    PaymentRequired = 7,
    InvalidDivision = 8
}

public sealed class RegistrationResult
{
    public bool IsSuccess { get; set; }
    public RegistrationOutcome Outcome { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? RegistrationId { get; set; }

    public static RegistrationResult Success(int registrationId) => new()
    {
        IsSuccess = true,
        Outcome = RegistrationOutcome.Success,
        Message = "Registration created successfully.",
        RegistrationId = registrationId
    };

    public static RegistrationResult Success(int registrationId, string message) => new()
    {
        IsSuccess = true,
        Outcome = RegistrationOutcome.Success,
        Message = message,
        RegistrationId = registrationId
    };

    public static RegistrationResult Failure(RegistrationOutcome outcome, string message) => new()
    {
        IsSuccess = false,
        Outcome = outcome,
        Message = message,
        RegistrationId = null
    };
}