using System.Net.Http.Json;

namespace ContoPro_kliensterv_strukturaltan.Services
{
    public sealed class ApiClient
    {
        private readonly HttpClient _httpClient = new();

        public async Task<T?> GetAsync<T>(string url)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<T>(url);
            }
            catch
            {
                return default;
            }
        }
    }
}