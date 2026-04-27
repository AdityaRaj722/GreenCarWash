using Microsoft.AspNetCore.Identity;
using GreenCarWash.Common.Constants;
using GreenCarWash.Models.Entities;
 
namespace GreenCarWash.Infrastructure.Identity
{
    public class IdentitySeeder
    {
        public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync(Roles.Admin))
                await roleManager.CreateAsync(new IdentityRole(Roles.Admin));
 
            if (!await roleManager.RoleExistsAsync(Roles.Customer))
                await roleManager.CreateAsync(new IdentityRole(Roles.Customer));
 
            if (!await roleManager.RoleExistsAsync(Roles.Washer))
                await roleManager.CreateAsync(new IdentityRole(Roles.Washer));
        }
 
        public static async Task SeedAdmin(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "admin@greencarwash.com";
            var adminPassword = "Admin@123";
 
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin != null)
            {
                if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
                    await userManager.AddToRoleAsync(admin, Roles.Admin);
                return;
            }
 
            var adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                Name = "Admin",
                RoleType = Roles.Admin
            };
 
            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (!result.Succeeded)
                throw new Exception("Unable to seed admin user: " + string.Join(", ", result.Errors.Select(e => e.Description)));
 
            await userManager.AddToRoleAsync(adminUser, Roles.Admin);
        }
    }
}   