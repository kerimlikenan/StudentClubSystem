using Microsoft.AspNetCore.Mvc;
using StudentClubSystem.Application.Clubs;

namespace StudentClubSystem.Api.Controllers;

[ApiController]
[Route("api/clubs")]
public sealed class ClubsController(IClubService clubs) : ControllerBase
{
    [HttpGet]
    public Task<ClubView[]> List(CancellationToken ct) => clubs.ListAsync(ct);

    [HttpGet("{id}")]
    public Task<ClubView> Get(long id, CancellationToken ct) => clubs.GetAsync(id, ct);

    [HttpPost]
    public async Task<ActionResult<ClubView>> Create(ClubInput input, CancellationToken ct)
    {
        var club = await clubs.CreateAsync(input, ct);
        return CreatedAtAction(nameof(Get), new { club.Id }, club);
    }

    [HttpPut("{id}")]
    public Task<ClubView> Edit(long id, ClubInput input, CancellationToken ct) => clubs.EditAsync(id, input, ct);
}
