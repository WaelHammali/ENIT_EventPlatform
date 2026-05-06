using Microsoft.EntityFrameworkCore;
using ENIT_EventPlatform.Data;
using ENIT_EventPlatform.Models;
using ENIT_EventPlatform.Enums;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// CONFIGURATION DE LA BASE DE DONNÉES
// ============================================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ============================================================
// CONFIGURATION IDENTITY COMPLÈTE
// ============================================================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // === PARAMÈTRES DE CONNEXION ===
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;

    // === PARAMÈTRES DE MOT DE PASSE (assouplis pour test) ===
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;

    // === PARAMÈTRES UTILISATEUR ===
    options.User.RequireUniqueEmail = true;
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

    // === VERROUILLAGE ===
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddDefaultUI();

// ============================================================
// SERVICES MVC ET RAZOR PAGES
// ============================================================
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// ============================================================
// CONFIGURATION DES COOKIES D'AUTHENTIFICATION
// ============================================================
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

var app = builder.Build();

// ============================================================
// PIPELINE HTTP
// ============================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();  // IMPORTANT: Doit être AVANT UseAuthorization
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();  // Nécessaire pour Identity

// ============================================================
// INITIALISATION DE LA BASE DE DONNÉES ET CRÉATION DES COMPTES
// ============================================================
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // Appliquer les migrations automatiquement
    await context.Database.MigrateAsync();

    // === 1. CRÉER LES 5 DÉPARTEMENTS ===
    if (!context.Departments.Any())
    {
        var departments = new List<Department>
        {
            new() { Type = DepartmentType.CivilEngineering, Name = "Génie Civil", Code = "GC", Description = "Conception, construction et réhabilitation des infrastructures et ouvrages d'art.", IconClass = "fas fa-hard-hat", CreatedAt = DateTime.UtcNow },
            new() { Type = DepartmentType.ElectricalEngineering, Name = "Génie Électrique", Code = "GE", Description = "Systèmes électriques, automatismes, électronique et énergies renouvelables.", IconClass = "fas fa-bolt", CreatedAt = DateTime.UtcNow },
            new() { Type = DepartmentType.IndustrialEngineering, Name = "Génie Industriel", Code = "GI", Description = "Optimisation des systèmes complexes, logistique et gestion de production.", IconClass = "fas fa-industry", CreatedAt = DateTime.UtcNow },
            new() { Type = DepartmentType.MechanicalEngineering, Name = "Génie Mécanique", Code = "GM", Description = "Conception mécanique, matériaux, thermodynamique et procédés de fabrication.", IconClass = "fas fa-cogs", CreatedAt = DateTime.UtcNow },
            new() { Type = DepartmentType.InformationTechnology, Name = "Technologies de l'information", Code = "IT", Description = "Informatique, télécommunications, réseaux et développement logiciel.", IconClass = "fas fa-laptop-code", CreatedAt = DateTime.UtcNow }
        };

        await context.Departments.AddRangeAsync(departments);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ 5 départements créés");
    }

    // === 2. CRÉER LES RÔLES ===
    string[] roles = { "SuperAdmin", "DepartmentAdmin", "Student" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
            Console.WriteLine($"✅ Rôle {role} créé");
        }
    }

    // === 3. CRÉER LE SUPER ADMIN ===
    var superAdminEmail = "admin@enit.tn";
    var superAdmin = await userManager.FindByEmailAsync(superAdminEmail);

    if (superAdmin == null)
    {
        var firstDepartment = await context.Departments.FirstOrDefaultAsync();
        superAdmin = new ApplicationUser
        {
            UserName = "superadmin",
            Email = superAdminEmail,
            FirstName = "Super",
            LastName = "Admin",
            DepartmentId = firstDepartment?.Id ?? 1,
            IsDepartmentAdmin = true,
            EmailConfirmed = true,
            StudentId = "ADMIN001",
            EnrollmentDate = new DateTime(2020, 9, 1),
            CreatedAt = DateTime.UtcNow,
            UsernameChangeLimit = 10
        };

        var result = await userManager.CreateAsync(superAdmin, "Admin@123456");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
            await userManager.AddToRoleAsync(superAdmin, "DepartmentAdmin");
            Console.WriteLine("✅ Super Admin créé (admin@enit.tn / Admin@123456)");
        }
        else
        {
            Console.WriteLine("❌ Erreur création Super Admin:");
            foreach (var error in result.Errors)
            {
                Console.WriteLine($"   - {error.Description}");
            }
        }
    }
    else
    {
        Console.WriteLine("✅ Super Admin existe déjà");
    }

    // === 4. CRÉER DES ÉVÉNEMENTS DE DÉMO ===
    if (!context.Events.Any())
    {
        var itDept = await context.Departments.FirstOrDefaultAsync(d => d.Code == "IT");
        var gcDept = await context.Departments.FirstOrDefaultAsync(d => d.Code == "GC");
        var superAdminUser = await userManager.FindByEmailAsync("admin@enit.tn");

        var events = new List<Event>
        {
            new()
            {
                Title = "CROSS ENIT",
                Subtitle = "L'événement sportif incontournable",
                Description = "L'événement sportif incontournable rassemblant les étudiants autour de courses et d'activités physiques collectives.",
                StartDate = new DateTime(DateTime.UtcNow.Year, 10, 15, 9, 0, 0),
                EndDate = new DateTime(DateTime.UtcNow.Year, 10, 16, 17, 0, 0),
                RegistrationDeadline = new DateTime(DateTime.UtcNow.Year, 10, 10, 23, 59, 0),
                Location = "Stade ENIT",
                Month = "OCTOBRE",
                Type = EventType.Sports,
                Status = EventStatus.Published,
                DepartmentId = itDept?.Id ?? 1,
                MaxParticipants = 500,
                CreatedById = superAdminUser?.Id ?? "",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Title = "Octobre Rose",
                Subtitle = "Campagne de sensibilisation",
                Description = "Campagne de sensibilisation au cancer du sein organisée au sein de l'école avec diverses activités de soutien.",
                StartDate = new DateTime(DateTime.UtcNow.Year, 10, 1, 10, 0, 0),
                EndDate = new DateTime(DateTime.UtcNow.Year, 10, 31, 16, 0, 0),
                RegistrationDeadline = new DateTime(DateTime.UtcNow.Year, 9, 25, 23, 59, 0),
                Location = "Hall principal",
                Month = "OCTOBRE",
                Type = EventType.Awareness,
                Status = EventStatus.Published,
                DepartmentId = gcDept?.Id ?? 2,
                MaxParticipants = 200,
                CreatedById = superAdminUser?.Id ?? "",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Title = "Forum ENIT Entreprise",
                Subtitle = "Le pont entre nos futurs ingénieurs et le monde professionnel",
                Description = "Rencontres, entretiens et opportunités professionnelles. Venez rencontrer les plus grandes entreprises tunisiennes et internationales.",
                StartDate = new DateTime(DateTime.UtcNow.Year, 2, 20, 9, 0, 0),
                EndDate = new DateTime(DateTime.UtcNow.Year, 2, 22, 18, 0, 0),
                RegistrationDeadline = new DateTime(DateTime.UtcNow.Year, 2, 15, 23, 59, 0),
                Location = "Campus ENIT",
                Month = "FÉVRIER",
                Type = EventType.Professional,
                Status = EventStatus.Published,
                DepartmentId = itDept?.Id ?? 1,
                MaxParticipants = 1000,
                CreatedById = superAdminUser?.Id ?? "",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Title = "Forum d'Orientation",
                Subtitle = "Accompagnement des nouveaux étudiants",
                Description = "Accompagnement des nouveaux étudiants dans le choix de leur spécialité et département académique.",
                StartDate = new DateTime(DateTime.UtcNow.Year, 9, 5, 10, 0, 0),
                EndDate = new DateTime(DateTime.UtcNow.Year, 9, 7, 16, 0, 0),
                RegistrationDeadline = new DateTime(DateTime.UtcNow.Year, 9, 1, 23, 59, 0),
                Location = "Amphithéâtres",
                Month = "SEPTEMBRE",
                Type = EventType.Orientation,
                Status = EventStatus.Published,
                DepartmentId = itDept?.Id ?? 1,
                MaxParticipants = 800,
                CreatedById = superAdminUser?.Id ?? "",
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Events.AddRangeAsync(events);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ Événements de démo créés");
    }

    // === 5. CRÉER DES CLUBS DE DÉMO ===
    if (!context.Clubs.Any())
    {
        var clubs = new List<Club>
        {
            new() { Name = "Club AEROSPACE", Category = "TECH", Description = "Conception et aéronautique." },
            new() { Name = "Club ROBOTIQUE ENIT", Category = "TECH", Description = "Robotique et nouvelles technologies." },
            new() { Name = "Club ENIT.net", Category = "TECH", Description = "Technologies Microsoft." },
            new() { Name = "Club G²FOSS", Category = "TECH", Description = "Logiciels libres et open source." },
            new() { Name = "FabLab ENIT", Category = "TECH", Description = "Culture DIY et fabrication numérique." },
            new() { Name = "IEEE ENIT SB", Category = "PROFESSIONNEL", Description = "Branche étudiante IEEE." },
            new() { Name = "Enactus ENIT", Category = "PROFESSIONNEL", Description = "Entrepreneuriat social." },
            new() { Name = "Junior ENIT", Category = "PROFESSIONNEL", Description = "Junior-Entreprise." },
            new() { Name = "Club GE", Category = "PROFESSIONNEL", Description = "Étudiants en génie électrique." },
            new() { Name = "Club GC", Category = "DÉPARTEMENTAL", Description = "Étudiants en génie civil." }
        };

        await context.Clubs.AddRangeAsync(clubs);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ Clubs de démo créés");
    }
}

app.Run();