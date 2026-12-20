using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class RevokeRefreshToken
{
    [JsonProperty("content")]
    public string Content { get; set; } = string.Empty;
}