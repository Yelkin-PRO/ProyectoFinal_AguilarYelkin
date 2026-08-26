using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.CodeAnalysis.Scripting;
using Newtonsoft.Json.Linq;

namespace ProyectoFinal_AguilarYelkin.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public LoginModel(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public bool RememberMe { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                ModelState.AddModelError(
                    "Email",
                    "Debe ingresar el correo electronico.");

                return Page();
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError(
                    "Password",
                    "Debe ingresar la contraseña.");

                return Page();
            }

            var usuario = await _userManager.FindByEmailAsync(Email);

            if (usuario == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "El correo electronico o la contraseña son incorrectos.");

                return Page();
            }

            var resultado = await _signInManager.PasswordSignInAsync(
                usuario.UserName!,
                Password,
                RememberMe,
                lockoutOnFailure: false);

            if (resultado.Succeeded)
            {
                return RedirectToPage("/Index");
            }

            ModelState.AddModelError(
                string.Empty,
                "El correo electronico o la contraseña son incorrectos.");

            return Page();
        }
    }
}