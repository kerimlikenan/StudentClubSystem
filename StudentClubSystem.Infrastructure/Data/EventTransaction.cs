using System.Data;
using Microsoft.EntityFrameworkCore;
using StudentClubSystem.Application;
using StudentClubSystem.Application.Events;
using StudentClubSystem.Domain.Events;

namespace StudentClubSystem.Infrastructure.Data;

public sealed class EventTransaction(ClubDbContext db) : IEventTransaction
{
    public async Task<T> RunAsync<T>(long eventId, Func<ClubEvent, Task<T>> change, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);

        // Yeri saymazdan əvvəl yalnız bu tədbirin sətrini kilidləyirik.
        var item = await db.Events
            .FromSql($"SELECT * FROM \"Events\" WHERE \"Id\" = {eventId} FOR UPDATE")
            .SingleOrDefaultAsync(ct) ?? throw new NotFound("Tədbir");

        var result = await change(item);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return result;
    }
}
