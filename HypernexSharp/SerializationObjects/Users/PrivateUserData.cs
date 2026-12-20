using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class PrivateUserData: UserData
{
    [JsonProperty("email")] 
    public string Email { get; set; } = String.Empty;

    [JsonProperty("isEmailVerified")] 
    public bool IsEmailVerified { get; set; }

    [JsonProperty("hasMFA")] 
    public bool HasMfa { get; set; }

    [JsonProperty("age")] 
    public int Age { get; set; }
    
    [JsonProperty("ageVerified")] 
    public bool AgeVerified { get; set; }

    [JsonProperty("ageVerificationInProgress")] 
    public bool AgeVerificationInProgress { get; set; }
    
    [JsonProperty("blockedUsers")]
    public string[] BlockedUsers { get; set; } =  Array.Empty<string>();

    [JsonProperty("friends")]
    public string[] Friends { get; set; } = Array.Empty<string>();
    
    [JsonProperty("friendRequests")]
    public string[] FriendRequests { get; set; } = Array.Empty<string>();

    [JsonProperty("outgoingFriendRequests")]
    public string[] OutgoingFriendRequests { get; set; } = Array.Empty<string>();
}