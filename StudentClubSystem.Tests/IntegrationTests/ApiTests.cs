using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using StudentClubSystem.Application.Clubs;
using StudentClubSystem.Application.Events;
using StudentClubSystem.Application.Registrations;
using static StudentClubSystem.Domain.Registrations.RegistrationStatus;

namespace StudentClubSystem.Tests.IntegrationTests;

public sealed partial class ApiTests(ApiFixture factory) : IClassFixture<ApiFixture>, IDisposable
{
    private readonly HttpClient client = factory.CreateClient();
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public void Dispose() => client.Dispose();

    private static async Task<T> Created<T>(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }

    private static async Task Error(HttpResponseMessage response, HttpStatusCode status, string? code = null)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((int)status, body.GetProperty("status").GetInt32());
        if (code != null)
            Assert.Equal(code, body.GetProperty("code").GetString());
    }

    private async Task<ClubView> NewClub() =>
        await Created<ClubView>(await client.PostAsJsonAsync("/api/clubs", new ClubInput($"Klub {Guid.NewGuid():N}")));

    private EventInput Details(int seats, string title = "Görüş") =>
        new(title, "B-201", factory.Clock.Now.AddDays(1), seats);

    private async Task<EventView> NewEvent(int seats = 1, long? clubId = null, string title = "Görüş")
    {
        clubId ??= (await NewClub()).Id;
        return await Created<EventView>(await client.PostAsJsonAsync($"/api/clubs/{clubId}/events", Details(seats, title)));
    }

    private static string Path(long id) => $"/api/events/{id}/registrations";
    private Task<HttpResponseMessage> Post(long id, string number) =>
        client.PostAsJsonAsync(Path(id), new RegistrationInput(number));
    private async Task<RegistrationView> Join(long id, string number) =>
        await Created<RegistrationView>(await Post(id, number));
    private async Task<RegistrationView[]> Active(long id) =>
        (await client.GetFromJsonAsync<RegistrationView[]>(Path(id), Json))!;
    private Task<HttpResponseMessage> Cancel(long id, long registrationId) =>
        client.DeleteAsync($"{Path(id)}/{registrationId}");

    [Fact]
    public async Task HealthAndSwaggerAreAvailable()
    {
        var data = await client.GetFromJsonAsync<JsonElement>("/health");
        Assert.Equal("healthy", data.GetProperty("status").GetString());
        var spec = await client.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        Assert.True(spec.GetProperty("paths").TryGetProperty("/api/clubs", out _));
    }

    [Fact]
    public async Task FirstWaitingStudentGetsTheCancelledSeat()
    {
        var id = (await NewEvent()).Id;
        var first = await Join(id, "S01");
        var second = await Join(id, "S02");
        await Join(id, "S03");
        Assert.Equal(Confirmed, first.Status);
        Assert.Equal(Waiting, second.Status);
        Assert.Equal(HttpStatusCode.NoContent, (await Cancel(id, first.Id)).StatusCode);
        Assert.Collection(await Active(id),
            r => { Assert.Equal("S02", r.StudentNumber); Assert.Equal(Confirmed, r.Status); },
            r => { Assert.Equal("S03", r.StudentNumber); Assert.Equal(Waiting, r.Status); });
        var old = await client.GetFromJsonAsync<RegistrationView>($"{Path(id)}/{first.Id}", Json);
        Assert.Equal(Cancelled, old!.Status);
        await Error(await Cancel(id, first.Id), HttpStatusCode.Conflict, "already_cancelled");
    }
}
