using ENIT_EventPlatform.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ENIT_EventPlatform.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ReturnUrl { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string? returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (ModelState.IsValid)
            {
                _logger.LogInformation($"Tentative de connexion pour: {Input.Email}");

                // Chercher l'utilisateur par email
                var user = await _userManager.FindByEmailAsync(Input.Email);

                if (user == null)
                {
                    _logger.LogWarning($"Utilisateur non trouvé: {Input.Email}");
                    ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
                    return Page();
                }

                _logger.LogInformation($"Utilisateur trouvé: {user.UserName}, EmailConfirmed: {user.EmailConfirmed}");

                // Vérifier si l'email est confirmé
                if (!user.EmailConfirmed)
                {
                    _logger.LogWarning($"Email non confirmé: {Input.Email}");
                    ModelState.AddModelError(string.Empty, "Veuillez confirmer votre email avant de vous connecter.");
                    return Page();
                }

                // Tenter la connexion
                var result = await _signInManager.PasswordSignInAsync(
                    user.UserName,
                    Input.Password,
                    Input.RememberMe,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"Connexion réussie: {Input.Email}");
                    return LocalRedirect(returnUrl);
                }

                if (result.IsLockedOut)
                {
                    _logger.LogWarning($"Compte verrouillé: {Input.Email}");
                    ModelState.AddModelError(string.Empty, "Compte verrouillé. Veuillez réessayer plus tard.");
                    return Page();
                }

                _logger.LogWarning($"Mot de passe incorrect pour: {Input.Email}");
                ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
            }

            return Page();
        }
    }
}