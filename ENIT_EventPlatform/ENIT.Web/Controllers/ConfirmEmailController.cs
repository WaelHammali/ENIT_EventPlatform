using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ENIT_EventPlatform.Models;

namespace ENIT_EventPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfirmEmailController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ConfirmEmailController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("confirm-all")]
        public async Task<IActionResult> ConfirmAllEmails()
        {
            var users = _userManager.Users.ToList();
            var results = new List<string>();

            foreach (var user in users)
            {
                if (!user.EmailConfirmed)
                {
                    var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    var result = await _userManager.ConfirmEmailAsync(user, token);
                    results.Add($"{user.Email}: {(result.Succeeded ? "✅ Confirmé" : "❌ Erreur")}");
                }
                else
                {
                    results.Add($"{user.Email}: ✅ Déjà confirmé");
                }
            }

            return Ok(new { message = "Traitement terminé", results });
        }

        [HttpGet("confirm-user")]
        public async Task<IActionResult> ConfirmUserByEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return NotFound($"Utilisateur {email} non trouvé");
            }

            if (user.EmailConfirmed)
            {
                return Ok($"L'email {email} est déjà confirmé");
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded)
            {
                return Ok($"✅ Email {email} confirmé avec succès!");
            }

            return BadRequest($"❌ Erreur: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        [HttpGet("check-status")]
        public async Task<IActionResult> CheckEmailStatus(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return NotFound($"Utilisateur {email} non trouvé");
            }

            return Ok(new
            {
                email = user.Email,
                emailConfirmed = user.EmailConfirmed,
                userName = user.UserName
            });
        }
    }
}