using Microsoft.EntityFrameworkCore;
using StudentClubSystem.Application.Events;
using StudentClubSystem.Domain.Events;
using StudentClubSystem.Infrastructure.Data;

namespace StudentClubSystem.Infrastructure.Repositories;

public sealed class EventRepository(ClubDbContext db) : IEventRepository
{
    public Task<ClubEvent[]> ListAsync(long? clubId, CancellationToken ct)
    {
        var query = db.Events.AsNoTracking();
        if (clubId.HasValue)
            query = query.Where(e => e.ClubId == clubId.Value);

        return query.OrderBy(e => e.StartsAt).ThenBy(e => e.Id).ToArrayAsync(ct);
    }

    public Task<ClubEvent?> FindAsync(long id, CancellationToken ct) =>
        db.Events.AsNoTracking().SingleOrDefaultAsync(e => e.Id == id, ct);

    public async Task AddAsync(ClubEvent item, CancellationToken ct)
    {
        db.Events.Add(item);
        await db.SaveChangesAsync(ct);
    }
}
