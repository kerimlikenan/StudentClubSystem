using Microsoft.EntityFrameworkCore;
using StudentClubSystem.Application.Clubs;
using StudentClubSystem.Domain.Clubs;
using StudentClubSystem.Infrastructure.Data;

namespace StudentClubSystem.Infrastructure.Repositories;

public sealed class ClubRepository(ClubDbContext db) : IClubRepository
{
    public Task<Club[]> ListAsync(CancellationToken ct) =>
        db.Clubs.AsNoTracking().OrderBy(c => c.Name).ThenBy(c => c.Id).ToArrayAsync(ct);

    public Task<Club?> FindAsync(long id, CancellationToken ct) =>
        db.Clubs.SingleOrDefaultAsync(c => c.Id == id, ct);

    public async Task SaveAsync(Club club, CancellationToken ct)
    {
        if (club.Id == 0)
            db.Clubs.Add(club);

        await db.SaveChangesAsync(ct);
    }
}
