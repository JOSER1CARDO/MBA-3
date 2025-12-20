using Microsoft.AspNetCore.Identity;
using Tech.Auth.Domain.Entities;

namespace Tech.Api.Configuration
{
    public static class IdentitySeedExtensions
    {
        public static async Task SeedRolesAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            string[] roles = { "Administrador", "Aluno" };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var role = new ApplicationRole
                    {
                        Id = Guid.NewGuid(), // necessário porque a chave é Guid
                        Name = roleName,
                        NormalizedName = roleName.ToUpper()
                    };
                    await roleManager.CreateAsync(role);
                }
            }
        }
    }
}
