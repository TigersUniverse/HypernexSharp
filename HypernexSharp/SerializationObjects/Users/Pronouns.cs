using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Users;

public class Pronouns
{
    [JsonProperty("NominativeCase")] 
    public string NominativeCase { get; set; } = string.Empty;

    [JsonProperty("AccusativeCase")] 
    public string AccusativeCase { get; set; } = string.Empty;

    [JsonProperty("ReflexivePronoun")] 
    public string ReflexivePronoun { get; set; } = string.Empty;

    [JsonProperty("IndependentGenitiveCase")]
    public string IndependentGenitiveCase { get; set; } = string.Empty;

    [JsonProperty("DependentGenitiveCase")]
    public string DependentGenitiveCase { get; set; } = string.Empty;

    [JsonProperty("DisplayThree")] 
    public bool DisplayThree { get; set; }

    [JsonProperty("Display")]
    public int[] Display { get; set; } =  Array.Empty<int>();
}