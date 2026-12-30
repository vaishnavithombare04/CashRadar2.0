using CashRadar.Models;
using CashRadar.Security;
using Microsoft.AspNetCore.Identity;

namespace CashRadar.Data
{
    /// <summary>
    /// Idempotently seeds Identity roles and the initial SysAdmin account from configuration/User Secrets.
    /// </summary>
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services,
            IConfiguration configuration,
            ILogger logger)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in AppRoles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!roleResult.Succeeded)
                    {
                        logger.LogError("Failed to create role {Role}: {Errors}",
                            role,
                            string.Join("; ", roleResult.Errors.Select(e => e.Description)));
                    }
                }
            }

            await SeedAdminAccountAsync(
                userManager,
                logger,
                email: configuration["Seed:SysAdmin:Email"],
                password: configuration["Seed:SysAdmin:Password"],
                fullName: configuration["Seed:SysAdmin:FullName"] ?? "System Administrator",
                role: AppRoles.SysAdmin,
                requiredWarning: "Seed:SysAdmin:Email or Seed:SysAdmin:Password is not configured in User Secrets. Skipping initial SysAdmin seeding.");

            var opsEnabled = configuration.GetValue<bool>("Seed:OpsAdmin:Enabled");
            if (opsEnabled)
            {
                await SeedAdminAccountAsync(
                    userManager,
                    logger,
                    email: configuration["Seed:OpsAdmin:Email"],
                    password: configuration["Seed:OpsAdmin:Password"],
                    fullName: configuration["Seed:OpsAdmin:FullName"] ?? "Operations Administrator",
                    role: AppRoles.OpsAdmin,
                    requiredWarning: "Seed:OpsAdmin:Enabled is true, but Seed:OpsAdmin:Email or Seed:OpsAdmin:Password is missing in User Secrets. Skipping OpsAdmin seeding.");
            }
        }

        private static async Task SeedAdminAccountAsync(
            UserManager<ApplicationUser> userManager,
            ILogger logger,
            string? email,
            string? password,
            string fullName,
            string role,
            string requiredWarning)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("{Warning}", requiredWarning);
                return;
            }

            var normalizedEmail = email.Trim();
            var existingUser = await userManager.FindByEmailAsync(normalizedEmail);
            if (existingUser is not null)
            {
                if (!await userManager.IsInRoleAsync(existingUser, role))
                {
                    var addRoleResult = await userManager.AddToRoleAsync(existingUser, role);
                    if (!addRoleResult.Succeeded)
                    {
                        logger.LogError("Failed to assign role {Role} to existing user {Email}.", role, normalizedEmail);
                    }
                }
                return;
            }

            var user = new ApplicationUser
            {
                UserName = normalizedEmail,
                Email = normalizedEmail,
                FullName = fullName.Trim(),
                IsActive = true,
                EmailConfirmed = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                logger.LogError("Failed to seed {Role} account for {Email}: {Errors}",
                    role,
                    normalizedEmail,
                    string.Join("; ", createResult.Errors.Select(e => e.Description)));
                return;
            }

            var roleResult = await userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                logger.LogError("Created {Email} but failed to assign {Role}: {Errors}",
                    normalizedEmail,
                    role,
                    string.Join("; ", roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}

