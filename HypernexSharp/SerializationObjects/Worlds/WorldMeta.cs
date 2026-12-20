using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Worlds;

public class WorldMeta: AssetMeta
{   
    [JsonProperty("serverScripts")] 
    public ServerScripts[] ServerScripts { get; set; } =  Array.Empty<ServerScripts>();

    [JsonProperty("builds")] 
    public Build[] Builds { get; set; } =  Array.Empty<Build>();
}