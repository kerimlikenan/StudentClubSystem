using Microsoft.AspNetCore.Mvc;
using StudentClubSystem.Application.Registrations;

namespace StudentClubSystem.Api.Controllers;

[ApiController]
[Route("api/events/{eventId}/registrations")]
public sealed class RegistrationsController(IRegistrationService registrations) : ControllerBase
{
    [HttpGet]
    public Task<RegistrationView[]> List(long eventId, CancellationToken ct) =>
        registrations.ListAsync(eventId, ct);

    [HttpGet("{id}")]
    public Task<RegistrationView> Get(long eventId, long id, CancellationToken ct) =>
        registrations.GetAsync(eventId, id, ct);

    [HttpPost]
    public async Task<ActionResult<RegistrationView>> Join(long eventId, RegistrationInput input, CancellationToken ct)
    {
        var result = await registrations.JoinAsync(eventId, input, ct);
        return CreatedAtAction(nameof(Get), new { eventId, result.Id }, result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(long eventId, long id, CancellationToken ct)
    {
        await registrations.CancelAsync(eventId, id, ct);
        return NoContent();
    }
}
