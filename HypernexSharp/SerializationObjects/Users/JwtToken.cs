using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class JwtToken
{
    [JsonProperty("token")]
    public string Token { get; set; } = string.Empty;
}