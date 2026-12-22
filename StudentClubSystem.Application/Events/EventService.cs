using StudentClubSystem.Application.Clubs;
using StudentClubSystem.Application.Registrations;
using StudentClubSystem.Domain;
using StudentClubSystem.Domain.Events;

namespace StudentClubSystem.Application.Events;

public sealed class EventService(IEventRepository events, IClubService clubs,
    IEventTransaction transaction, IWaitingList queue, TimeProvider clock) : IEventService
{
    public async Task<EventView[]> ListAsync(long? clubId, CancellationToken ct)
    {
        if (clubId.HasValue)
            await clubs.GetAsync(clubId.Value, ct);

        return (await events.ListAsync(clubId, ct)).Select(View).ToArray();
    }

    public async Task<EventView> GetAsync(long id, CancellationToken ct)
    {
        Rules.PositiveId(id);
        return View(await events.FindAsync(id, ct) ?? throw new NotFound("Tədbir"));
    }

    public async Task<EventView> CreateAsync(long clubId, EventInput input, CancellationToken ct)
    {
        await clubs.GetAsync(clubId, ct);
        var item = new ClubEvent(clubId, input.Title, input.Venue, input.StartsAt, input.Capacity, clock.GetUtcNow());
        await events.AddAsync(item, ct);
        return View(item);
    }

    public Task<EventView> EditAsync(long id, EventInput input, CancellationToken ct)
    {
        Rules.PositiveId(id);
        return transaction.RunAsync(id, async item =>
        {
            var confirmed = await queue.ConfirmedCountAsync(id, ct);
            item.Edit(input.Title, input.Venue, input.StartsAt, input.Capacity, confirmed, clock.GetUtcNow());
            await queue.FillAsync(id, item.Capacity - confirmed, ct);
            return View(item);
        }, ct);
    }

    private static EventView View(ClubEvent item) =>
        new(item.Id, item.ClubId, item.Title, item.Venue, item.StartsAt, item.Capacity);
}
