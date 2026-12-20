using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class RefreshToken
{
    [JsonProperty("app")] 
    public string App { get; set; } = String.Empty;

    [JsonProperty("userId")] 
    public string UserId { get; set; } = String.Empty;

    [JsonProperty("content")] 
    public string Content { get; set; } = String.Empty;

    [JsonProperty("permissions")]
    public string[] Permissions { get; set; } = Array.Empty<string>();
}