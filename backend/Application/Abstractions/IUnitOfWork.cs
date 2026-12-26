namespace TutoringScheduling.Application.Abstractions;

/// <summary>
/// Opens a transaction spanning the read-check-write sequence of a use case, so
/// two concurrent callers cannot both observe a free slot and both commit into
/// it. Infrastructure supplies the EF Core implementation; the application
/// never sees a <c>DbContext</c>.
/// </summary>
public interface IUnitOfWork
{
    Task<IUnitOfWorkTransaction> BeginSerializableTransactionAsync(CancellationToken cToken = default);
}

public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cToken = default);
}

/// <summary>
/// Thrown when the caller lost a race against a concurrent writer: the database
/// could not serialize the transaction (SQL Server error 1205 deadlock victim or
/// 3960 snapshot conflict), or the booking's row version changed since it was read.
/// </summary>
public sealed class ConcurrentWriteConflictException : Exception
{
    public ConcurrentWriteConflictException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
