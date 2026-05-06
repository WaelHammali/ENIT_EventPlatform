using ENIT_EventPlatform.Enums;

namespace ENIT_EventPlatform.Models
{
    public class Event
    {
        // ============================================================
        // PROPRIÉTÉS DE BASE
        // ============================================================

        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Subtitle { get; set; }

        public string Description { get; set; } = string.Empty;

        // ============================================================
        // DATES
        // ============================================================

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime RegistrationDeadline { get; set; }

        // ============================================================
        // LIEU
        // ============================================================

        public string Location { get; set; } = string.Empty;

        public string? LocationMapUrl { get; set; }

        // ============================================================
        // IMAGES
        // ============================================================

        public string? ImageUrl { get; set; }

        public string? BannerUrl { get; set; }

        // ============================================================
        // CAPACITÉ ET STATUTS
        // ============================================================

        public int MaxParticipants { get; set; } = 100;

        public EventStatus Status { get; set; } = EventStatus.Draft;

        public EventType Type { get; set; } = EventType.Academic;

        // Pour affichage (Octobre, Février, Septembre, etc.)
        public string? Month { get; set; }

        // ============================================================
        // CLÉS ÉTRANGÈRES
        // ============================================================

        public int DepartmentId { get; set; }

        public int? ClubId { get; set; }

        public string CreatedById { get; set; } = string.Empty;

        // ============================================================
        // PROPRIÉTÉS DE NAVIGATION
        // ============================================================

        public virtual Department? Department { get; set; }

        public virtual Club? Club { get; set; }

        public virtual ApplicationUser? CreatedBy { get; set; }

        public virtual ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();

        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

        // ============================================================
        // TIMESTAMPS
        // ============================================================

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // ============================================================
        // PROPRIÉTÉS CALCULÉES
        // ============================================================

        /// <summary>
        /// Nombre de participants confirmés à l'événement
        /// </summary>
        public int CurrentParticipants => Registrations?.Count(r => r.Status == RegistrationStatus.Confirmed) ?? 0;

        /// <summary>
        /// Vérifie si l'événement est complet
        /// </summary>
        public bool IsFull => CurrentParticipants >= MaxParticipants;

        /// <summary>
        /// Vérifie si l'événement est à venir
        /// </summary>
        public bool IsUpcoming => StartDate > DateTime.UtcNow;

        /// <summary>
        /// Vérifie si l'événement est en cours
        /// </summary>
        public bool IsOngoing => StartDate <= DateTime.UtcNow && EndDate >= DateTime.UtcNow;

        /// <summary>
        /// Vérifie si l'événement est passé
        /// </summary>
        public bool IsPast => EndDate < DateTime.UtcNow;

        /// <summary>
        /// Pourcentage de remplissage (0-100)
        /// </summary>
        public int FillPercentage => MaxParticipants > 0 ? (CurrentParticipants * 100 / MaxParticipants) : 0;

        /// <summary>
        /// Nombre de places restantes
        /// </summary>
        public int RemainingSpots => MaxParticipants - CurrentParticipants;

        /// <summary>
        /// Vérifie si l'inscription est encore possible
        /// </summary>
        public bool CanRegister => !IsPast && !IsFull && DateTime.UtcNow <= RegistrationDeadline;
    }
}