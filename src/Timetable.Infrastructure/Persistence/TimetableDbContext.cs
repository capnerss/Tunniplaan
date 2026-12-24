using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Timetable.Domain.Entities;

namespace Timetable.Infrastructure.Persistence;

public class TimetableDbContext : DbContext
{
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<ScheduleEntry> ScheduleEntries => Set<ScheduleEntry>();

    public TimetableDbContext(DbContextOptions<TimetableDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Group>(entity =>
        {
            entity.ToTable("Groups");
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.ToTable("Teachers");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Name).IsRequired().HasMaxLength(150);

            // Map private backing field _unavailableSlotIds as JSON string in MS SQL
            var slotIdsComparer = new ValueComparer<List<int>>(
                (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList());

            entity.Ignore(t => t.UnavailableSlotIds);

            entity.Property<List<int>>("_unavailableSlotIds")
                .HasColumnName("UnavailableSlotIds")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => string.IsNullOrWhiteSpace(v)
                        ? new List<int>()
                        : JsonSerializer.Deserialize<List<int>>(v, (JsonSerializerOptions?)null) ?? new List<int>())
                .Metadata.SetValueComparer(slotIdsComparer);
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.ToTable("Rooms");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Number).IsRequired().HasMaxLength(50);
            entity.Property(r => r.RoomType).HasMaxLength(100);
        });

        modelBuilder.Entity<TimeSlot>(entity =>
        {
            entity.ToTable("TimeSlots");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.StartTime).HasColumnType("time");
            entity.Property(s => s.EndTime).HasColumnType("time");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.ToTable("Lessons");
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Subject).IsRequired().HasMaxLength(150);
            entity.Property(l => l.RequiredRoomType).HasMaxLength(100);

            entity.HasOne<Group>()
                .WithMany()
                .HasForeignKey(l => l.GroupId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Teacher>()
                .WithMany()
                .HasForeignKey(l => l.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ScheduleEntry>(entity =>
        {
            entity.ToTable("ScheduleEntries");
            entity.HasKey(e => e.Id);

            entity.HasOne<Lesson>()
                .WithMany()
                .HasForeignKey(e => e.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<TimeSlot>()
                .WithMany()
                .HasForeignKey(e => e.TimeSlotId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Room>()
                .WithMany()
                .HasForeignKey(e => e.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}