using System.Text;
using System.Text.Json;
using LlmMapsBackend.Models;

namespace LlmMapsBackend.Services;

public interface IOllamaService
{
    Task<string> ChatAsync(List<ChatMessage> messages);
    Task<bool> CheckHealthAsync();
}

public class OllamaService(
    IHttpClientFactory httpClientFactory,
    IConfiguration config,
    ILogger<OllamaService> logger) : IOllamaService
{
    private readonly OllamaConfig _cfg = config.GetSection("Ollama").Get<OllamaConfig>()!;

    public async Task<string> ChatAsync(List<ChatMessage> messages)
    {
        try
        {
            var client = httpClientFactory.CreateClient("Ollama");

            var payload = new OllamaChatRequest
            {
                Model = _cfg.Model,
                Messages = messages,
                Stream = false,
                Format = "json",
                Options = new OllamaOptions { Temperature = _cfg.Temperature, TopP = _cfg.TopP }
            };

            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            logger.LogDebug("Sending {Count} messages to Ollama model {Model}", messages.Count, _cfg.Model);

            var response = await client.PostAsync("/api/chat",
                new StringContent(json, Encoding.UTF8, "application/json"));

            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<OllamaChatResponse>(body,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            logger.LogDebug("Received response from Ollama");
            return result?.Message.Content ?? string.Empty;
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("Connection refused"))
        {
            throw new InvalidOperationException(
                "Ollama is not running. Please start Ollama service with: ollama serve", ex);
        }
        catch (TaskCanceledException)
        {
            throw new TimeoutException(
                "Ollama request timed out. The model might be loading or the request is too complex.");
        }
    }

    public async Task<bool> CheckHealthAsync()
    {
        try
        {
            var client = httpClientFactory.CreateClient("Ollama");
            var response = await client.GetAsync("/api/tags");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ollama health check failed");
            return false;
        }
    }
}