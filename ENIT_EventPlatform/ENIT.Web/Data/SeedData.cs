using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ENIT_EventPlatform.Models;
using ENIT_EventPlatform.Enums;

namespace ENIT_EventPlatform.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Appliquer les migrations
            await context.Database.MigrateAsync();

            // === 1. Créer les 5 départements (PAS de clés étrangères) ===
            if (!context.Departments.Any())
            {
                var departments = new List<Department>
        {
            new() { Type = DepartmentType.CivilEngineering, Name = "Génie Civil", Code = "GC", Description = "Conception, construction et réhabilitation des infrastructures et ouvrages d'art.", IconClass = "fas fa-hard-hat" },
            new() { Type = DepartmentType.ElectricalEngineering, Name = "Génie Électrique", Code = "GE", Description = "Systèmes électriques, automatismes, électronique et énergies renouvelables.", IconClass = "fas fa-bolt" },
            new() { Type = DepartmentType.IndustrialEngineering, Name = "Génie Industriel", Code = "GI", Description = "Optimisation des systèmes complexes, logistique et gestion de production.", IconClass = "fas fa-industry" },
            new() { Type = DepartmentType.MechanicalEngineering, Name = "Génie Mécanique", Code = "GM", Description = "Conception mécanique, matériaux, thermodynamique et procédés de fabrication.", IconClass = "fas fa-cogs" },
            new() { Type = DepartmentType.InformationTechnology, Name = "Technologies de l'information", Code = "IT", Description = "Informatique, télécommunications, réseaux et développement logiciel.", IconClass = "fas fa-laptop-code" }
        };

                await context.Departments.AddRangeAsync(departments);
                await context.SaveChangesAsync();
            }

            // === 2. Créer les rôles ===
            string[] roles = { "SuperAdmin", "DepartmentAdmin", "Student" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // === 3. Créer le Super Admin AVANT les événements ===
            var superAdminEmail = "admin@enit.tn";
            var superAdmin = await userManager.FindByEmailAsync(superAdminEmail);
            string superAdminId = "";

            if (superAdmin == null)
            {
                var defaultDept = await context.Departments.FirstOrDefaultAsync();
                superAdmin = new ApplicationUser
                {
                    UserName = "superadmin",
                    Email = superAdminEmail,
                    FirstName = "Super",
                    LastName = "Admin",
                    DepartmentId = defaultDept?.Id ?? 1,
                    IsDepartmentAdmin = true,
                    EmailConfirmed = true,
                    StudentId = "ADMIN001",
                    EnrollmentDate = new DateTime(2020, 9, 1)
                };
                await userManager.CreateAsync(superAdmin, "Admin@123456");
                await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                superAdminId = superAdmin.Id;
            }
            else
            {
                superAdminId = superAdmin.Id;
            }

            // === 4. Créer les clubs (pas de dépendance sur les événements) ===
            if (!context.Clubs.Any())
            {
                var deptIT = await context.Departments.FirstOrDefaultAsync(d => d.Code == "IT");
                var deptGC = await context.Departments.FirstOrDefaultAsync(d => d.Code == "GC");

                var clubs = new List<Club>
        {
            new() { Name = "Club AEROSPACE", Category = "TECH", Description = "Conception et aéronautique." },
            new() { Name = "Club ROBOTIQUE ENIT", Category = "TECH", Description = "Robotique et nouvelles technologies." },
            new() { Name = "Club ENIT.net", Category = "TECH", Description = "Technologies Microsoft." },
            new() { Name = "Club G²FOSS", Category = "TECH", Description = "Logiciels libres et open source." },
            new() { Name = "FabLab ENIT", Category = "TECH", Description = "Culture DIY et fabrication numérique." },
            new() { Name = "IEEE ENIT SB", Category = "PROFESSIONNEL", Description = "Branche étudiante IEEE" },
            new() { Name = "Enactus ENIT", Category = "PROFESSIONNEL", Description = "Entrepreneuriat social" },
            new() { Name = "Junior ENIT", Category = "PROFESSIONNEL", Description = "Junior-Entreprise" },
            new() { Name = "Club GE", Category = "PROFESSIONNEL", Description = "Étudiants en génie électrique" },
            new() { Name = "Club GC", Category = "DÉPARTEMENTAL", Description = "Étudiants en génie civil", DepartmentId = deptGC?.Id },
        };

                await context.Clubs.AddRangeAsync(clubs);
                await context.SaveChangesAsync();
            }

            // === 5. Créer les événements APRÈS avoir l'ID du Super Admin ===
            if (!context.Events.Any())
            {
                var deptIT = await context.Departments.FirstOrDefaultAsync(d => d.Code == "IT");
                var deptGC = await context.Departments.FirstOrDefaultAsync(d => d.Code == "GC");
                var deptGE = await context.Departments.FirstOrDefaultAsync(d => d.Code == "GE");

                var events = new List<Event>
        {
            new()
            {
                Title = "CROSS ENIT",
                Subtitle = "L'événement sportif incontournable",
                Description = "L'événement sportif incontournable rassemblant les étudiants autour de courses et d'activités physiques.",
                StartDate = new DateTime(DateTime.UtcNow.Year, 10, 15),
                EndDate = new DateTime(DateTime.UtcNow.Year, 10, 16),
                Location = "ENIT Campus",
                Month = "OCTOBRE",
                Type = EventType.Sports,
                Status = EventStatus.Published,
                DepartmentId = deptIT?.Id ?? 1,
                MaxParticipants = 500,
                CreatedById = superAdminId,  // ← Utiliser l'ID du Super Admin
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Title = "Octobre Rose",
                Subtitle = "Campagne de sensibilisation",
                Description = "Campagne de sensibilisation au cancer du sein organisée au sein de l'école.",
                StartDate = new DateTime(DateTime.UtcNow.Year, 10, 1),
                EndDate = new DateTime(DateTime.UtcNow.Year, 10, 31),
                Location = "ENIT Campus",
                Month = "OCTOBRE",
                Type = EventType.Awareness,
                Status = EventStatus.Published,
                DepartmentId = deptGC?.Id ?? 2,
                MaxParticipants = 200,
                CreatedById = superAdminId,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Title = "Forum ENIT Entreprise",
                Subtitle = "Le pont entre nos futurs ingénieurs et le monde professionnel",
                Description = "Rencontres, entretiens et opportunités professionnelles.",
                StartDate = new DateTime(DateTime.UtcNow.Year, 2, 20),
                EndDate = new DateTime(DateTime.UtcNow.Year, 2, 22),
                Location = "ENIT Campus",
                Month = "FÉVRIER",
                Type = EventType.Professional,
                Status = EventStatus.Published,
                DepartmentId = deptIT?.Id ?? 1,
                MaxParticipants = 1000,
                CreatedById = superAdminId,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Title = "Forum d'Orientation",
                Subtitle = "Accompagnement des nouveaux étudiants",
                Description = "Accompagnement des nouveaux étudiants dans le choix de leur spécialité.",
                StartDate = new DateTime(DateTime.UtcNow.Year, 9, 5),
                EndDate = new DateTime(DateTime.UtcNow.Year, 9, 7),
                Location = "ENIT Campus",
                Month = "SEPTEMBRE",
                Type = EventType.Orientation,
                Status = EventStatus.Published,
                DepartmentId = deptIT?.Id ?? 1,
                MaxParticipants = 800,
                CreatedById = superAdminId,
                CreatedAt = DateTime.UtcNow
            }
        };

                await context.Events.AddRangeAsync(events);
                await context.SaveChangesAsync();
            }
        }
    }
}