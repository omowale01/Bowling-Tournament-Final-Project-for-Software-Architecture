namespace BowlingTournamentSystem.App.ViewModels;

public sealed class RegistrationListViewModel
{
    public int RegistrationId { get; set; }
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string DivisionName { get; set; } = string.Empty;
    public DateTime RegisteredOn { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public int? WaitlistPosition { get; set; }
    public bool CanCancel => Status != "Cancelled";
    public bool CanConfirm => Status == "Pending" && PaymentStatus == "Paid" && !WaitlistPosition.HasValue;
}