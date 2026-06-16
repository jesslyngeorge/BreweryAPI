using BreweryAPI.Models;

namespace BreweryAPI.Interfaces
{
    public interface IBreweryService
    {
        Task<IEnumerable<BreweryDto>> GetBreweriesAsync(
            string? search,
            string? sortBy,
            string? city,
            double? lat,
            double? lng);
    }
}