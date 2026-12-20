using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Moderation;

public class WarnUser
{
    [JsonProperty("isWarned")] 
    public bool IsWarned { get; set; }

    [JsonProperty("timeWarned")] 
    public DateTime TimeWarned { get; set; }

    [JsonProperty("warnReason")] 
    public string WarnReason { get; set; } = String.Empty;

    [JsonProperty("warnDescription")] 
    public string WarnDescription { get; set; } = String.Empty;
}