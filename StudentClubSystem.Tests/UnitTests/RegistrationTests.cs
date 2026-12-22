using StudentClubSystem.Domain;
using StudentClubSystem.Domain.Registrations;

namespace StudentClubSystem.Tests.UnitTests;

public class RegistrationTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    [InlineData("A1")]
    [InlineData("abc def")]
    [InlineData("-123")]
    [InlineData("abc-")]
    [InlineData("A--123")]
    [InlineData("10/22")]
    [InlineData("A_12")]
    [InlineData("123456789012345678901")]
    public void InvalidStudentNumberIsRejected(string? number) =>
        Assert.Throws<InvalidInput>(() => new Registration(1, number!, 0, 3));

    [Theory]
    [InlineData(-1, 2)]
    [InlineData(3, 2)]
    [InlineData(0, 0)]
    public void RejectsInconsistentCounts(int count, int capacity) =>
        Assert.Throws<InvalidInput>(() => new Registration(1, "S01", count, capacity));

    [Fact]
    public void AFreeSeatIsConfirmedImmediately()
    {
        var student = new Registration(1, "  st-123  ", 1, 2);
        Assert.Equal("ST-123", student.StudentNumber);
        Assert.Equal(RegistrationStatus.Confirmed, student.Status);
        Assert.Throws<Conflict>(student.Promote);
    }

    [Fact]
    public void AFullEventPlacesTheStudentInTheQueue()
    {
        var student = new Registration(1, "ST-123", 2, 2);
        Assert.Equal(RegistrationStatus.Waiting, student.Status);
        student.Promote();
        Assert.Equal(RegistrationStatus.Confirmed, student.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void CancellationIsFinal(int confirmedCount)
    {
        var student = new Registration(1, "A01", confirmedCount, 1);
        student.Cancel();
        Assert.Equal(RegistrationStatus.Cancelled, student.Status);
        Assert.Throws<Conflict>(student.Cancel);
        Assert.Throws<Conflict>(student.Promote);
    }
}
