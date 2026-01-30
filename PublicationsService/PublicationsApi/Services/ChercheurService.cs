using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using WebApplication2.Models;

namespace WebApplication2.Services
{
    public class ChercheurService : IChercheurService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ChercheurService> _logger;

        public ChercheurService(HttpClient httpClient, ILogger<ChercheurService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<Chercheur?> GetByIdAsync(long id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/chercheurs/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var chercheur = await response.Content.ReadFromJsonAsync<Chercheur>();
                    return chercheur;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }
                else
                {
                    _logger.LogWarning("Failed to get chercheur {ChercheurId}: {StatusCode}", id, response.StatusCode);
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chercheur {ChercheurId}", id);
                return null;
            }
        }
    }
}
