using HypernexSharp.SerializationObjects.Users;
using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Moderation;

public class RankInfo
{
    [JsonProperty("rank")]
    public Rank Rank { get; set; }
}