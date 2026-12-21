using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects;

public class Response<T>
{
    [JsonIgnore]
    public int StatusCode;
    
    [JsonProperty("success")]
    public bool Success { get; set; }
    
    [JsonProperty("message")]
    public string Message { get; set; } =  string.Empty;
    
    [JsonProperty("result")]
    public T? Result { get; set; }
}