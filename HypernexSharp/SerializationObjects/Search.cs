using Newtonsoft.Json;

namespace HypernexSharp.SerializationObjects;

public class Search<T>
{
    [JsonProperty("candidates")] 
    public T[] Candidates { get; set; } = Array.Empty<T>();
    // Use [JsonIgnore] to NOT serialize the property
}