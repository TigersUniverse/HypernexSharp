using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class Mfa
{
    [JsonProperty("secret")]
    public string Secret { get; set; } = string.Empty;

    [JsonProperty("url")]
    public string Url { get; set; } =  string.Empty;
}