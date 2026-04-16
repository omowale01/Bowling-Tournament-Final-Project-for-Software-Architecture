using BowlingTournamentSystem.App.Domain.Enums;

namespace BowlingTournamentSystem.App.Domain.Entities;

public sealed class TournamentRegistration
{
    public int RegistrationId { get; set; }
    public int TournamentId { get; set; }
    public int TeamId { get; set; }
    public string DivisionName { get; set; } = string.Empty;  // NEW: Division chosen at registration
    public DateTime RegisteredOn { get; set; }
    public RegistrationStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public DateTime? PaymentDate { get; set; }
    public int? WaitlistPosition { get; set; }
    public DateTime? WaitlistAddedOn { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Tournament Tournament { get; set; } = null!;
    public Team Team { get; set; } = null!;

    public bool CanBeConfirmed()
    {
        return PaymentStatus == PaymentStatus.Paid && Status == RegistrationStatus.Pending && !WaitlistPosition.HasValue;
    }

    public void Confirm()
    {
        if (CanBeConfirmed())
        {
            Status = RegistrationStatus.Confirmed;
            WaitlistPosition = null;
            WaitlistAddedOn = null;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void Cancel()
    {
        if (Status != RegistrationStatus.Cancelled)
        {
            Status = RegistrationStatus.Cancelled;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void AddToWaitlist(int position)
    {
        WaitlistPosition = position;
        WaitlistAddedOn = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}