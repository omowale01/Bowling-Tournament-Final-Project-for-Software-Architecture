namespace BowlingTournamentSystem.App.Domain.Results;

public sealed class OperationResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;

    public static OperationResult Success(string message) => new()
    {
        IsSuccess = true,
        Message = message
    };

    public static OperationResult Failure(string message) => new()
    {
        IsSuccess = false,
        Message = message
    };
}