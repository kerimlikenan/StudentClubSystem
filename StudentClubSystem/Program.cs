using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Formatting.Json;
using StudentClubSystem.Api;
using StudentClubSystem.Application.Clubs;
using StudentClubSystem.Application.Events;
using StudentClubSystem.Application.Registrations;
using StudentClubSystem.Infrastructure;
using StudentClubSystem.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(log => log
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(new JsonFormatter(renderMessage: true)));

builder.Services.AddControllers().AddJsonOptions(options =>
{
    var json = options.JsonSerializerOptions;
    json.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
    json.NumberHandling = JsonNumberHandling.Strict;
    json.AllowDuplicateProperties = false;
    json.Converters.Add(new JsonStringEnumConverter());
    json.Converters.Add(new OffsetDateTimeConverter());
});
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IClubService, ClubService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IWaitingList, WaitingList>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();

var connection = builder.Configuration.GetConnectionString("ClubDb");
if (string.IsNullOrWhiteSpace(connection))
    throw new InvalidOperationException("ConnectionStrings__ClubDb təyin edilməyib.");

builder.Services.AddInfrastructure(connection);

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClubDbContext>();
    await db.Database.MigrateAsync();
}

app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Demo"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.MapControllers();
app.MapGet("/health", async (ClubDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct)
        ? Results.Ok(new { status = "healthy" })
        : Results.Problem(statusCode: 503, detail: "Baza ilə əlaqə yoxdur."));

app.Run();

public partial class Program { }
