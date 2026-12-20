using HypernexSharp.SerializationObjects.Moderation;
using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class RefreshTokenBad
{
    [JsonProperty("warnStatus")]
    public WarnUser? WarnStatus { get; set; }
    
    [JsonProperty("banStatus")]
    public BanUser? BanStatus { get; set; }
}