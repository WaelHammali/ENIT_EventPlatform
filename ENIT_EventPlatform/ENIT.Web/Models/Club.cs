namespace ENIT_EventPlatform.Models
{
    public class Club
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; } // TECH, PROFESSIONNEL, DÉPARTEMENTAL
        public string? LogoUrl { get; set; }
        public string? Email { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }

        // Département rattaché (optionnel)
        public int? DepartmentId { get; set; }
        public string? PresidentId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Department? Department { get; set; }
        public virtual ApplicationUser? President { get; set; }
        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
        public virtual ICollection<ClubMember> Members { get; set; } = new List<ClubMember>();
    }

    public class ClubMember
    {
        public int Id { get; set; }
        public int ClubId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? Role { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual Club? Club { get; set; }
        public virtual ApplicationUser? User { get; set; }
    }
}