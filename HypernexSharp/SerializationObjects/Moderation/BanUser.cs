using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Moderation;

public class BanUser
{
    [JsonProperty("isBanned")]
    public bool IsBanned { get; set; }

    [JsonProperty("banBegin")]
    public DateTime BanBegin { get; set; }

    [JsonProperty("banEnd")]
    public DateTime BanEnd { get; set; }

    [JsonProperty("banReason")]
    public string BanReason { get; set; } = String.Empty;

    [JsonProperty("banDescription")]
    public string BanDescription { get; set; } = String.Empty;
}