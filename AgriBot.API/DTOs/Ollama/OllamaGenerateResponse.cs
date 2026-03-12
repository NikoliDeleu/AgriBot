using System.Text.Json.Serialization;

namespace AgriSense.API.DTOs.Ollama;

public class OllamaGenerateResponse
{
    public string Model { get; set; } = string.Empty;
    
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }
    
    public string Response { get; set; } = string.Empty;
    public bool Done { get; set; }
    
    // Context is an array of integers (token IDs), not an object
    public int[]? Context { get; set; }
    
    // Timing metrics
    [JsonPropertyName("total_duration")]
    public long? TotalDuration { get; set; }
    
    [JsonPropertyName("load_duration")]
    public long? LoadDuration { get; set; }
    
    [JsonPropertyName("prompt_eval_count")]
    public int? PromptEvalCount { get; set; }
    
    [JsonPropertyName("prompt_eval_duration")]
    public long? PromptEvalDuration { get; set; }
    
    [JsonPropertyName("eval_count")]
    public int? EvalCount { get; set; }
    
    [JsonPropertyName("eval_duration")]
    public long? EvalDuration { get; set; }
}
