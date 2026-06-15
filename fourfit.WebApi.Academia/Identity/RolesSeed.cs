using fourfit.Domain.Entities.Account;
using Microsoft.AspNetCore.Identity;

namespace fourfit.WebApi.Academia.Identity
{
    public static class RolesSeed
    {
        private static readonly string[] RolesPadrao =
        [
            "ADMIN_SISTEMA",
            "ADMINISTRADOR_ACADEMIA",
            "ADMINISTRADOR_EMPRESA",
            "ADMIN_EMPRESA",
            "GERENTE",
            "FUNCIONARIO",
            "CLIENTE_ACADEMIA",
            "ALUNO",
            "VISITANTE",
            "Admin"
        ];

        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var roleName in RolesPadrao)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                {
                    continue;
                }

                await roleManager.CreateAsync(new Roles
                {
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant()
                });
            }
        }
    }
}
