using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ENIT_EventPlatform.Models;
using ENIT_EventPlatform.Data;
using ENIT_EventPlatform.Enums;
using ENIT_EventPlatform.ViewModels;

namespace ENIT_EventPlatform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<HomeController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // Page d'accueil - affiche l'interface comme dans vos screenshots
        public async Task<IActionResult> Index()
        {
            // Charger tous les événements publiés depuis la base
            var events = await _context.Events
                .Include(e => e.Department)
                .Where(e => e.Status == Enums.EventStatus.Published)
                .OrderBy(e => e.StartDate)
                .Take(8)  // Limiter à 8 événements
                .ToListAsync();

            // Charger les clubs
            var clubs = await _context.Clubs
                .Take(12)
                .ToListAsync();

            // Charger les départements
            var departments = await _context.Departments.ToListAsync();

            ViewBag.Events = events;
            ViewBag.Clubs = clubs;
            ViewBag.Departments = departments;

            return View();
        }

        // Page Dashboard après connexion
        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Activités du département de l'utilisateur
            var myDepartmentEvents = await _context.Events
                .Include(e => e.Department)
                .Where(e => e.DepartmentId == user.DepartmentId && e.Status == EventStatus.Published)
                .OrderByDescending(e => e.StartDate)
                .Take(10)
                .ToListAsync();

            // Activités des autres départements
            var otherEvents = await _context.Events
                .Include(e => e.Department)
                .Where(e => e.DepartmentId != user.DepartmentId && e.Status == EventStatus.Published)
                .OrderByDescending(e => e.StartDate)
                .Take(10)
                .ToListAsync();

            // Mes inscriptions
            var myRegistrations = await _context.EventRegistrations
                .Include(r => r.Event)
                    .ThenInclude(e => e.Department)
                .Where(r => r.UserId == user.Id)
                .ToListAsync();

            ViewBag.UserDepartment = await _context.Departments.FindAsync(user.DepartmentId);
            ViewBag.IsDepartmentAdmin = user.IsDepartmentAdmin;

            var model = new DashboardViewModel
            {
                MyDepartmentEvents = myDepartmentEvents,
                OtherDepartmentsEvents = otherEvents,
                MyRegistrations = myRegistrations
            };

            return View(model);
        }

        // Détail d'un événement
        [Authorize]
        public async Task<IActionResult> EventDetails(int id)
        {
            var eventItem = await _context.Events
                .Include(e => e.Department)
                .Include(e => e.CreatedBy)
                .Include(e => e.Registrations)
                    .ThenInclude(r => r.User)
                .Include(e => e.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventItem == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            var canParticipate = currentUser?.DepartmentId == eventItem.DepartmentId;
            var isRegistered = await _context.EventRegistrations
                .AnyAsync(r => r.EventId == id && r.UserId == currentUser!.Id);

            ViewBag.CanParticipate = canParticipate;
            ViewBag.IsRegistered = isRegistered;
            ViewBag.CurrentUserId = currentUser?.Id;
            ViewBag.IsDepartmentAdmin = currentUser?.IsDepartmentAdmin ?? false;

            return View(eventItem);
        }

        // Inscription à un événement
        // Vérifiez que la méthode Register est correcte
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);

            // Vérifier que l'utilisateur est du même département
            if (currentUser?.DepartmentId != eventItem.DepartmentId)
            {
                TempData["Error"] = "Vous ne pouvez participer qu'aux événements de votre département.";
                return RedirectToAction(nameof(EventDetails), new { id });
            }

            // Vérifier si déjà inscrit
            var existingRegistration = await _context.EventRegistrations
                .FirstOrDefaultAsync(r => r.EventId == id && r.UserId == currentUser!.Id);

            if (existingRegistration != null)
            {
                TempData["Warning"] = "Vous êtes déjà inscrit.";
                return RedirectToAction(nameof(EventDetails), new { id });
            }

            // Compter les participants confirmés
            var currentCount = await _context.EventRegistrations
                .CountAsync(r => r.EventId == id && r.Status == RegistrationStatus.Confirmed);

            // Créer l'inscription AVEC LE BON STATUT
            var registration = new EventRegistration
            {
                EventId = id,
                UserId = currentUser!.Id,
                Status = currentCount < eventItem.MaxParticipants
                    ? RegistrationStatus.Confirmed
                    : RegistrationStatus.Waitlisted,
                RegisteredAt = DateTime.UtcNow
            };

            _context.EventRegistrations.Add(registration);
            await _context.SaveChangesAsync();

            TempData["Success"] = registration.Status == RegistrationStatus.Confirmed
                ? "Inscription confirmée !"
                : "Vous êtes sur liste d'attente.";

            return RedirectToAction(nameof(EventDetails), new { id });
        }

        // Découvrir tous les événements
        [Authorize]
        public async Task<IActionResult> Discover()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var events = await _context.Events
                .Include(e => e.Department)
                .Where(e => e.Status == EventStatus.Published)
                .OrderByDescending(e => e.StartDate)
                .ToListAsync();

            return View(events);
        }

        // Départements (page publique)
        public async Task<IActionResult> Departments()
        {
            var departments = await _context.Departments.ToListAsync();
            return View(departments);
        }

        // Clubs (page publique)
        public async Task<IActionResult> Clubs()
        {
            var clubs = await _context.Clubs
                .Include(c => c.Department)
                .ToListAsync();
            return View(clubs);
        }

        // Événements (page publique)
        public async Task<IActionResult> Events()
        {
            var events = await _context.Events
                .Include(e => e.Department)
                .Where(e => e.Status == EventStatus.Published)
                .OrderByDescending(e => e.StartDate)
                .ToListAsync();
            return View(events);
        }
    }

  
}