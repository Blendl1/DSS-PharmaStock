using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PharmaStock.Application.Auth;
using PharmaStock.Infrastructure.Identity;

namespace PharmaStock.Infrastructure.Persistence.Seed;

/// <summary>
/// Creates the three roles and the first administrator. Passwords come from configuration
/// (user-secrets or appsettings.Development.json), never from source code.
/// </summary>
internal static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider provider, IConfiguration configuration, bool seedDemoUsers, ILogger logger)
    {
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var adminPassword = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            logger.LogWarning("Seed:AdminPassword is not configured, so no administrator account was created");
        }
        else
        {
            await EnsureUserAsync(userManager, logger,
                configuration["Seed:AdminUserName"] ?? "admin",
                configuration["Seed:AdminEmail"] ?? "admin@pharmastock.local",
                "System Administrator", adminPassword, Roles.Admin);
        }

        var demoPassword = configuration["Seed:DemoUserPassword"];
        if (seedDemoUsers && !string.IsNullOrWhiteSpace(demoPassword))
        {
            await EnsureUserAsync(userManager, logger, "pharmacist", "pharmacist@pharmastock.local", "Demo Pharmacist", demoPassword, Roles.Pharmacist);
            await EnsureUserAsync(userManager, logger, "employee", "employee@pharmastock.local", "Demo Employee", demoPassword, Roles.Employee);
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        ILogger logger,
        string userName,
        string email,
        string fullName,
        string password,
        string role)
    {
        if (await userManager.FindByNameAsync(userName) is not null)
            return;

        var user = new ApplicationUser { UserName = userName, Email = email, FullName = fullName, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            logger.LogError("Could not create user {User}: {Errors}", userName, string.Join("; ", result.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(user, role);
        logger.LogInformation("Created {Role} account '{User}'", role, userName);
    }
}
