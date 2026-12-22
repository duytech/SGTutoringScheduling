using Microsoft.EntityFrameworkCore;
using TutoringScheduling.Application;
using TutoringScheduling.Application.Abstractions;
using TutoringScheduling.Domain;
using TutoringScheduling.Infrastructure.Persistence;

namespace TutoringScheduling.Tests.Support;

/// <summary>
/// A throwaway SQL Server database (real schema, on localhost unless
/// <c>TEST_SQL_SERVER</c> holds another connection string) seeded with six
/// rooms and three tutors. One instance per test; dropped on dispose.
/// </summary>
public abstract class SqlServerFixture : IDisposable
{
    private static readonly string ServerConnectionString =
        Environment.GetEnvironmentVariable("TEST_SQL_SERVER")
        ?? "Server=localhost;Trusted_Connection=True;TrustServerCertificate=True";

    private readonly string _databaseName = $"TutoringScheduling_Test_{Guid.NewGuid():N}";

    protected SqlServerFixture()
    {
        ConnectionString = $"{ServerConnectionString};Database={_databaseName}";
        Db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(ConnectionString)
            .Options);
        Db.Database.EnsureDeleted();
        Db.Database.EnsureCreated();

        Db.Rooms.AddRange(Enumerable.Range(1, 6)
            .Select(n => new Room { Id = $"R{n}", Name = $"Room {n}" }));
        Db.Tutors.AddRange(
            new Tutor { Id = "T1", Name = "Ngoc Anh", Subject = "Maths", Phone = "x" },
            new Tutor { Id = "T2", Name = "Pham Duc", Subject = "English", Phone = "x" },
            new Tutor { Id = "T3", Name = "Le Thu", Subject = "Physics", Phone = "x" });
        Db.SaveChanges();
    }

    protected AppDbContext Db { get; }

    protected string ConnectionString { get; }

    /// <summary>A read-side <see cref="IScheduleService"/> backed by this fixture's database.</summary>
    protected IScheduleService NewScheduleService() =>
        new ScheduleService(new BookingStore(Db), new RoomStore(Db), new BookingEventStore(Db));

    /// <summary>A read-side <see cref="ITutorService"/> backed by this fixture's database.</summary>
    protected ITutorService NewTutorService() => new TutorService(new BookingStore(Db));

    /// <summary>A read-side <see cref="IRoomService"/> backed by this fixture's database.</summary>
    protected IRoomService NewRoomService() => new RoomService(new RoomStore(Db));

    /// <summary>An <see cref="IMoveBookingService"/> backed by this fixture's database.</summary>
    protected IMoveBookingService NewMover(IClock clock) =>
        new MoveBookingService(
            new BookingStore(Db), new RoomStore(Db), new MoveRecorder(Db), clock, new UnitOfWork(Db));

    /// <summary>
    /// An <see cref="IMoveBookingService"/> backed by its own <see cref="AppDbContext"/>
    /// against this fixture's database — needed to run two movers concurrently, since a
    /// single <see cref="AppDbContext"/>/connection cannot run two transactions at once.
    /// </summary>
    protected IMoveBookingService NewMoverOnOwnConnection(IClock clock)
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(ConnectionString)
            .Options);

        return new MoveBookingService(
            new BookingStore(db), new RoomStore(db), new MoveRecorder(db), clock, new UnitOfWork(db));
    }

    protected void Add(params Booking[] bookings)
    {
        Db.Bookings.AddRange(bookings);
        Db.SaveChanges();
        Db.ChangeTracker.Clear();
    }

    public void Dispose()
    {
        Db.Database.EnsureDeleted();
        Db.Dispose();
        GC.SuppressFinalize(this);
    }
}
