using StudentClubSystem.Domain.Registrations;

namespace StudentClubSystem.Application.Registrations;

public sealed record RegistrationInput(string StudentNumber);
public sealed record RegistrationView(long Id, long EventId, string StudentNumber, RegistrationStatus Status);

public interface IRegistrationService
{
    Task<RegistrationView[]> ListAsync(long eventId, CancellationToken ct);
    Task<RegistrationView> GetAsync(long eventId, long id, CancellationToken ct);
    Task<RegistrationView> JoinAsync(long eventId, RegistrationInput input, CancellationToken ct);
    Task CancelAsync(long eventId, long id, CancellationToken ct);
}

public interface IRegistrationRepository
{
    Task<Registration[]> ListActiveAsync(long eventId, CancellationToken ct);
    Task<Registration?> FindAsync(long eventId, long id, CancellationToken ct);
    Task<int> ConfirmedCountAsync(long eventId, CancellationToken ct);
    Task<Registration[]> FirstWaitingAsync(long eventId, int count, CancellationToken ct);
    void Add(Registration registration);
}

public interface IWaitingList
{
    Task<int> ConfirmedCountAsync(long eventId, CancellationToken ct);
    Task FillAsync(long eventId, int seats, CancellationToken ct);
}
