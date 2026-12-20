using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects.Files;

public class Upload
{
    [JsonProperty("fileId")]
    public string FileId { get; set; } = string.Empty;
}