using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace StudentClubSystem.Tests.IntegrationTests;

public sealed class ApiFixture : WebApplicationFactory<Program>
{
    private readonly string database = $"clubs_test_{Guid.NewGuid():N}";
    private readonly NpgsqlConnectionStringBuilder connection = new(
        Environment.GetEnvironmentVariable("CLUB_TEST_DB") ??
        "Host=127.0.0.1;Port=55432;Database=postgres;Username=club;Password=club_local_demo");

    public TestClock Clock { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var testConnection = new NpgsqlConnectionStringBuilder(connection.ConnectionString)
        {
            Database = database,
            Pooling = false
        };
        builder.UseEnvironment("Demo");
        builder.UseSetting("ConnectionStrings:ClubDb", testConnection.ConnectionString);
        builder.ConfigureServices(services => services.AddSingleton<TimeProvider>(Clock));
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await using var admin = new NpgsqlConnection(connection.ConnectionString);
        await admin.OpenAsync();
        // Yalnız bu test dəsti üçün yaradılan təsadüfi adlı bazanı silirik.
        await using var command = new NpgsqlCommand($"DROP DATABASE IF EXISTS {database}", admin);
        await command.ExecuteNonQueryAsync();
    }
}

public sealed class TestClock : TimeProvider
{
    public DateTimeOffset Now { get; set; } = new(2030, 1, 1, 9, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Now;
}
