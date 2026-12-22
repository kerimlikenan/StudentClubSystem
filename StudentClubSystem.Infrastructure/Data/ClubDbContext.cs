using Microsoft.EntityFrameworkCore;
using Npgsql;
using StudentClubSystem.Domain;
using StudentClubSystem.Domain.Clubs;
using StudentClubSystem.Domain.Events;
using StudentClubSystem.Domain.Registrations;

namespace StudentClubSystem.Infrastructure.Data;

public sealed class ClubDbContext(DbContextOptions<ClubDbContext> options) : DbContext(options)
{
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<ClubEvent> Events => Set<ClubEvent>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var clubs = model.Entity<Club>();
        clubs.Property(c => c.Name).HasMaxLength(100);
        clubs.Property(c => c.NameKey).HasMaxLength(100);
        clubs.Property(c => c.Description).HasMaxLength(500);
        clubs.HasIndex(c => c.NameKey).IsUnique().HasDatabaseName("ux_club_name");

        var events = model.Entity<ClubEvent>();
        events.Property(e => e.Title).HasMaxLength(150);
        events.Property(e => e.TitleKey).HasMaxLength(150);
        events.Property(e => e.Venue).HasMaxLength(150);
        events.HasOne<Club>().WithMany().HasForeignKey(e => e.ClubId).OnDelete(DeleteBehavior.Restrict);
        events.HasIndex(e => new { e.ClubId, e.StartsAt, e.TitleKey }).IsUnique().HasDatabaseName("ux_club_event");
        events.ToTable(t => t.HasCheckConstraint("ck_capacity", $"\"Capacity\" BETWEEN 1 AND {ClubEvent.MaxCapacity}"));

        var registrations = model.Entity<Registration>();
        registrations.HasOne<ClubEvent>().WithMany().HasForeignKey(r => r.EventId).OnDelete(DeleteBehavior.Restrict);
        registrations.Property(r => r.StudentNumber).HasMaxLength(20);
        registrations.Property(r => r.Status).HasConversion<string>().HasMaxLength(12);
        registrations.ToTable(t => t.HasCheckConstraint("ck_status", "\"Status\" IN ('Confirmed', 'Waiting', 'Cancelled')"));
        registrations.HasIndex(r => new { r.EventId, r.Status, r.Id });
        registrations.HasIndex(r => new { r.EventId, r.StudentNumber })
            .IsUnique().HasFilter("\"Status\" <> 'Cancelled'").HasDatabaseName("ux_active_registration");
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            var error = (PostgresException)ex.InnerException;
            throw error.ConstraintName switch
            {
                "ux_club_name" => new Conflict("duplicate_club", "Bu adda klub artıq var."),
                "ux_club_event" => new Conflict("duplicate_event", "Klubun həmin vaxt eyni adlı tədbiri var."),
                "ux_active_registration" => new Conflict("already_registered", "Tələbə bu tədbirə artıq yazılıb."),
                _ => new Conflict("duplicate", "Bu məlumat artıq mövcuddur.")
            };
        }
    }
}
