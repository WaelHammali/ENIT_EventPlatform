using ENIT_EventPlatform.Enums;

namespace ENIT_EventPlatform.Models
{
    public class Department
    {
        public int Id { get; set; }
        public DepartmentType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Code { get; set; }  // GC, GE, GI, GM, IT
        public string? IconClass { get; set; }
        public string? CoverImageUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
        public virtual ICollection<Club> Clubs { get; set; } = new List<Club>();

        public string DisplayName => $"{Code} - {Name}";
    }
}