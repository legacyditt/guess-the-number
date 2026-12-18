using GuessNumberApi.Common;
using GuessNumberApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GuessNumberApi.Data;

/// <summary>
/// Applies pending database migrations and seeds initial baseline data on startup.
/// </summary>
public static class DbSeeder
{
    /// <summary>
    /// Ensures the database schema is up-to-date and creates a default admin account if missing.
    /// </summary>
    /// <param name="services">Root application service provider.</param>
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        await db.Database.MigrateAsync();

        if (await db.Users.AnyAsync(u => u.Username == "admin"))
        {
            return;
        }

        var admin = new User
        {
            Username = "admin",
            Role = AppRoles.Admin
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin123!");

        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}