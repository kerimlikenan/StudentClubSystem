using System.Net;
using System.Net.Http.Json;
using System.Text;
using StudentClubSystem.Application.Clubs;
using StudentClubSystem.Application.Events;
using static StudentClubSystem.Domain.Registrations.RegistrationStatus;

namespace StudentClubSystem.Tests.IntegrationTests;

public sealed partial class ApiTests
{
    [Theory]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{")]
    [InlineData("""{"name":" "}""")]
    [InlineData("""{"name":null}""")]
    [InlineData("""{"name":"Elm","extra":true}""")]
    [InlineData("""{"name":"Elm","name":"İdman"}""")]
    public async Task MalformedClubsAreRejected(string json)
    {
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        await Error(await client.PostAsync("/api/clubs", content), HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("/api/clubs/-1")]
    [InlineData("/api/events/abc")]
    [InlineData("/api/events?clubId=0")]
    [InlineData("/api/events/9223372036854775808")]
    [InlineData("/api/events/1/registrations/0")]
    [InlineData("/api/events/-1/registrations")]
    public async Task InvalidIdsReturnBadRequest(string url) =>
        await Error(await client.GetAsync(url), HttpStatusCode.BadRequest);

    [Fact]
    public async Task MissingResourcesReturnNotFound()
    {
        await Error(await client.GetAsync("/api/clubs/999999"), HttpStatusCode.NotFound);
        await Error(await client.PostAsJsonAsync("/api/clubs/999999/events", Details(1)), HttpStatusCode.NotFound);
        await Error(await client.GetAsync("/api/events/999999"), HttpStatusCode.NotFound);
        await Error(await Post(999999, "S-1"), HttpStatusCode.NotFound);
        await Error(await Cancel((await NewEvent()).Id, 999999), HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ClubNameIsUniqueAfterTrimmingAndCaseFolding()
    {
        var first = await NewClub();
        var second = await NewClub();
        var duplicate = new ClubInput($" {first.Name.ToUpperInvariant()} ");
        await Error(await client.PostAsJsonAsync("/api/clubs", duplicate), HttpStatusCode.Conflict, "duplicate_club");
        var url = $"/api/clubs/{second.Id}";
        await Error(await client.PutAsJsonAsync(url, duplicate), HttpStatusCode.Conflict, "duplicate_club");
        var change = new ClubInput($" {second.Name} ", "Yeni açıqlama");
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync(url, change)).StatusCode);
        var saved = await client.GetFromJsonAsync<ClubView>(url);
        Assert.Equal(second.Name, saved!.Name);
        Assert.Equal(change.Description, saved.Description);
        Assert.Contains(saved, (await client.GetFromJsonAsync<ClubView[]>("/api/clubs"))!);
    }

    [Theory]
    [InlineData("2031-04-10T12:00:00")]
    [InlineData("2031-02-30T12:00:00Z")]
    [InlineData("2020-04-10T12:00:00Z")]
    [InlineData("n/a")]
    public async Task DatesMustBeValidInTheFutureAndHaveAnOffset(string startsAt)
    {
        var club = await NewClub();
        var body = new { title = "Tədbir", venue = "B-201", capacity = 2, startsAt };
        await Error(await client.PostAsJsonAsync($"/api/clubs/{club.Id}/events", body), HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task EventsAreFilteredByClubAndEqualInstantsCountAsDuplicates()
    {
        var item = await NewEvent();
        var url = $"/api/clubs/{item.ClubId}/events";
        var duplicate = Details(2, "  görüş  ") with { StartsAt = item.StartsAt.ToOffset(TimeSpan.FromHours(4)) };
        await Error(await client.PostAsJsonAsync(url, duplicate), HttpStatusCode.Conflict, "duplicate_event");
        await Error(await client.PostAsJsonAsync(url, Details(0)), HttpStatusCode.BadRequest, "invalid_capacity");
        await NewEvent();
        var list = await client.GetFromJsonAsync<EventView[]>($"/api/events?clubId={item.ClubId}");
        Assert.Equal(item, Assert.Single(list!));
        Assert.Contains(item, (await client.GetFromJsonAsync<EventView[]>("/api/events"))!);
    }

    [Fact]
    public async Task AzerbaijaniDottedIIsCaseInsensitive()
    {
        var name = $"İdman {Guid.NewGuid():N}";
        await Created<ClubView>(await client.PostAsJsonAsync("/api/clubs", new ClubInput(name)));
        await Error(await client.PostAsJsonAsync("/api/clubs", new ClubInput(name.Replace('İ', 'i'))),
            HttpStatusCode.Conflict, "duplicate_club");
    }

    [Fact]
    public async Task BakuTimeIsStoredAndReturnedInUtc()
    {
        var club = await NewClub();
        var body = new { title = "Şahmat", venue = "Zal", startsAt = "2031-04-10T16:30:00+04:00", capacity = 10 };
        var item = await Created<EventView>(await client.PostAsJsonAsync($"/api/clubs/{club.Id}/events", body));
        var stored = await client.GetFromJsonAsync<EventView>($"/api/events/{item.Id}");
        Assert.Equal(TimeSpan.Zero, stored!.StartsAt.Offset);
        Assert.Equal(new DateTimeOffset(2031, 4, 10, 12, 30, 0, TimeSpan.Zero), stored.StartsAt);
    }

    [Fact]
    public async Task InvalidOrDuplicateStudentDoesNotConsumeASeat()
    {
        var id = (await NewEvent(2)).Id;
        await Error(await Post(id, "12"), HttpStatusCode.BadRequest, "invalid_student_number");
        await Join(id, "a01");
        await Error(await Post(id, " A01 "), HttpStatusCode.Conflict, "already_registered");
        Assert.Equal(Confirmed, (await Join(id, "a02")).Status);
        Assert.Equal(2, (await Active(id)).Length);
    }
}
