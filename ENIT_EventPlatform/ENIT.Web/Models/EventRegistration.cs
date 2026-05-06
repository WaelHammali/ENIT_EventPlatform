using ENIT_EventPlatform.Enums;

namespace ENIT_EventPlatform.Models
{
    public class EventRegistration
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public RegistrationStatus Status { get; set; } = RegistrationStatus.Pending;
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
        public DateTime? CancelledAt { get; set; }
        public string? CancellationReason { get; set; }

        // Navigation properties
        public virtual Event? Event { get; set; }
        public virtual ApplicationUser? User { get; set; }
    }
}