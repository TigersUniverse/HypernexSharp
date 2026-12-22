using HypernexSharp.SerializationObjects;
using HypernexSharp.SerializationObjects.Server;
using HypernexSharp.SerializationObjects.Users;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace HypernexSharp.Tests
{
    internal class Program
    {
        private static HypernexClient client = new HypernexClient(new HypernexSettings());
        private static readonly RefreshToken refreshToken = new RefreshToken
        {
            App = "hypernex.sharp",
            Content = File.ReadAllText("token.txt"),
            Permissions = [RefreshTokenPermissions.FULL_ACCESS]
        };
        private static string token = String.Empty;
        private static HypernexRealtime? realtime;

        private static void PrettyPrint(object? o)
        {
            if (o == null)
            {
                Console.WriteLine("Empty Result");
                return;
            }
            string json = JsonConvert.SerializeObject(o, Formatting.Indented, new StringEnumConverter());
            Console.WriteLine(json);
        }
        
        public static async Task Main(string[] args)
        {
            AppDomain.CurrentDomain.ProcessExit += async (sender, eventArgs) =>
            {
                // Optionally, you could revoke your refresh token if you don't want it to be used again
                /*if (client.HasAuthorizationHeader())
                {
                    await client.RevokeRefreshToken(new RevokeRefreshToken
                    {
                        Content = refreshToken
                    });
                }*/
            };
            await AttemptAuth();
            Console.ReadKey(true);
            realtime?.Dispose();
        }

        private static async Task AttemptAuth()
        {
            Response<ServerInformation>? info = await client.GetServerInformation();
            PrettyPrint(info?.Result);
            Console.WriteLine("Enter your UserId");
            string userId = Console.ReadLine() ?? String.Empty;
            refreshToken.UserId = userId;
            Response<JwtToken>? jwtResponse = await client.RefreshToken(refreshToken);
            PrettyPrint(jwtResponse);
            if (jwtResponse == null || !jwtResponse.Success)
            {
                Console.WriteLine("Invalid Refresh Token!");
                return;
            }
            token = jwtResponse.Result!.Token;
            client.Authorize(userId, token);
            Response<PrivateUserData>? userResponse = await client.GetUserById(userId);
            PrettyPrint(userResponse);
            // TODO: Status code
            if (userResponse == null || !userResponse.Success || userResponse.StatusCode == 206)
            {
                Console.WriteLine("Failed to authenticate! Is your token correct?");
                await AttemptAuth();
                return;
            }
            // since the result is true, we can assume there will be a result
            PrivateUserData localUser = userResponse.Result!;
            Console.WriteLine($"Hello, @{localUser.Username}");
            // send a heartbeat to let the server know we are alive
            // generally, you can ignore the response unless you NEED to know if a heartbeat was sent
            ReducedResponse? heartbeatResponse = await client.Heartbeat();
            PrettyPrint(heartbeatResponse);
            if (info == null)
            {
                Console.WriteLine("Didn't get ServerInformation");
                return;
            }
            // Now, we create a connection to the realtime server
            RealtimeConnection(info.Result!);
        }

        private static void RealtimeConnection(ServerInformation info)
        {
            realtime = new HypernexRealtime(client, info, subscribeNow: true);
            realtime.OnConnected += clientId =>
            {
                Console.WriteLine("Connected with ClientId: " + clientId);
            };
            realtime.OnMessage += (type, message) =>
            {
                Console.WriteLine($"Got MessageType {type} with content: {message}");
            };
            realtime.OnDisconnect += (b, exception) =>
            {
                if (b)
                {
                    Console.WriteLine("Disconnected with Error");
                    Console.WriteLine(exception);
                    return;
                }
                Console.WriteLine("Disconnected normally");
            };
        }
    }
}