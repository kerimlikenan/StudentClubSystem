namespace StudentClubSystem.Domain.Events;

public sealed class ClubEvent
{
    public const int MaxCapacity = 10_000;

    public long Id { get; private set; }
    public long ClubId { get; private set; }
    public string Title { get; private set; } = "";
    public string TitleKey { get; private set; } = "";
    public string Venue { get; private set; } = "";
    public DateTimeOffset StartsAt { get; private set; }
    public int Capacity { get; private set; }

    private ClubEvent() { }

    public ClubEvent(long clubId, string title, string venue, DateTimeOffset startsAt,
        int capacity, DateTimeOffset now)
    {
        Rules.PositiveId(clubId);
        ClubId = clubId;
        SetDetails(title, venue, startsAt, capacity, now);
    }

    public void EnsureOpen(DateTimeOffset now)
    {
        if (now >= StartsAt)
            throw new Conflict("event_started", "Tədbir artıq başlayıb. Dəyişiklik etmək olmur.");
    }

    public void Edit(string title, string venue, DateTimeOffset startsAt, int capacity,
        int confirmedCount, DateTimeOffset now)
    {
        EnsureOpen(now);
        if (capacity > 0 && capacity < confirmedCount)
            throw new Conflict("capacity_too_low", "Yer sayı təsdiqlənmiş iştirakçıların sayından az ola bilməz.");

        SetDetails(title, venue, startsAt, capacity, now);
    }

    private void SetDetails(string title, string venue, DateTimeOffset startsAt, int capacity, DateTimeOffset now)
    {
        var cleanTitle = Rules.Text(title, "Tədbirin adı", 150);
        var cleanVenue = Rules.Text(venue, "Məkan", 150);
        if (capacity is < 1 or > MaxCapacity)
            throw new InvalidInput("invalid_capacity", $"Yer sayı 1–{MaxCapacity} aralığında olmalıdır.");

        var utc = startsAt.ToUniversalTime();
        // PostgreSQL vaxtı mikrosaniyə dəqiqliyi ilə saxlayır.
        utc = utc.AddTicks(-(utc.Ticks % TimeSpan.TicksPerMicrosecond));
        if (utc <= now)
            throw new InvalidInput("invalid_start", "Tədbir üçün gələcək tarix seçin.");

        Title = cleanTitle;
        TitleKey = Rules.NameKey(Title);
        Venue = cleanVenue;
        StartsAt = utc;
        Capacity = capacity;
    }
}
