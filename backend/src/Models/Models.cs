namespace LlmMapsBackend.Models;

// ─── Request Models ──────────────────────────────────────────────

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
    public List<ChatMessage> Context { get; set; } = [];
    public LocationInfo? UserLocation { get; set; }
}

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

// ─── Response Models ─────────────────────────────────────────────

public class ChatResponse
{
    public bool Success { get; set; }
    public string Response { get; set; } = string.Empty;
    public List<Place> Places { get; set; } = [];
    public LocationInfo? UserLocation { get; set; }
}

public class LocationResponse
{
    public bool Success { get; set; }
    public LocationInfo? Location { get; set; }
    public string Ip { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class GeocodeResponse
{
    public bool Success { get; set; }
    public GeocodeResult? Result { get; set; }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Error { get; set; }
    public string Timestamp { get; set; } = DateTime.UtcNow.ToString("o");
}

// ─── Domain Models ───────────────────────────────────────────────

public class Place
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lon { get; set; }
    public string? DisplayName { get; set; }
    public AddressDetail? AddressInfo { get; set; }
    public bool Geocoded { get; set; }
}

public class AddressDetail
{
    public string? Road { get; set; }
    public string? Suburb { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
}

public class LocationInfo
{
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lon { get; set; }
    public string Region { get; set; } = string.Empty;
    public string? CountryCode { get; set; }
    public string? Timezone { get; set; }
    public bool Detected { get; set; }
}

public class GeocodeResult
{
    public double Lat { get; set; }
    public double Lon { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public AddressDetail? Address { get; set; }
    public bool Geocoded { get; set; }
}

// ─── Ollama Models ───────────────────────────────────────────────

public class OllamaChatRequest
{
    public string Model { get; set; } = string.Empty;
    public List<ChatMessage> Messages { get; set; } = [];
    public bool Stream { get; set; } = false;
    public string Format { get; set; } = "json";
    public OllamaOptions? Options { get; set; }
}

public class OllamaOptions
{
    public double Temperature { get; set; } = 0.7;
    public double TopP { get; set; } = 0.9;
}

public class OllamaChatResponse
{
    public ChatMessage Message { get; set; } = new();
}

// ─── LLM Parsed Response ─────────────────────────────────────────

public class LlmPlaceResponse
{
    public List<LlmPlace> Places { get; set; } = [];
    public string Summary { get; set; } = string.Empty;
}

public class LlmPlace
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}

// ─── IP API Models ───────────────────────────────────────────────

public class IpApiResponse
{
    public string Status { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lon { get; set; }
    public string Timezone { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

// ─── Nominatim Models ────────────────────────────────────────────

public class NominatimResult
{
    public string Lat { get; set; } = string.Empty;
    public string Lon { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public NominatimAddress? Address { get; set; }
}

public class NominatimAddress
{
    public string? Road { get; set; }
    public string? Suburb { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
}

// ─── Config Models ───────────────────────────────────────────────

public class OllamaConfig
{
    public string Url { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "llama3.2";
    public int TimeoutSeconds { get; set; } = 60;
    public double Temperature { get; set; } = 0.7;
    public double TopP { get; set; } = 0.9;
}

public class GeocodingConfig
{
    public string NominatimUrl { get; set; } = "https://nominatim.openstreetmap.org";
    public string UserAgent { get; set; } = "LLMMapApp/1.0";
    public int TimeoutMs { get; set; } = 8000;
    public int RateLimitMs { get; set; } = 1000;
    public int MaxRetries { get; set; } = 3;
}

public class IpGeolocationConfig
{
    public string Url { get; set; } = "http://ip-api.com/json";
    public int TimeoutMs { get; set; } = 5000;
}

public class DefaultLocationConfig
{
    public string City { get; set; } = "Jakarta";
    public string Country { get; set; } = "Indonesia";
    public double Lat { get; set; } = -6.2088;
    public double Lon { get; set; } = 106.8456;
    public string Region { get; set; } = "DKI Jakarta";
}

public class RateLimitConfig
{
    public int WindowMinutes { get; set; } = 15;
    public int MaxRequests { get; set; } = 50;
}