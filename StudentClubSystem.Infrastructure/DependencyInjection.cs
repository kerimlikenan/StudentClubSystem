using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentClubSystem.Application.Clubs;
using StudentClubSystem.Application.Events;
using StudentClubSystem.Application.Registrations;
using StudentClubSystem.Infrastructure.Data;
using StudentClubSystem.Infrastructure.Repositories;

namespace StudentClubSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ClubDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IClubRepository, ClubRepository>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IRegistrationRepository, RegistrationRepository>();
        services.AddScoped<IEventTransaction, EventTransaction>();
        return services;
    }
}
