using StudentClubSystem.Application.Events;
using StudentClubSystem.Domain;
using StudentClubSystem.Domain.Registrations;

namespace StudentClubSystem.Application.Registrations;

public sealed class RegistrationService(IRegistrationRepository registrations, IEventService events,
    IEventTransaction transaction, IWaitingList queue, TimeProvider clock) : IRegistrationService
{
    public async Task<RegistrationView[]> ListAsync(long eventId, CancellationToken ct)
    {
        await events.GetAsync(eventId, ct);
        return (await registrations.ListActiveAsync(eventId, ct)).Select(View).ToArray();
    }

    public async Task<RegistrationView> GetAsync(long eventId, long id, CancellationToken ct)
    {
        Rules.PositiveId(eventId);
        Rules.PositiveId(id);
        return View(await FindAsync(eventId, id, ct));
    }

    public async Task<RegistrationView> JoinAsync(long eventId, RegistrationInput input, CancellationToken ct)
    {
        Rules.PositiveId(eventId);
        var result = await transaction.RunAsync(eventId, async item =>
        {
            item.EnsureOpen(clock.GetUtcNow());
            var confirmed = await queue.ConfirmedCountAsync(eventId, ct);
            var registration = new Registration(eventId, input.StudentNumber, confirmed, item.Capacity);
            registrations.Add(registration);
            return registration;
        }, ct);

        return View(result);
    }

    public async Task CancelAsync(long eventId, long id, CancellationToken ct)
    {
        Rules.PositiveId(eventId);
        Rules.PositiveId(id);
        await transaction.RunAsync(eventId, async item =>
        {
            item.EnsureOpen(clock.GetUtcNow());
            var registration = await FindAsync(eventId, id, ct);
            var hadSeat = registration.Status == RegistrationStatus.Confirmed;
            registration.Cancel();
            if (hadSeat)
                await queue.FillAsync(eventId, 1, ct);

            return registration;
        }, ct);
    }

    private async Task<Registration> FindAsync(long eventId, long id, CancellationToken ct) =>
        await registrations.FindAsync(eventId, id, ct) ?? throw new NotFound("Qeydiyyat");

    private static RegistrationView View(Registration registration) =>
        new(registration.Id, registration.EventId, registration.StudentNumber, registration.Status);
}
