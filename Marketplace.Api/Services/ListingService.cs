using Marketplace.Api.Repositories;

namespace Marketplace.Api.Services;

public class ListingService
{
    private readonly ListingRepository _repository;

    public ListingService(ListingRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ListingSummary>> GetAllAsync()
    {
        var listings = await _repository.GetAllAsync();

        return listings.Select(listing => new ListingSummary(
            listing.Id,
            listing.Title,
            listing.Price,
            listing.Status
        )).ToList();
    }
}

public record ListingSummary(
    int Id,
    string Title,
    decimal Price,
    string Status
);