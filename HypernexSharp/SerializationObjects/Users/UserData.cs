using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class UserData
{   
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("username")]
    public string UserName { get; set; } = string.Empty;

    [JsonProperty("following")]
    public string[] Following { get; set; } =  Array.Empty<string>();

    [JsonProperty("followers")]
    public string[] Followers { get; set; } = Array.Empty<string>();

    [JsonProperty("badges")]
    public string[] Badges { get; set; } = Array.Empty<string>();

    [JsonProperty("bio")]
    public Bio? Bio { get; set; }
    
    [JsonProperty("rank")]
    public Rank Rank { get; set; }

    [JsonProperty("avatars")]
    public string[] Avatars { get; set; } = Array.Empty<string>();

    [JsonProperty("worlds")]
    public string[] Worlds { get; set; } = Array.Empty<string>();
}

public enum Rank
{
    Guest = 0,
    Incompleter = 1,
    Registered = 2,
    Verified = 3,
    Moderator = 4,
    Admin = 5,
    Owner = 6
}