using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class SearchUser
{   
    [JsonProperty("candidates")]
    public UserData[] Candidates { get; set; } = Array.Empty<UserData>();
}