using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Worlds;

public class ServerScripts
{
    [JsonProperty("language")]
    public Language Language  { get; set; }

    [JsonProperty("cId")]
    public String CId  { get; set; } = String.Empty;

    [JsonProperty("publicKey")]
    public String PublicKey  { get; set; } = String.Empty;

    [JsonProperty("privateKey")] 
    public String PrivateKey { get; set; } = String.Empty;
}

public enum Language
{
    JavaScript  = 0,
    Lua = 1,
    Luau = 2
}