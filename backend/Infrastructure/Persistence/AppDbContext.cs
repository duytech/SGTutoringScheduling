using Microsoft.EntityFrameworkCore;
using TutoringScheduling.Domain;

namespace TutoringScheduling.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    private const int IdMaxLength = 16;
    private const int EnumTextMaxLength = 16;
    private const int ReasonMaxLength = 500;

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tutor> Tutors => Set<Tutor>();

    public DbSet<Room> Rooms => Set<Room>();

    public DbSet<Booking> Bookings => Set<Booking>();

    public DbSet<BookingEvent> BookingEvents => Set<BookingEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tutor>(entity =>
        {
            entity.HasKey(tutor => tutor.Id);
            entity.Property(tutor => tutor.Id).HasMaxLength(IdMaxLength);
            entity.Property(tutor => tutor.Name).IsRequired();
            entity.Property(tutor => tutor.Subject).IsRequired();
            entity.Property(tutor => tutor.Phone).IsRequired();
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(room => room.Id);
            entity.Property(room => room.Id).HasMaxLength(IdMaxLength);
            entity.Property(room => room.Name).IsRequired();
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(booking => booking.Id);
            entity.Property(booking => booking.Id).HasMaxLength(IdMaxLength);
            entity.Property(booking => booking.StudentName).IsRequired();
            entity.Property(booking => booking.BookingDate).IsRequired();
            entity.Property(booking => booking.StartTime).IsRequired();
            entity.Property(booking => booking.DurationMinutes).IsRequired();

            // Stored as text ("Booked"/"Cancelled"/"NoShow") so the column stays
            // readable and does not depend on enum ordinal values.
            entity.Property(booking => booking.Status)
                .HasConversion<string>()
                .HasMaxLength(EnumTextMaxLength)
                .IsRequired();

            entity.Property(booking => booking.GroupId).HasMaxLength(IdMaxLength);
            entity.Property(booking => booking.RowVersion).IsRowVersion();

            entity.HasOne(booking => booking.Tutor)
                .WithMany()
                .HasForeignKey(booking => booking.TutorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(booking => booking.Room)
                .WithMany()
                .HasForeignKey(booking => booking.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Not unique on purpose: the seed export contains real historical
            // conflicts (overlapping tutor/room bookings, daily-limit breaches).
            // Those are detected in code, not blocked by the schema.
            entity.HasIndex(booking => new { booking.TutorId, booking.BookingDate });
            entity.HasIndex(booking => new { booking.RoomId, booking.BookingDate });
        });

        modelBuilder.Entity<BookingEvent>(entity =>
        {
            entity.HasKey(bookingEvent => bookingEvent.Id);

            entity.Property(bookingEvent => bookingEvent.Type)
                .HasConversion<string>()
                .HasMaxLength(EnumTextMaxLength)
                .IsRequired();

            entity.Property(bookingEvent => bookingEvent.OccurredAt).IsRequired();
            entity.Property(bookingEvent => bookingEvent.FromRoomId).HasMaxLength(IdMaxLength);
            entity.Property(bookingEvent => bookingEvent.ToRoomId).HasMaxLength(IdMaxLength);
            entity.Property(bookingEvent => bookingEvent.Reason).HasMaxLength(ReasonMaxLength);

            entity.HasOne(bookingEvent => bookingEvent.Booking)
                .WithMany()
                .HasForeignKey(bookingEvent => bookingEvent.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(bookingEvent => bookingEvent.BookingId);
        });
    }
}
