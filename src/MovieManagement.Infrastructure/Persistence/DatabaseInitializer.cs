using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MovieManagement.Domain.Movies;
using MovieManagement.Ifrastrstructure.Common.Constants;
using MovieManagement.Ifrastrstructure.Identity;
using MovieManagement.Ifrastrstructure.Persistence;
using System.Security.Claims;

namespace MovieManagement.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        // On a fresh database EF logs an error reading "__EFMigrationsHistory"
        // before that table exists - it catches it and creates the schema. Expected.
        logger.LogInformation("Applying database migrations...");
        await context.Database.MigrateAsync(cancellationToken);
        logger.LogInformation("Database migrations applied.");

        await SeedAsync(context,roleManager, userManager, logger, cancellationToken);
    }

    private static async Task SeedAsync(ApplicationDbContext context, RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager, ILogger logger, CancellationToken cancellationToken)
    {
        RegisterDefaultPermissions();
        await SeedRolesAsync(roleManager, logger, cancellationToken);
        await SeedRolePermissionsAsync(roleManager);
        await SeedAdminUserAsync(userManager, roleManager);
        await SeedMoviesAsync(context, logger, cancellationToken);
    }


    private static async Task SeedMoviesAsync(ApplicationDbContext context, ILogger logger, CancellationToken cancellationToken)
    {
        // Idempotent: if the table already has movies, leave the data untouched.
        if (await context.Movies.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Movies already seeded, skipping.");
            return;
        }

        Movie[] movies =
        [
            Movie.Create("Inception", "Christopher Nolan", new DateOnly(2010, 7, 16), Genre.SciFi,
                "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea."),
            Movie.Create("The Shawshank Redemption", "Frank Darabont", new DateOnly(1994, 10, 14), Genre.Drama,
                "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency."),
            Movie.Create("The Dark Knight", "Christopher Nolan", new DateOnly(2008, 7, 18), Genre.Action,
                "Batman sets out to dismantle the remaining criminal organizations that plague Gotham, only to face the Joker."),
        ];

        context.Movies.AddRange(movies);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} movies.", movies.Length);
    }

     private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, ILogger logger, CancellationToken ct)
     {
        if (!await roleManager.Roles.AnyAsync())
        {
            foreach (var roleName in RoleConstants.DefaultRoles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole { Name = roleName });
                }
            }

            logger.LogInformation("Seeded {Count} roles.", RoleConstants.DefaultRoles.Count);
        }
    }

    private static void RegisterDefaultPermissions()
    {
        PermissionConstants.Register(
        [
            new AppPermission("View dashboard", ActionConstants.View, ResourceConstants.Dashboard, IsBasic: true),
                new AppPermission("View users", ActionConstants.View, ResourceConstants.Users),
                new AppPermission("Create users", ActionConstants.Create, ResourceConstants.Users),
                new AppPermission("Update users", ActionConstants.Update, ResourceConstants.Users),
                new AppPermission("Delete users", ActionConstants.Delete, ResourceConstants.Users),
                new AppPermission("View roles", ActionConstants.View, ResourceConstants.Roles),
                new AppPermission("Manage role claims", ActionConstants.Update, ResourceConstants.RoleClaims)
        ]);
    }

    private static async Task SeedRolePermissionsAsync(RoleManager<IdentityRole> roleManager)
    {
        var adminRole = await roleManager.FindByNameAsync(RoleConstants.Admin)
             ?? throw new InvalidOperationException("Admin role was not seeded.");

        var existingPermissions = await roleManager.GetClaimsAsync(adminRole);
        foreach (var permission in PermissionConstants.All)
        {
            if (!existingPermissions.Any(c => c.Type == ClaimsConstants.Permission && c.Value == permission.Name))
            {
                await roleManager.AddClaimAsync(adminRole, new Claim(ClaimsConstants.Permission, permission.Name));
            }
        }

        var basicRole = await roleManager.FindByNameAsync(RoleConstants.Basic)
            ?? throw new InvalidOperationException("Basic role was not seeded.");

        var basicPermissions = PermissionConstants.Basic;
        var basicRoleClaims = await roleManager.GetClaimsAsync(basicRole);
        foreach (var permission in basicPermissions)
        {
            if (!basicRoleClaims.Any(c => c.Type == ClaimsConstants.Permission && c.Value == permission.Name))
            {
                await roleManager.AddClaimAsync(basicRole, new Claim(ClaimsConstants.Permission, permission.Name));
            }
        }
    }

    private static async Task SeedAdminUserAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        if (!await userManager.Users.AnyAsync())
        {
            const string adminEmail = "admin@localhost";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser is not null)
            {
                return;
            }

            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@12345");
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to seed admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            await userManager.AddToRoleAsync(adminUser, RoleConstants.Admin);
        }
    }

}