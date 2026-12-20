using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Popularity;

public class PopularInfo
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;
    
    [JsonProperty("hourly")]
    public int Hourly { get; set; }

    [JsonProperty("daily")]
    public int Daily { get; set; }

    [JsonProperty("weekly")]
    public int Weekly { get; set; }

    [JsonProperty("monthly")]
    public int Monthly { get; set; }

    [JsonProperty("yearly")]
    public int Yearly { get; set; }
}