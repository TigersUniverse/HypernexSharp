using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class Bio
{
    [JsonProperty("isPrivateAccount")]
    public bool IsPrivateAccount { get; set; }
    
    [JsonProperty("status")]
    public UserStatus Status { get; set; }

    [JsonProperty("statusText")]
    public string StatusText { get; set; } = String.Empty;
    
    [JsonProperty("description")]
    public string Description { get; set; } = String.Empty;
    
    [JsonProperty("pfpUrl")]
    public string PfpUrl { get; set; } = String.Empty;
    
    [JsonProperty("bannerUrl")]
    public string BannerUrl { get; set; } = String.Empty;
    
    [JsonProperty("displayName")]
    public string DisplayName { get; set; } = String.Empty;
    
    [JsonProperty("pronouns")]
    public Pronouns? Pronouns { get; set; }
}

public enum UserStatus
{
    Offline = 0,
    Online = 1,
    Absent = 2,
    Party = 3,
    DoNotDisturb = 4
}