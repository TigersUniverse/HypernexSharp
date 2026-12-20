using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Moderation;

public class BadgeInfo
{
    [JsonProperty("badge")]
    public string Badge { get; set; } = String.Empty;
}