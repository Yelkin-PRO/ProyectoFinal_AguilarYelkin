using Microsoft.AspNetCore.Identity;

namespace ProyectoFinal_AguilarYelkin.Data
{
    public static class SeedData
    {
        public static async Task InicializarAsync(
            IServiceProvider serviceProvider)
        {
            var roleManager =
                serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles =
            {
                "Administrador",
                "Estudiante",
                "Docente"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole(role));
                }
            }

            string correoAdministrador = "admin@universidad.com";

            var usuarioAdministrador =
                await userManager.FindByEmailAsync(
                    correoAdministrador);

            if (usuarioAdministrador != null)
            {
                if (!await userManager.IsInRoleAsync(
                    usuarioAdministrador,
                    "Administrador"))
                {
                    await userManager.AddToRoleAsync(
                        usuarioAdministrador,
                        "Administrador");
                }
            }
        }
    }
}