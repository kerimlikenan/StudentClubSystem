namespace StudentClubSystem.Application.Registrations;

public sealed class WaitingList(IRegistrationRepository registrations) : IWaitingList
{
    public Task<int> ConfirmedCountAsync(long eventId, CancellationToken ct) =>
        registrations.ConfirmedCountAsync(eventId, ct);

    public async Task FillAsync(long eventId, int seats, CancellationToken ct)
    {
        if (seats <= 0)
            return;

        foreach (var student in await registrations.FirstWaitingAsync(eventId, seats, ct))
            student.Promote();
    }
}
