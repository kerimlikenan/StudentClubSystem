namespace StudentClubSystem.Domain.Clubs;

public sealed class Club
{
    public long Id { get; private set; }
    public string Name { get; private set; } = "";
    public string NameKey { get; private set; } = "";
    public string Description { get; private set; } = "";

    private Club() { }

    public Club(string name, string? description) => Edit(name, description);

    public void Edit(string name, string? description)
    {
        var cleanName = Rules.Text(name, "Klubun adı", 100);
        Description = Rules.Text(description, "Açıqlama", 500, required: false);
        Name = cleanName;
        NameKey = Rules.NameKey(Name);
    }
}
