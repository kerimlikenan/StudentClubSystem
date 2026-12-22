namespace StudentClubSystem.Domain.Registrations;

public enum RegistrationStatus { Confirmed, Waiting, Cancelled }

public sealed class Registration
{
    public long Id { get; private set; }
    public long EventId { get; private set; }
    public string StudentNumber { get; private set; } = "";
    public RegistrationStatus Status { get; private set; }

    private Registration() { }

    public Registration(long eventId, string studentNumber, int confirmedCount, int capacity)
    {
        Rules.PositiveId(eventId);
        if (capacity < 1 || confirmedCount < 0 || confirmedCount > capacity)
            throw new InvalidInput("invalid_attendance", "Təsdiqlənmiş iştirakçı sayı yer limitinə uyğun deyil.");

        var number = studentNumber?.Trim() ?? "";
        if (number.Length is < 3 or > 20 || number.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-')
            || number.StartsWith('-') || number.EndsWith('-') || number.Contains("--"))
            throw new InvalidInput("invalid_student_number",
                "Tələbə nömrəsi 3–20 simvol olmalıdır. Latın hərfləri, rəqəmlər və arada tək defis işlədə bilərsiniz.");

        EventId = eventId;
        StudentNumber = number.ToUpperInvariant();
        Status = confirmedCount < capacity ? RegistrationStatus.Confirmed : RegistrationStatus.Waiting;
    }

    public void Promote()
    {
        if (Status != RegistrationStatus.Waiting)
            throw new Conflict("not_waiting", "Yalnız növbədəki tələbəyə yer vermək olar.");

        Status = RegistrationStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
            throw new Conflict("already_cancelled", "Bu qeydiyyat artıq ləğv edilib.");

        Status = RegistrationStatus.Cancelled;
    }
}
