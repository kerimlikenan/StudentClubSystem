namespace StudentClubSystem.Application;

public sealed class NotFound(string resource) : Exception($"{resource} tapılmadı.");
