using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class Login
{
    [JsonProperty("userData")]
    public PrivateUserData? UserData { get; set; }

    [JsonProperty("token")]
    public string Token { get; set; } = string.Empty;

    [JsonProperty("refreshToken")]
    public string RefreshToken { get; set; } =  string.Empty;
}