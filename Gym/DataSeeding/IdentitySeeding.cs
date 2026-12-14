using Gym.Entity.Identity;
using Microsoft.AspNetCore.Identity;

namespace Gym.DataSeeding
{
    public class IdentitySeeding
    {
        public static async Task IdentitySeedAsync(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            if(!roleManager.Roles.Any())
            {
              await  roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
              await  roleManager.CreateAsync(new IdentityRole("Admin"));

            }
            if (!userManager.Users.Any())
            {
                var SuperAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "om6758391@gmail.com",
                    PhoneNumber= "01117944670"

                };

                var result = await userManager.CreateAsync(SuperAdmin, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(SuperAdmin, "SuperAdmin");
               
                     var Admin =  new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName= "Desk",
                    UserName= "FrontDesk",
                    Email= "desk@gym.com",
                    PhoneNumber= "01100000000"

                };
                var result2 = await userManager.CreateAsync(Admin, "P@ssw0rd");
                if (result2.Succeeded) await userManager.AddToRoleAsync(Admin ,"Admin");
            }
        }
    }
}
