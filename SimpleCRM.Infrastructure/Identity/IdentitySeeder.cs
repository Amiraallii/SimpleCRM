
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SimpleCRM.Application.Common;
using SimpleCRM.Infrastructure.Persistence.Entities;

namespace SimpleCRM.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        // Seed only in Development
        if (!environment.IsDevelopment())
            return;

        var logger = serviceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("IdentitySeeder");

        var userManager = serviceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var roleManager = serviceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        // Create roles
        var roles = new[]
        {
            AppRoles.Admin,
            AppRoles.Employee
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create role {role}: " +
                        string.Join(", ",
                            result.Errors.Select(x => x.Description)));
                }
            }
        }

        // Read initial admin credentials from configuration
        var username = configuration["SeedAdmin:UserName"];
        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "Initial admin was not created. " +
                "Configure SeedAdmin credentials using User Secrets.");

            return;
        }

        var admin = await userManager.FindByNameAsync(username);

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = username,
                Email = email,
                FullName = "System Administrator",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(
                admin,
                password);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not create initial admin: " +
                    string.Join(", ",
                        createResult.Errors.Select(x => x.Description)));
            }

            logger.LogInformation(
                "Initial administrator account created.");
        }

        // Ensure the admin role is assigned
        if (!await userManager.IsInRoleAsync(
                admin, AppRoles.Admin))
        {
            var roleResult = await userManager.AddToRoleAsync(
                admin, AppRoles.Admin);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not assign Admin role: " +
                    string.Join(", ",
                        roleResult.Errors.Select(x => x.Description)));
            }
        }
    }
}
