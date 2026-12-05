using System.Net.Http.Json;
using CountryExplorer.Models;

namespace CountryExplorer.Services
{
    public class CountryService
    {
        private readonly HttpClient _httpClient;

        public CountryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Country>> GetCountriesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Country>>(
                "https://countries.dev/countries"
            ) ?? new List<Country>();
        }
    }
}