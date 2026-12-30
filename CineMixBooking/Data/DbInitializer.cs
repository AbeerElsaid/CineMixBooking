using CineMixBooking.Models;
using CineMixBooking.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace CineMixBooking.Data;

public static class DbInitializer
{
    public static async Task SeedRolesAndSuperAdminAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();

        // 1. Seed all 5 roles in hierarchy order if they don't exist yet
        string[] roles =
        {
            SD.SuperAdminRole,
            SD.AdminRole,
            SD.SupervisorRole,
            SD.EmployeeRole,
            SD.CustomerRole
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Read SuperAdmin credentials from User Secrets / Configuration (never hardcoded)
        var superAdminEmail = configuration["SuperAdmin:Email"];
        var superAdminPassword = configuration["SuperAdmin:Password"];

        if (string.IsNullOrWhiteSpace(superAdminEmail) || string.IsNullOrWhiteSpace(superAdminPassword))
        {
            return; // Skip seeding if secrets are not configured on this machine
        }

        var existingSuperAdmin = await userManager.FindByEmailAsync(superAdminEmail);

        if (existingSuperAdmin == null)
        {
            var superAdmin = new ApplicationUser
            {
                UserName = superAdminEmail,
                Email = superAdminEmail,
                FirstName = "Abeer",
                LastName = "ElSayed",
                EmailConfirmed = true, // Ready to log in immediately
                LockoutEnabled = false, // Protect SuperAdmin from being locked out
                IsOwner = true // Mark as the primary owner for protection
            };

            var result = await userManager.CreateAsync(superAdmin, superAdminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(superAdmin, SD.SuperAdminRole);
            }
        }
    }
}