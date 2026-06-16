using BreweryAPI.Data;
using BreweryAPI.External;
using BreweryAPI.Interfaces;
using BreweryAPI.Models;
using Microsoft.Extensions.Caching.Memory;

namespace BreweryAPI.Services
{
    public class BreweryService : IBreweryService
    {
        private readonly OpenBreweryClient _client;
        private readonly IMemoryCache _cache;
        private readonly ILogger<BreweryService> _logger;
        private readonly AppDbContext _context;

        public async Task<IEnumerable<BreweryDto>> GetBreweriesAsync(
            string? search,
            string? sortBy,
            string? city,
            double? lat,
            double? lng)
        {
            try
            {
                _logger.LogInformation("Fetching breweries with search={search}, city={city}, sortBy={sortBy}", search, city, sortBy);
                string cacheKey = $"breweries_{search}_{city}_{sortBy}";

                if (_cache.TryGetValue(cacheKey, out List<BreweryDto> cachedData))
                {
                    _logger.LogInformation("Returning data from cache");
                    return cachedData;
                }

                _logger.LogInformation("Calling OpenBrewery API");
                var data = await _client.GetBreweriesAsync(search, city, null);

                if (data == null)
                {
                    _logger.LogWarning("No data returned from API");
                    return new List<BreweryDto>();
                }

                var breweries = data.Where(b => b != null)
                .Select(b => new BreweryDto
                {
                    Name = b.name,
                    City = b.city,
                    Phone = b.phone
                }).ToList();

                var breweriesV2 = data.Select(b => new BreweryV2Dto
                {

                    Name = b.name,
                    City = b.city,
                    Phone = b.phone,
                    Latitude = b.Latitude,
                    Longitude = b.Longitude

                }).ToList();


                if (!string.IsNullOrEmpty(search))
                {
                    breweries = breweries
                        .Where(b => b.Name != null &&
                                    b.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                if (!string.IsNullOrEmpty(city))
                {
                    breweries = breweries
                        .Where(b => b.City != null &&
                                    b.City.Equals(city, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                breweries = sortBy?.ToLower() switch
                {
                    "name" => breweries
                        .OrderBy(b => b.Name, StringComparer.OrdinalIgnoreCase)
                        .ToList(),

                    "city" => breweries
                        .OrderBy(b => b.City, StringComparer.OrdinalIgnoreCase)
                        .ToList(),

                    _ => breweries
                };

                foreach (var item in breweries)
                {
                    if (!_context.Breweries.Any(b => b.Name == item.Name))
                    {
                        _context.Breweries.Add(new Brewery
                        {
                            Name = item.Name,
                            City = item.City,
                            Phone = item.Phone
                        });
                    }
                }

                await _context.SaveChangesAsync();

                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
                };

                _cache.Set(cacheKey, breweries, cacheOptions);
                _logger.LogInformation("Data fetched and cached successfully");

                return breweries;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                _logger.LogError(ex, "Error occurred while fetching breweries");

                throw;
            }
        }

        public BreweryService(OpenBreweryClient client, IMemoryCache cache,
            ILogger<BreweryService> logger, AppDbContext context)
        {
            _client = client;
            _cache = cache;
            _logger = logger;
            _context = context;
        }

    }
}