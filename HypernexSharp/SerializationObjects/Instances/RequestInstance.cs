using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Instances;

public class RequestInstance
{
    [JsonProperty("publicity")]
    public Publicity Publicity { get; set; }

    [JsonProperty("worldId")]
    public string WorldId { get; set; } = String.Empty;
}