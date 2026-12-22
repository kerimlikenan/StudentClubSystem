using System.Net;
using System.Net.Http.Json;
using StudentClubSystem.Application.Events;
using static StudentClubSystem.Domain.Registrations.RegistrationStatus;

namespace StudentClubSystem.Tests.IntegrationTests;

public sealed partial class ApiTests
{
    [Fact]
    public async Task LeavingTheQueueDoesNotFreeASeatAndRejoiningGoesToTheEnd()
    {
        var id = (await NewEvent()).Id;
        var first = await Join(id, "S01");
        var second = await Join(id, "S02");
        await Join(id, "S03");
        Assert.Equal(HttpStatusCode.NoContent, (await Cancel(id, second.Id)).StatusCode);
        var rejoined = await Join(id, " s02 ");
        Assert.NotEqual(second.Id, rejoined.Id);
        Assert.Equal(Waiting, rejoined.Status);
        Assert.Equal([Confirmed, Waiting, Waiting], (await Active(id)).Select(r => r.Status));
        await Cancel(id, first.Id);
        var remaining = await Active(id);
        Assert.Equal(["S03", "S02"], remaining.Select(r => r.StudentNumber));
        Assert.Equal([Confirmed, Waiting], remaining.Select(r => r.Status));
    }

    [Fact]
    public async Task CancellingWithNoQueueMakesTheSeatAvailable()
    {
        var id = (await NewEvent()).Id;
        var first = await Join(id, "S01");
        await Cancel(id, first.Id);
        Assert.Empty(await Active(id));
        Assert.Equal(Confirmed, (await Join(id, "S01")).Status);
    }

    [Fact]
    public async Task MoreSeatsPromoteOnlyTheFirstTwoAndReducingBelowAttendanceFails()
    {
        var id = (await NewEvent()).Id;
        foreach (var number in new[] { "S01", "S02", "S03", "S04" })
            await Join(id, number);

        var url = $"/api/events/{id}";
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync(url, Details(3))).StatusCode);
        await Error(await client.PutAsJsonAsync(url, Details(2)), HttpStatusCode.Conflict, "capacity_too_low");
        Assert.Equal(3, (await client.GetFromJsonAsync<EventView>(url))!.Capacity);
        var people = await Active(id);
        Assert.Equal(["S01", "S02", "S03", "S04"], people.Select(r => r.StudentNumber));
        Assert.Equal([Confirmed, Confirmed, Confirmed, Waiting], people.Select(r => r.Status));
    }

    [Fact]
    public async Task FailedEventEditRollsBackPromotions()
    {
        var first = await NewEvent();
        await NewEvent(2, first.ClubId, "Debat");
        await Join(first.Id, "S01");
        await Join(first.Id, "S02");
        var result = await client.PutAsJsonAsync($"/api/events/{first.Id}", Details(2, "Debat"));
        await Error(result, HttpStatusCode.Conflict, "duplicate_event");
        Assert.Equal([Confirmed, Waiting], (await Active(first.Id)).Select(r => r.Status));
    }

    [Fact]
    public async Task TheSameStudentCanAttendDifferentEventsButCannotCancelAcrossEvents()
    {
        var a = (await NewEvent()).Id;
        var b = (await NewEvent()).Id;
        var first = await Join(a, "s-01");
        await Join(b, "S-01");
        await Error(await Cancel(b, first.Id), HttpStatusCode.NotFound);
        await Error(await client.GetAsync($"{Path(b)}/{first.Id}"), HttpStatusCode.NotFound);
        Assert.Equal(Confirmed, Assert.Single(await Active(a)).Status);
        Assert.Single(await Active(b));
    }

    [Fact]
    public async Task AllWritesCloseWhenTheEventStarts()
    {
        var item = await NewEvent();
        var student = await Join(item.Id, "S01");
        var previous = factory.Clock.Now;
        try
        {
            factory.Clock.Now = item.StartsAt;
            await Error(await Post(item.Id, "S02"), HttpStatusCode.Conflict, "event_started");
            await Error(await Cancel(item.Id, student.Id), HttpStatusCode.Conflict, "event_started");
            await Error(await client.PutAsJsonAsync($"/api/events/{item.Id}", Details(9)),
                HttpStatusCode.Conflict, "event_started");
            Assert.Single(await Active(item.Id));
        }
        finally
        {
            factory.Clock.Now = previous;
        }
    }

    [Fact]
    public async Task ConcurrentRequestsCannotOverbookTheLastSeat()
    {
        var id = (await NewEvent()).Id;
        var results = await Task.WhenAll(Enumerable.Range(1, 16).Select(i => Join(id, $"S-{i}")));
        Assert.Single(results, r => r.Status == Confirmed);
        Assert.Equal(15, results.Count(r => r.Status == Waiting));
        var active = await Active(id);
        Assert.Equal(16, active.Length);
        Assert.Single(active, r => r.Status == Confirmed);
        await Cancel(id, active[0].Id);
        Assert.Equal(active[1].Id, Assert.Single(await Active(id), r => r.Status == Confirmed).Id);
    }

    [Fact]
    public async Task ConcurrentDuplicatesHaveOneWinnerEvenWhenWaiting()
    {
        var id = (await NewEvent()).Id;
        await Join(id, "A01");
        var results = await Task.WhenAll(Enumerable.Range(1, 8).Select(i => Post(id, i % 2 == 0 ? "st-2" : " ST-2 ")));
        Assert.Single(results, r => r.StatusCode == HttpStatusCode.Created);
        foreach (var duplicate in results.Where(r => r.StatusCode != HttpStatusCode.Created))
            await Error(duplicate, HttpStatusCode.Conflict, "already_registered");
        Assert.Equal(2, (await Active(id)).Length);
    }

    [Fact]
    public async Task TwoCancellationsAndANewStudentKeepTheOriginalQueueOrder()
    {
        var id = (await NewEvent(2)).Id;
        var a = await Join(id, "A01");
        var b = await Join(id, "B02");
        await Join(id, "C03");
        await Join(id, "D04");
        var responses = await Task.WhenAll(Cancel(id, a.Id), Cancel(id, b.Id), Post(id, "E05"));
        Assert.All(responses, response => Assert.True(response.IsSuccessStatusCode));
        var people = await Active(id);
        Assert.Equal(["C03", "D04", "E05"], people.Select(r => r.StudentNumber));
        Assert.Equal([Confirmed, Confirmed, Waiting], people.Select(r => r.Status));
    }

    [Fact]
    public async Task SimultaneousCancellationOfTheSameSeatPromotesOnlyOneStudent()
    {
        var id = (await NewEvent()).Id;
        var a = await Join(id, "A01");
        await Join(id, "B02");
        await Join(id, "C03");
        var results = await Task.WhenAll(Cancel(id, a.Id), Cancel(id, a.Id));
        Assert.Single(results, r => r.StatusCode == HttpStatusCode.NoContent);
        Assert.Single(results, r => r.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal([Confirmed, Waiting], (await Active(id)).Select(r => r.Status));
    }
}
