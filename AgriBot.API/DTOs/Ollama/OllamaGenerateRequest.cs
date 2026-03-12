using System.Text.Json.Serialization;

namespace AgriSense.API.DTOs.Ollama;

public class OllamaGenerateRequest
{
    public string Model { get; set; } = "llama3.2:1b";
    public string Prompt { get; set; } = string.Empty;
    public bool Stream { get; set; } = false;
    public OllamaOptions? Options { get; set; }
}

public class OllamaOptions
{
    public double Temperature { get; set; } = 0.7;
    
    [JsonPropertyName("top_k")]
    public int TopK { get; set; } = 40;
    
    [JsonPropertyName("top_p")]
    public double TopP { get; set; } = 0.9;
}
