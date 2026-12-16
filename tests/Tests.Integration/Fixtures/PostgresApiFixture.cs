using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TouristItineraries.Api.Auth;
using TouristItineraries.Infrastructure.Persistence;
using Xunit;

namespace TouristItineraries.Tests.Integration.Fixtures;

[CollectionDefinition("Postgres")]
public sealed class PostgresCollection : ICollectionFixture<PostgresApiFixture>;

public sealed class PostgresApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }

    public new Task DisposeAsync() => base.DisposeAsync().AsTask();

    public async Task ResetDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.ExecuteSqlRawAsync("""
            TRUNCATE TABLE experience_proposal_time_slots, experience_proposals,
                itinerary_participation_changes, fixed_stops, itineraries;
            """);
    }

    public async Task<int> CountItinerariesAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.Itineraries.CountAsync();
    }

    public HttpClient CreateClientWithHeaders(string? editorId, string? role)
    {
        var client = CreateClient();
        if (editorId is not null)
        {
            client.DefaultRequestHeaders.Add(HttpContextCurrentUser.EditorIdHeader, editorId);
        }

        if (role is not null)
        {
            client.DefaultRequestHeaders.Add(HttpContextCurrentUser.UserRoleHeader, role);
        }

        return client;
    }
}
