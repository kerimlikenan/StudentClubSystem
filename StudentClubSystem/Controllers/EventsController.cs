using Microsoft.AspNetCore.Mvc;
using StudentClubSystem.Application.Events;

namespace StudentClubSystem.Api.Controllers;

[ApiController]
[Route("api/events")]
public sealed class EventsController(IEventService events) : ControllerBase
{
    [HttpGet]
    public Task<EventView[]> List([FromQuery] long? clubId, CancellationToken ct) => events.ListAsync(clubId, ct);

    [HttpGet("{id}")]
    public Task<EventView> Get(long id, CancellationToken ct) => events.GetAsync(id, ct);

    [HttpPost("/api/clubs/{clubId}/events")]
    public async Task<ActionResult<EventView>> Create(long clubId, EventInput input, CancellationToken ct)
    {
        var item = await events.CreateAsync(clubId, input, ct);
        return CreatedAtAction(nameof(Get), new { item.Id }, item);
    }

    [HttpPut("{id}")]
    public Task<EventView> Edit(long id, EventInput input, CancellationToken ct) =>
        events.EditAsync(id, input, ct);
}
