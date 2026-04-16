namespace BowlingTournamentSystem.App.Domain.Results;

public sealed class TeamValidationResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? TeamId { get; set; }

    public static TeamValidationResult Success(int teamId) => new()
    {
        IsSuccess = true,
        Message = "Team created successfully.",
        TeamId = teamId
    };

    public static TeamValidationResult Failure(string message) => new()
    {
        IsSuccess = false,
        Message = message,
        TeamId = null
    };
}