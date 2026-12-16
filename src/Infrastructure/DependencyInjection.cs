using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TouristItineraries.Application.Experiences;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Infrastructure.Persistence;

namespace TouristItineraries.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IItineraryStore, EfItineraryStore>();
        services.AddScoped<IProposalStore, EfProposalStore>();

        return services;
    }
}
