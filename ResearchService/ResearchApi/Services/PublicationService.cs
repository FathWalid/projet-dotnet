using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class PublicationService : IPublicationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PublicationService> _logger;

        public PublicationService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<PublicationService> logger)
        {
            _httpClient = httpClientFactory.CreateClient();
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<IEnumerable<PublicationDto>> GetByChercheurIdAsync(long chercheurId)
        {
            try
            {
                var baseUrl = _configuration["WebApplication2:BaseUrl"] ?? "https://localhost:7270";
                var response = await _httpClient.GetAsync($"{baseUrl}/api/publications/researcher/{chercheurId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var jsonDoc = JsonDocument.Parse(jsonString);
                    var publications = new List<PublicationDto>();

                    foreach (var element in jsonDoc.RootElement.EnumerateArray())
                    {
                        var dto = new PublicationDto
                        {
                            Id = element.GetProperty("id").GetInt64(),
                            IdChercheur = element.GetProperty("idChercheur").GetInt64(),
                            PublishedAt = element.GetProperty("publishedAt").GetDateTime(),
                            Title = element.GetProperty("title").GetString() ?? string.Empty
                        };

                        // Déterminer le type et extraire les propriétés spécifiques
                        if (element.TryGetProperty("journal", out var journal))
                        {
                            dto.Type = "Article";
                            dto.Journal = journal.GetString();
                        }
                        else if (element.TryGetProperty("bookTitle", out var bookTitle))
                        {
                            dto.Type = "Chapitre";
                            dto.BookTitle = bookTitle.GetString();
                        }
                        else if (element.TryGetProperty("conference", out var conference))
                        {
                            dto.Type = "Communication";
                            dto.Conference = conference.GetString();
                        }

                        publications.Add(dto);
                    }

                    return publications;
                }
                else
                {
                    _logger.LogWarning("Failed to get publications for chercheur {ChercheurId}: {StatusCode}", chercheurId, response.StatusCode);
                    return new List<PublicationDto>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting publications for chercheur {ChercheurId}", chercheurId);
                return new List<PublicationDto>();
            }
        }

        public async Task<IEnumerable<PublicationDto>> GetAllPublicationsAsync()
        {
            try
            {
                var baseUrl = _configuration["WebApplication2:BaseUrl"] ?? "https://localhost:7270";
                var response = await _httpClient.GetAsync($"{baseUrl}/api/publications");
                
                if (response.IsSuccessStatusCode)
                {
                    var publications = await response.Content.ReadFromJsonAsync<List<PublicationDto>>();
                    return publications ?? new List<PublicationDto>();
                }
                else
                {
                    _logger.LogWarning("Failed to get all publications: {StatusCode}", response.StatusCode);
                    return new List<PublicationDto>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all publications");
                return new List<PublicationDto>();
            }
        }
    }
}
