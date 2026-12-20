using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class NewEmail
{
    [JsonProperty("newEmail")]
    public string Email { get; set; } = string.Empty;
}