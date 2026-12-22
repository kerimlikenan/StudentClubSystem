using Microsoft.EntityFrameworkCore;
using StudentClubSystem.Application.Registrations;
using StudentClubSystem.Domain.Registrations;
using StudentClubSystem.Infrastructure.Data;

namespace StudentClubSystem.Infrastructure.Repositories;

public sealed class RegistrationRepository(ClubDbContext db) : IRegistrationRepository
{
    public Task<Registration[]> ListActiveAsync(long eventId, CancellationToken ct) =>
        db.Registrations.AsNoTracking()
            .Where(r => r.EventId == eventId && r.Status != RegistrationStatus.Cancelled)
            .OrderBy(r => r.Id).ToArrayAsync(ct);

    public Task<Registration?> FindAsync(long eventId, long id, CancellationToken ct) =>
        db.Registrations.SingleOrDefaultAsync(r => r.EventId == eventId && r.Id == id, ct);

    public Task<int> ConfirmedCountAsync(long eventId, CancellationToken ct) =>
        db.Registrations.CountAsync(r => r.EventId == eventId && r.Status == RegistrationStatus.Confirmed, ct);

    public Task<Registration[]> FirstWaitingAsync(long eventId, int count, CancellationToken ct) =>
        db.Registrations.Where(r => r.EventId == eventId && r.Status == RegistrationStatus.Waiting)
            .OrderBy(r => r.Id).Take(count).ToArrayAsync(ct);

    public void Add(Registration registration) => db.Registrations.Add(registration);
}
