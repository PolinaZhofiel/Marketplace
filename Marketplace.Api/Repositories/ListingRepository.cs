using Marketplace.Api.Data;
using Marketplace.Api.Models;

using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Repositories;

public class ListingRepository
{
    private readonly AppDbContext _context;

    public ListingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Listing>> GetAllAsync()
    {
        return await _context.Listings
            .AsNoTracking()
            .ToListAsync();
    }
}