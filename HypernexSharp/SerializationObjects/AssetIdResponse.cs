using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects;

public class AssetIdResponse
{
    [JsonProperty("assetId")]
    public string AssetId { get; set; } = string.Empty;
}