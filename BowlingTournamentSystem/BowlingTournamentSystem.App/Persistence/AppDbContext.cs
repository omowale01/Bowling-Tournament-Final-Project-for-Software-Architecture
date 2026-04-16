using Microsoft.EntityFrameworkCore;
using BowlingTournamentSystem.App.Domain.Entities;
using BowlingTournamentSystem.App.Domain.Enums;

namespace BowlingTournamentSystem.App.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Tournament> Tournaments { get; set; } = null!;
    public DbSet<Team> Teams { get; set; } = null!;
    public DbSet<Player> Players { get; set; } = null!;
    public DbSet<TournamentRegistration> TournamentRegistrations { get; set; } = null!;
    public DbSet<DivisionCapacity> DivisionCapacities { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tournament>(entity =>
        {
            entity.ToTable("Tournaments");
            entity.HasKey(e => e.TournamentId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Location).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Capacity).IsRequired();
            entity.Property(e => e.RegistrationOpen).IsRequired();
            entity.HasIndex(e => e.Name);
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.ToTable("Teams");
            entity.HasKey(e => e.TeamId);
            entity.Property(e => e.TeamName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DivisionId).HasMaxLength(50);
            entity.Property(e => e.PlayerCount).IsRequired();
            entity.HasIndex(e => e.TeamName);
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.ToTable("Players");
            entity.HasKey(e => e.PlayerId);
            entity.Property(e => e.PlayerName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Province).IsRequired().HasMaxLength(2);

            entity.HasOne(e => e.Team)
                .WithMany(e => e.Players)
                .HasForeignKey(e => e.TeamId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TournamentRegistration>(entity =>
        {
            entity.ToTable("TournamentRegistrations");
            entity.HasKey(e => e.RegistrationId);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.PaymentStatus).HasConversion<int>();
            entity.Property(e => e.DivisionName).IsRequired().HasMaxLength(50);

            entity.HasOne(e => e.Tournament)
                .WithMany()
                .HasForeignKey(e => e.TournamentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Team)
                .WithMany()
                .HasForeignKey(e => e.TeamId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DivisionCapacity>(entity =>
        {
            entity.ToTable("DivisionCapacities");
            entity.HasKey(e => e.DivisionCapacityId);
            entity.Property(e => e.DivisionName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Capacity).IsRequired();

            entity.HasOne(e => e.Tournament)
                .WithMany(e => e.DivisionCapacities)
                .HasForeignKey(e => e.TournamentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}