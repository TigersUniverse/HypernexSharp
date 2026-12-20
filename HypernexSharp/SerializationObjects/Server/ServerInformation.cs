using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Server;

public class ServerInformation
{
    [JsonProperty("requireInvite")] // Attributes, a way of adding information to a field (metadata)
    public bool RequireInvite { get; set; }
    
    [JsonProperty("centrifugoServer")]
    public string CentrifugoServer { get; set; } = string.Empty;// Always user properties, not Fields (var w/o the get/set)

    [JsonProperty("cdnDomain")]
    public string CdnDomain { get; set; } = string.Empty;

    [JsonProperty("gameInfo")]
    public GameInfo? GameInfo { get; set; } 

    // Use [JsonIgnore] to NOT serialize the property
}