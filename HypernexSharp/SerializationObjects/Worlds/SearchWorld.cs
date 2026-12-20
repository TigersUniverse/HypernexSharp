using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Worlds;

public class SearchWorld
{
    [JsonProperty("candidates")] 
    public AssetMeta[] Candidates { get; set; } = Array.Empty<AssetMeta>();
    // Use [JsonIgnore] to NOT serialize the property
}