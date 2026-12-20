using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Avatars;

public class AssetIdResult
{
    [JsonProperty("assetId")]
    public string AssetId { get; set; } = string.Empty;
}