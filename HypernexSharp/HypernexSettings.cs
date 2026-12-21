namespace HypernexSharp;

public class HypernexSettings
{
    public string ApiDomain { get; } = "https://" +
#if DEBUG
        "test.hypernex.dev";
#else
        "play.hypernex.dev";
#endif

    public string ApiVersion { get; } = "v2";
}