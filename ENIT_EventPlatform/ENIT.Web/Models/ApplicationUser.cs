using Microsoft.AspNetCore.Identity;

namespace ENIT_EventPlatform.Models
{
    // Cette classe étend IdentityUser comme dans votre PDF page 6
    public class ApplicationUser : IdentityUser
    {
        // Propriétés personnalisées
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        // Numéro d'étudiant ENIT
        public string? StudentId { get; set; }

        // Date d'entrée à l'ENIT
        public DateTime EnrollmentDate { get; set; }

        // Photo de profil
        public byte[]? ProfilePicture { get; set; }

        // Département de l'utilisateur (clé étrangère)
        public int DepartmentId { get; set; }

        // Est-ce que l'utilisateur est admin de son département?
        public bool IsDepartmentAdmin { get; set; } = false;

        // Date de création du compte
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Limite de changement de username (comme PDF page 6)
        public int UsernameChangeLimit { get; set; } = 10;

        // Propriété calculée
        public string FullName => $"{FirstName} {LastName}";

        // Relations
        public virtual Department? Department { get; set; }
    }
}