using StudentClubSystem.Domain;
using StudentClubSystem.Domain.Events;

namespace StudentClubSystem.Tests.UnitTests;

public class EventTests
{
    private static readonly DateTimeOffset Now = new(2030, 4, 8, 12, 0, 0, TimeSpan.Zero);
    private static ClubEvent NewEvent(int capacity = 3) => new(1, "Debat", "A-102", Now.AddDays(1), capacity, Now);

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(10001)]
    public void RejectsInvalidCapacity(int capacity) =>
        Assert.Throws<InvalidInput>(() => NewEvent(capacity));

    [Theory]
    [InlineData(1)]
    [InlineData(10000)]
    public void AllowsBoundaryCapacity(int capacity) => Assert.Equal(capacity, NewEvent(capacity).Capacity);

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void RejectsPastAndCurrentTime(int minutes) =>
        Assert.Throws<InvalidInput>(() => new ClubEvent(1, "Görüş", "Zal", Now.AddMinutes(minutes), 5, Now));

    [Fact]
    public void RequiresAClubAndNonEmptyTitleAndVenue()
    {
        var start = Now.AddHours(1);
        Assert.Throws<InvalidInput>(() => new ClubEvent(0, "Film", "Zal", start, 5, Now));
        Assert.Throws<InvalidInput>(() => new ClubEvent(1, " ", "Zal", start, 5, Now));
        Assert.Throws<InvalidInput>(() => new ClubEvent(1, "Film", " ", start, 5, Now));
        Assert.Throws<InvalidInput>(() => new ClubEvent(1, new string('a', 151), "Zal", start, 5, Now));
        Assert.Throws<InvalidInput>(() => new ClubEvent(1, "Film", new string('b', 151), start, 5, Now));
    }

    [Fact]
    public void RegistrationClosesAtTheExactStartAndCannotBeReopenedByEditing()
    {
        var item = NewEvent();
        item.EnsureOpen(item.StartsAt.AddTicks(-1));
        Assert.Throws<Conflict>(() => item.EnsureOpen(item.StartsAt));
        Assert.Throws<Conflict>(() => item.Edit("Yeni", "Zal", Now.AddDays(2), 4, 0, item.StartsAt));
    }

    [Fact]
    public void CapacityCannotDisplaceConfirmedStudents()
    {
        var item = NewEvent();
        Assert.Throws<Conflict>(() => item.Edit("Yeni", "Zal", item.StartsAt, 1, 2, Now));
        Assert.Equal(3, item.Capacity);
        Assert.Equal("Debat", item.Title);
        item.Edit("Yeni", "Zal", item.StartsAt, 2, 2, Now);
        Assert.Equal(2, item.Capacity);
    }
}
