using GuessNumberApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GuessNumberApi.Data;

/// <summary>
/// Entity Framework Core database context for the GuessNumberApi application.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<GameSession> GameSessions => Set<GameSession>();

    /// <summary>
    /// Configures entity indexes, constraints, and relationships using the Fluent API.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<GameSession>(entity =>
        {
            entity.HasOne(g => g.User)
                .WithMany(u => u.GameSessions)
                .HasForeignKey(g => g.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Speeds up leaderboard queries filtering won games ordered by fewest attempts.
            entity.HasIndex(g => new { g.Status, g.UsedAttempts });
        });
    }
}