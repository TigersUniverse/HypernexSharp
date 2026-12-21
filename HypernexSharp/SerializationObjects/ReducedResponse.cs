using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects;

public class ReducedResponse
{
    [JsonIgnore]
    public int StatusCode;
    
    [JsonProperty("success")]
    public bool Success { get; set; }
    
    [JsonProperty("message")]
    public string Message { get; set; } = String.Empty;
}