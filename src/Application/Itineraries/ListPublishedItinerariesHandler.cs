namespace TouristItineraries.Application.Itineraries;

public sealed class ListPublishedItinerariesHandler(IItineraryStore store)
{
    public async Task<PublicCatalogResponse> HandleAsync(CancellationToken cancellationToken)
    {
        var items = await store.ListPublishedAsync(cancellationToken);
        var message = items.Count == 0
            ? "No published itineraries are currently available."
            : null;

        return new PublicCatalogResponse(items, message);
    }
}
