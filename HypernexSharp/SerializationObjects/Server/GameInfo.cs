using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Server;

public class GameInfo
{   
    [JsonProperty("engine")]
    public string Engine { get; set; } = String.Empty;
    
    [JsonProperty("version")]
    public string Version { get; set; } = String.Empty;
}