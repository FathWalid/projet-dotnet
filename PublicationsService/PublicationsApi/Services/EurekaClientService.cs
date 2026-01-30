using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace WebApplication2.Services
{
    public class EurekaClientService : IHostedService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EurekaClientService> _logger;
        private Timer? _heartbeatTimer;
        private string? _instanceId;
        private string? _serviceName;
        private string? _serviceUrl;
        private int _port;

        public EurekaClientService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<EurekaClientService> logger)
        {
            _httpClient = httpClientFactory.CreateClient();
            _configuration = configuration;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Eureka Client Service starting...");
            
            _serviceName = _configuration["Eureka:ServiceName"] ?? "publications-service";
            _serviceUrl = _configuration["Eureka:ServiceUrl"] ?? "https://localhost:7270";
            var portStr = _configuration["Eureka:Port"] ?? "7270";
            
            if (int.TryParse(portStr, out var port))
            {
                _port = port;
            }

            await RegisterAsync(_serviceName, _serviceUrl, _port);
            
            // Start heartbeat timer (every 10 seconds - more frequent to avoid renewal threshold issues)
            _heartbeatTimer = new Timer(async _ => 
            {
                if (!string.IsNullOrEmpty(_serviceName) && !string.IsNullOrEmpty(_instanceId))
                {
                    await SendHeartbeatAsync(_serviceName, _instanceId);
                }
            }, null, TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(10));
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Eureka Client Service stopping...");
            _heartbeatTimer?.Change(Timeout.Infinite, 0);
            
            if (!string.IsNullOrEmpty(_serviceName) && !string.IsNullOrEmpty(_instanceId))
            {
                await UnregisterAsync(_serviceName, _instanceId);
            }
        }

        private async Task RegisterAsync(string serviceName, string serviceUrl, int port)
        {
            try
            {
                var eurekaUrl = _configuration["Eureka:ServerUrl"] ?? "http://localhost:8761";
                _instanceId = $"{serviceName}-{Guid.NewGuid()}";
                _serviceName = serviceName;
                _serviceUrl = serviceUrl;
                _port = port;

                var hostName = new Uri(serviceUrl).Host;
                var json = $@"{{
  ""instance"": {{
    ""instanceId"": ""{_instanceId}"",
    ""hostName"": ""{hostName}"",
    ""app"": ""{serviceName.ToUpper()}"",
    ""ipAddr"": ""127.0.0.1"",
    ""status"": ""UP"",
    ""overriddenstatus"": ""UNKNOWN"",
    ""port"": {{
      ""$"": {port},
      ""@enabled"": ""true""
    }},
    ""securePort"": {{
      ""$"": 0,
      ""@enabled"": ""false""
    }},
    ""countryId"": 1,
    ""dataCenterInfo"": {{
      ""@class"": ""com.netflix.appinfo.InstanceInfo$DefaultDataCenterInfo"",
      ""name"": ""MyOwn""
    }},
    ""leaseInfo"": {{
      ""renewalIntervalInSecs"": 10,
      ""durationInSecs"": 30
    }},
    ""metadata"": {{
      ""management.port"": ""{port}""
    }},
    ""homePageUrl"": ""{serviceUrl}/"",
    ""statusPageUrl"": ""{serviceUrl}/health"",
    ""healthCheckUrl"": ""{serviceUrl}/health"",
    ""vipAddress"": ""{serviceName}"",
    ""secureVipAddress"": ""{serviceName}"",
    ""isCoordinatingDiscoveryServer"": false,
    ""lastUpdatedTimestamp"": ""{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}"",
    ""lastDirtyTimestamp"": ""{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}"",
    ""actionType"": ""ADDED""
  }}
}}";

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{eurekaUrl}/eureka/apps/{serviceName.ToUpper()}", content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Service {ServiceName} registered successfully with Eureka. InstanceId: {InstanceId}", 
                        serviceName, _instanceId);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Failed to register service {ServiceName}. Status: {StatusCode}, Error: {Error}", 
                        serviceName, response.StatusCode, errorContent);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering service {ServiceName} with Eureka", serviceName);
            }
        }

        private async Task UnregisterAsync(string serviceName, string instanceId)
        {
            try
            {
                var eurekaUrl = _configuration["Eureka:ServerUrl"] ?? "http://localhost:8761";
                var response = await _httpClient.DeleteAsync($"{eurekaUrl}/eureka/apps/{serviceName.ToUpper()}/{instanceId}");

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Service {ServiceName} unregistered successfully from Eureka", serviceName);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error unregistering service {ServiceName} from Eureka", serviceName);
            }
        }

        private async Task SendHeartbeatAsync(string serviceName, string instanceId)
        {
            try
            {
                var eurekaUrl = _configuration["Eureka:ServerUrl"] ?? "http://localhost:8761";
                var response = await _httpClient.PutAsync($"{eurekaUrl}/eureka/apps/{serviceName.ToUpper()}/{instanceId}", null);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Heartbeat failed for service {ServiceName}. Status: {StatusCode}", 
                        serviceName, response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending heartbeat for service {ServiceName}", serviceName);
            }
        }
    }
}
