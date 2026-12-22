using StudentClubSystem.Domain.Events;

namespace StudentClubSystem.Application.Events;

public sealed record EventInput(string Title, string Venue, DateTimeOffset StartsAt, int Capacity);
public sealed record EventView(long Id, long ClubId, string Title, string Venue, DateTimeOffset StartsAt, int Capacity);

public interface IEventService
{
    Task<EventView[]> ListAsync(long? clubId, CancellationToken ct);
    Task<EventView> GetAsync(long id, CancellationToken ct);
    Task<EventView> CreateAsync(long clubId, EventInput input, CancellationToken ct);
    Task<EventView> EditAsync(long id, EventInput input, CancellationToken ct);
}

public interface IEventRepository
{
    Task<ClubEvent[]> ListAsync(long? clubId, CancellationToken ct);
    Task<ClubEvent?> FindAsync(long id, CancellationToken ct);
    Task AddAsync(ClubEvent item, CancellationToken ct);
}

public interface IEventTransaction
{
    // Eyni tədbir üzrə qeydiyyat və yer sayı dəyişiklikləri növbə ilə icra olunur.
    Task<T> RunAsync<T>(long eventId, Func<ClubEvent, Task<T>> change, CancellationToken ct);
}
