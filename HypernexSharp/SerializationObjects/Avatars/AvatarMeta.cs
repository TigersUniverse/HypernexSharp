using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Avatars;

public class AvatarMeta: AssetMeta
{   
    [JsonProperty("builds")] 
    public Build[] Builds { get; set; } =  Array.Empty<Build>();
}