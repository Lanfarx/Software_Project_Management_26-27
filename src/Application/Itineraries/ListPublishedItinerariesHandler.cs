namespace TouristItineraries.Application.Itineraries;

public sealed class ListPublishedItinerariesHandler(IItineraryStore store)
{
    public async Task<PublicCatalogResponse> HandleAsync(CancellationToken cancellationToken)
    {
        var published = await store.ListPublishedAsync(cancellationToken);
        var items = published.Select(PublishedItinerarySummary.FromDomain).ToArray();
        var message = items.Length == 0
            ? "No published itineraries are currently available."
            : null;

        return new PublicCatalogResponse(items, message);
    }
}
