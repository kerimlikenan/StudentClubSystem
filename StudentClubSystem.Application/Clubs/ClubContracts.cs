using StudentClubSystem.Domain.Clubs;

namespace StudentClubSystem.Application.Clubs;

public sealed record ClubInput(string Name, string? Description = null);
public sealed record ClubView(long Id, string Name, string Description);

public interface IClubService
{
    Task<ClubView[]> ListAsync(CancellationToken ct);
    Task<ClubView> GetAsync(long id, CancellationToken ct);
    Task<ClubView> CreateAsync(ClubInput input, CancellationToken ct);
    Task<ClubView> EditAsync(long id, ClubInput input, CancellationToken ct);
}

public interface IClubRepository
{
    Task<Club[]> ListAsync(CancellationToken ct);
    Task<Club?> FindAsync(long id, CancellationToken ct);
    Task SaveAsync(Club club, CancellationToken ct);
}
