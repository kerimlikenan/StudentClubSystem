using StudentClubSystem.Domain;
using StudentClubSystem.Domain.Clubs;

namespace StudentClubSystem.Tests.UnitTests;

public class ClubTests
{
    [Fact]
    public void NameIsTrimmedAndDescriptionIsOptional()
    {
        var club = new Club("  Film klubu  ", null);
        Assert.Equal("Film klubu", club.Name);
        Assert.Equal("FİLM KLUBU", club.NameKey);
        Assert.Empty(club.Description);
    }

    [Theory]
    [InlineData("\u200b")]
    [InlineData(null)]
    [InlineData("  ")]
    [InlineData("Film\0klubu")]
    [InlineData("Kino\nklubu")]
    public void InvalidNameIsRejected(string? name) =>
        Assert.Throws<InvalidInput>(() => new Club(name!, null));

    [Fact]
    public void LengthLimitsAreInclusiveAndAnInvalidEditKeepsTheOldName()
    {
        var club = new Club(new string('a', 100), new string('b', 500));
        Assert.Throws<InvalidInput>(() => club.Edit(new string('a', 101), null));
        Assert.Throws<InvalidInput>(() => club.Edit(" şahmat ", new string('b', 501)));
        Assert.Equal(100, club.Name.Length);
        Assert.Equal(500, club.Description.Length);
    }
}
