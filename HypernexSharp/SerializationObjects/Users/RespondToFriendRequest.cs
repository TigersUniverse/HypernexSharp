using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class RespondToFriendRequest
{
    [JsonProperty("userId")]
    public string UserId { get; set; } = string.Empty;
    
    [JsonProperty("accept")]
    public bool Accept { get; set; }
}