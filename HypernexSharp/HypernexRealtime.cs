using System.Text;
using Centrifugal.Centrifuge;
using HypernexSharp.SerializationObjects.Server;
using Microsoft.Extensions.Logging;

namespace HypernexSharp;

public class HypernexRealtime : IDisposable
{
    private const string CHAT_PREFIX = "chat";
    
    public string ClientId { get; private set; } = String.Empty;
    public bool Connected { get; private set; }
    
    public Action<string> OnConnected { get; set; } = clientId => { };
    public Action<RealtimeMessageType, string> OnMessage { get; set; } = (type, message) => { };
    public Action<bool, Exception?> OnDisconnect { get; set; } = (isErr, err) => { };

    private CentrifugeClient realtimeClient;
    private HypernexClient client;
    private CentrifugeSubscription? chatSubscription;

    public HypernexRealtime(HypernexClient client, ServerInformation serverInformation, bool connectNow = true, bool subscribeNow = false, ILogger? logger = null)
    {
        this.client = client;
        realtimeClient = new CentrifugeClient($"{serverInformation.CentrifugoServer}?cf_ws_frame_ping_pong=true", new CentrifugeClientOptions
        {
            Headers = new Dictionary<string, string>
            {
                ["Authorization"] = "Bearer " + client.currentToken
            },
            Logger = logger
        });
        realtimeClient.Connected += (_, args) =>
        {
            Connected = true;
            ClientId = args.ClientId;
            OnConnected.Invoke(ClientId);
            if(!subscribeNow) return;
            CreateChatSubscription();
        };
        realtimeClient.Disconnected += (_, args) =>
        {
            Connected = false;
            Console.WriteLine(args.Reason);
            OnDisconnect.Invoke(false, null);
        };
        realtimeClient.Error += (_, args) =>
        {
            Connected = false;
            OnDisconnect.Invoke(true, args.Exception);
        };
        if(!connectNow) return;
        Connect();
    }

    public void Connect()
    {
        if(Connected) return;
        realtimeClient.Connect();
    }

    public void CreateChatSubscription()
    {
        if (chatSubscription != null) return;
        chatSubscription = realtimeClient.NewSubscription($"{CHAT_PREFIX}:{client.userId}");
        chatSubscription.Publication += (_, args) =>
        {
            string[] split = args.Channel.Split(":");
            RealtimeMessageType type = RealtimeMessageType.Unknown;
            switch (split[0].ToLower())
            {
                case "chat":
                    type = RealtimeMessageType.Chat;
                    break;
            }
            OnMessage.Invoke(type, Encoding.UTF8.GetString(args.Data.ToArray()));
        };
        chatSubscription.Subscribe();
    }

    public void Disconnect()
    {
        if(!Connected) return;
        chatSubscription?.Dispose();
        chatSubscription = null;
        realtimeClient.Disconnect();
    }

    public void Dispose()
    {
        Disconnect();
        realtimeClient.Dispose();
    }
}

public enum RealtimeMessageType
{
    Unknown = -1,
    Chat = 0
}