using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects;

public class AssetMeta
{   
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("ownerId")]
    public string OwnerId { get; set; } = string.Empty;

    [JsonProperty("assetType")]
    public AssetType AssetType { get; set; }
    
    [JsonProperty("publicity")]
    public AssetPublicity Publicity { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;
        
    [JsonProperty("tags")]
    public string[] Tags { get; set; } = Array.Empty<string>();

    [JsonProperty("iconURLs")]
    public string[] IconUrls { get; set; } = Array.Empty<string>();
    
    [JsonProperty("creationDate")]
    public DateTime CreationDate { get; set; }

    [JsonProperty("lastUpdated")]
    public DateTime LastUpdated { get; set; }
}

public enum AssetPublicity
{
    Public = 0,
    OwnerOnly = 1
}

public enum AssetType
{
    Avatar = 0,
    World = 1
}