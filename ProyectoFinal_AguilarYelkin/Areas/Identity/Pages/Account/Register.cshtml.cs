using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProyectoFinal_AguilarYelkin.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public RegisterModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validar correo
            if (string.IsNullOrWhiteSpace(Email))
            {
                ModelState.AddModelError(
                    "Email",
                    "Debe ingresar el correo electronico.");

                return Page();
            }

            // Validar contraseña
            if (string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError(
                    "Password",
                    "Debe ingresar una contraseña.");

                return Page();
            }

            // Confirmar contraseña
            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError(
                    "ConfirmPassword",
                    "Las contraseñas no coinciden.");

                return Page();
            }

            // Verificar si el correo ya existe
            var usuarioExistente =
                await _userManager.FindByEmailAsync(Email);

            if (usuarioExistente != null)
            {
                ModelState.AddModelError(
                    "Email",
                    "Ya existe una cuenta con ese correo electronico.");

                return Page();
            }

            // Crear usuario
            var user = new IdentityUser
            {
                UserName = Email,
                Email = Email,
                EmailConfirmed = true
            };

            var resultado = await _userManager.CreateAsync(
                user,
                Password);

            // Si se creo correctamente
            if (resultado.Succeeded)
            {
                // Asignar automaticamente el rol Estudiante
                var resultadoRol = await _userManager.AddToRoleAsync(
                    user,
                    "Estudiante");

                // Verificar que el rol se haya asignado correctamente
                if (!resultadoRol.Succeeded)
                {
                    foreach (var error in resultadoRol.Errors)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            error.Description);
                    }

                    return Page();
                }

                return RedirectToPage(
                    "/Account/Login",
                    new
                    {
                        area = "Identity"
                    });
            }

            // Mostrar errores de Identity
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return Page();
        }
    }
}