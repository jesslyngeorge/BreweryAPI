using BreweryAPI.Models;

namespace BreweryAPI.External
{
    public class OpenBreweryClient
    {
        private readonly HttpClient _httpClient;

        public OpenBreweryClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<OpenBreweryResponse>> GetBreweriesAsync(
            string search,
            string city,
            string sortBy)
        {
            string url = "https://api.openbrewerydb.org/v1/breweries";

            if (!string.IsNullOrEmpty(search))
            {
                url += $"?by_name={search}";
            }
            else if (!string.IsNullOrEmpty(city))
            {
                url += $"?by_city={city}";
            }

            if (!string.IsNullOrEmpty(sortBy))
            {
                url += url.Contains("?") ? "&" : "?";
                url += $"sort={sortBy}:asc";
            }

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            try
            {
                var result = await response.Content.ReadFromJsonAsync<List<OpenBreweryResponse>>();

                return result ?? new List<OpenBreweryResponse>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JSON parsing error: {ex.Message}");

                return new List<OpenBreweryResponse>();
            }
        }
    }
}