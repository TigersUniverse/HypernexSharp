using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects;

public class Build
{
    [JsonProperty("platform")]
    public Platform Platform { get; set; }

    [JsonProperty("cId")]
    public string CId { get; set; } = string.Empty;

    [JsonProperty("publicKey")]
    public string PublicKey { get; set; } = string.Empty;

    [JsonProperty("privateKey")]
    public string PrivateKey { get; set; } = string.Empty;

    [JsonProperty("hash")]
    public string Hash { get; set; } = string.Empty;
}

public enum Platform
{
    Desktop = 0,
    Mobile = 1
}