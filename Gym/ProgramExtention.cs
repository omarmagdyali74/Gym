using Gym.DataSeeding;
using Gym.Entity;
using Gym.Entity.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Gym
{
    public static class ProgramExtention
    {
        public static async Task<WebApplication> MigrationAndSeedData(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymContext>();
            if(dbcontext.Database.GetPendingMigrations().Any())
            {
                await dbcontext.Database.MigrateAsync();
            }
            var folderpath = Path.Combine(app.Environment.ContentRootPath, "wwwroot","Files");
           await GymDataSeeding.SeedingAsync(dbcontext, folderpath);

            var userManger = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var RoleManger = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            await IdentitySeeding.IdentitySeedAsync(userManger, RoleManger);
            return app;
        }
    }
}
