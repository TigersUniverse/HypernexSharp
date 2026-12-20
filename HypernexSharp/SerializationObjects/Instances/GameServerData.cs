using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Instances;

public class GameServerData
{ 
    [JsonProperty("status")] 
    public ServerStatus Status { get; set; }
    
    [JsonProperty("gameServerId")] 
    public string GameServerId { get; set; } = String.Empty;
    
    [JsonProperty("token")] 
    public string Token { get; set; } = String.Empty;

    [JsonProperty("worldId")] 
    public string WorldId { get; set; } = String.Empty;
    
    [JsonProperty("instancePublicity")] 
    public Publicity InstancePublicity { get; set; }
    
    [JsonProperty("hostId")] 
    public string HostId { get; set; } = String.Empty;    
    
    [JsonProperty("invitedUsers")]
    public string[] InvitedUsers { get; set; } =  Array.Empty<string>();

    [JsonProperty("connectedUsers")]
    public string[] ConnectedUsers { get; set; } =  Array.Empty<string>();

    [JsonProperty("bannedUsers")]
    public string[] BannedUsers { get; set; } =  Array.Empty<string>();

    [JsonProperty("moderators")]
    public string[] Moderators { get; set; } =  Array.Empty<string>();

    [JsonProperty("ip")] 
    public string Ip { get; set; } = String.Empty;
    
    [JsonProperty("port")] 
    public int Port { get; set; }
}

public enum ServerStatus 
{ 
    Starting = 0,
    Running = 1,
    Stopped = 2
}