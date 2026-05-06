using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ENIT_EventPlatform.Models;
using ENIT_EventPlatform.Data;
using ENIT_EventPlatform.Enums;

namespace ENIT_EventPlatform.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SuperAdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ============================================================
        // DASHBOARD SUPER ADMIN - AVEC LES INSCRIPTIONS
        // ============================================================
        public async Task<IActionResult> Dashboard()
        {
            // CHARGER LES ÉVÉNEMENTS AVEC LEURS INSCRIPTIONS
            var events = await _context.Events
                .Include(e => e.Department)
                .Include(e => e.Registrations)  // ← TRÈS IMPORTANT: Charge les inscriptions
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            var departments = await _context.Departments.ToListAsync();

            // Calculer le nombre total de participants pour les statistiques
            var totalParticipants = events.Sum(e => e.Registrations?.Count(r => r.Status == RegistrationStatus.Confirmed) ?? 0);

            ViewBag.Departments = departments;
            ViewBag.TotalParticipants = totalParticipants;

            return View(events);
        }

        // ============================================================
        // MÉTHODE POUR RAFRAÎCHIR LES DONNÉES (optionnelle)
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> RefreshParticipants()
        {
            // Forcer le rafraîchissement du cache (optionnel)
            return RedirectToAction(nameof(Dashboard));
        }

        // ============================================================
        // CRÉER UN ÉVÉNEMENT
        // ============================================================
        public async Task<IActionResult> CreateEvent()
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEvent(Event eventItem, int selectedDepartmentId)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);

                eventItem.DepartmentId = selectedDepartmentId;
                eventItem.CreatedById = user!.Id;
                eventItem.CreatedAt = DateTime.UtcNow;
                eventItem.Status = EventStatus.Published;

                _context.Events.Add(eventItem);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Événement créé avec succès !";
                return RedirectToAction(nameof(Dashboard));
            }

            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View(eventItem);
        }

        // ============================================================
        // MODIFIER UN ÉVÉNEMENT
        // ============================================================
        public async Task<IActionResult> EditEvent(int id)
        {
            var eventItem = await _context.Events
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View(eventItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEvent(int id, Event updatedEvent, int selectedDepartmentId)
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                eventItem.Title = updatedEvent.Title;
                eventItem.Subtitle = updatedEvent.Subtitle;
                eventItem.Description = updatedEvent.Description;
                eventItem.StartDate = updatedEvent.StartDate;
                eventItem.EndDate = updatedEvent.EndDate;
                eventItem.RegistrationDeadline = updatedEvent.RegistrationDeadline;
                eventItem.Location = updatedEvent.Location;
                eventItem.MaxParticipants = updatedEvent.MaxParticipants;
                eventItem.Type = updatedEvent.Type;
                eventItem.Month = updatedEvent.Month;
                eventItem.DepartmentId = selectedDepartmentId;
                eventItem.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Événement modifié avec succès !";
                return RedirectToAction(nameof(Dashboard));
            }

            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View(updatedEvent);
        }

        // ============================================================
        // SUPPRIMER UN ÉVÉNEMENT
        // ============================================================
        [HttpPost]
        public async Task<JsonResult> DeleteEvent(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem != null)
            {
                _context.Events.Remove(eventItem);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Événement non trouvé" });
        }

        // ============================================================
        // VOIR LES INSCRIPTIONS D'UN ÉVÉNEMENT
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> EventRegistrations(int id)
        {
            var eventItem = await _context.Events
                .Include(e => e.Department)
                .Include(e => e.Registrations)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            return View(eventItem);
        }

        // ============================================================
        // GESTION DES DÉPARTEMENTS
        // ============================================================
        public async Task<IActionResult> Departments()
        {
            var departments = await _context.Departments.ToListAsync();
            return View(departments);
        }

        // ============================================================
        // GESTION DES UTILISATEURS
        // ============================================================
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users
                .Include(u => u.Department)
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        public async Task<JsonResult> ToggleDepartmentAdmin(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Json(new { success = false });
            }

            user.IsDepartmentAdmin = !user.IsDepartmentAdmin;
            await _userManager.UpdateAsync(user);

            if (user.IsDepartmentAdmin)
            {
                await _userManager.AddToRoleAsync(user, "DepartmentAdmin");
            }
            else
            {
                await _userManager.RemoveFromRoleAsync(user, "DepartmentAdmin");
            }

            return Json(new { success = true, isAdmin = user.IsDepartmentAdmin });
        }
    }
}