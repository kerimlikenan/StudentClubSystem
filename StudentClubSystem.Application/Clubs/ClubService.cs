using StudentClubSystem.Domain;
using StudentClubSystem.Domain.Clubs;

namespace StudentClubSystem.Application.Clubs;

public sealed class ClubService(IClubRepository clubs) : IClubService
{
    public async Task<ClubView[]> ListAsync(CancellationToken ct) =>
        (await clubs.ListAsync(ct)).Select(View).ToArray();

    public async Task<ClubView> GetAsync(long id, CancellationToken ct) => View(await FindAsync(id, ct));

    public async Task<ClubView> CreateAsync(ClubInput input, CancellationToken ct)
    {
        var club = new Club(input.Name, input.Description);
        await clubs.SaveAsync(club, ct);
        return View(club);
    }

    public async Task<ClubView> EditAsync(long id, ClubInput input, CancellationToken ct)
    {
        var club = await FindAsync(id, ct);
        club.Edit(input.Name, input.Description);
        await clubs.SaveAsync(club, ct);
        return View(club);
    }

    private async Task<Club> FindAsync(long id, CancellationToken ct)
    {
        Rules.PositiveId(id);
        return await clubs.FindAsync(id, ct) ?? throw new NotFound("Klub");
    }

    private static ClubView View(Club club) => new(club.Id, club.Name, club.Description);
}
