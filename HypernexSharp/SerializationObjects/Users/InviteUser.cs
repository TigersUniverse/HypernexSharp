using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class InviteUser
{
    [JsonProperty("gameServerId")]
    public string GameServerId { get; set; } = String.Empty;

    [JsonProperty("message")]
    public string Message { get; set; } = String.Empty;
}