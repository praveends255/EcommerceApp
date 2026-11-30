using Microsoft.AspNetCore.Identity;
using EcommerceApp.Models.Users;

namespace EcommerceApp.Services
{
    public class DatabaseInit_Role
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, 
            UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {

            bool exists = await roleManager.RoleExistsAsync("admin");
            if(!exists)
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole("admin"));

                if(!roleResult.Succeeded)
                {
                    foreach(var error in roleResult.Errors)
                    {
                        throw new InvalidOperationException(error.Description);
                    }
                }
            }

            exists = await roleManager.RoleExistsAsync("seller");
            if(!exists)
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole("seller"));
                if (!roleResult.Succeeded)
                {
                    foreach (var error in roleResult.Errors)
                    {
                        throw new InvalidOperationException(error.Description);
                    }
                }

            }

            exists = await roleManager.RoleExistsAsync("client");

            if(!exists)
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole("client"));

                if (!roleResult.Succeeded)
                {
                    foreach (var error in roleResult.Errors)
                    {
                        throw new InvalidOperationException(error.Description);
                    }
                }
            }

            var adminUser = await userManager.FindByEmailAsync("praveenraghuvanshi1999@gmail.com");

            if(adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    FullName = "Praveen Raghuvanshi",
                    Email = "praveenraghuvanshi1999@gmail.com",
                    UserName = "praveenraghuvanshi1999@gmail.com",
                    Address = "Noida UP (India)",
                    City = "Noida"
                };
                var adminPassword = configuration["AdminSeed:Password"];

                if(string.IsNullOrWhiteSpace(adminPassword))
                {
                    throw new InvalidOperationException("Admin password is not configured.");
                }

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if(!result.Succeeded)
                {
                    foreach(var error in result.Errors)
                    {
                        throw new InvalidOperationException(error.Description);
                    }
                }
            }

            if(!await userManager.IsInRoleAsync(adminUser, "admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(adminUser, "admin");
                if (!roleResult.Succeeded)
                {
                    foreach (var error in roleResult.Errors)
                    {
                        throw new InvalidOperationException(error.Description);
                    }
                }

            }
        }

    }
}
