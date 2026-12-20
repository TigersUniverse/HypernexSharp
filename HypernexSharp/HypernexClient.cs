using System.Net.Http;
using System.Net.Http.Headers;
using HypernexSharp.SerializationObjects;
using HypernexSharp.SerializationObjects.Avatars;
using HypernexSharp.SerializationObjects.Files;
using HypernexSharp.SerializationObjects.Instances;
using HypernexSharp.SerializationObjects.Moderation;
using HypernexSharp.SerializationObjects.Popularity;
using HypernexSharp.SerializationObjects.Server;
using HypernexSharp.SerializationObjects.Users;
using HypernexSharp.SerializationObjects.Worlds;
using Newtonsoft.Json;

namespace HypernexSharp;


// http clients are IDisposable, it means they get dropped from memory when they are done
public class HypernexClient: IDisposable
{
    private const string API_URL = "https://test.hypernex.dev/"; // All caps var name is standard for const
    private const string API_VERSION = "v2";

    private readonly HttpClient _client = new()
    {
        BaseAddress = new Uri(API_URL),
        Timeout = TimeSpan.FromMinutes(10) // kills the connection after 10 mins no response, throws exception
    };
    
    // Auth Headers
    public void Authorize(string token)
    {
        if(_client.DefaultRequestHeaders.Contains("Authorization")) Unauthorize(); // prevent duplicate Authorization headers
        _client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
    }
    
    public void Unauthorize() => _client.DefaultRequestHeaders.Remove("Authorization");

    #region HTTP Helper Functions

        // HTTP GET method helpers
        private async Task<Response<T>?> GetAsync<T>(string uri) // Can be reused for all GET requests
        {
            string jsonRaw = await _client.GetStringAsync(uri); // await response
            return JsonConvert.DeserializeObject<Response<T>>(jsonRaw); // Deserialize and return data
        }
        private async Task<ReducedResponse?> GetAsyncReduced(string uri) // Can be reused for all GET requests
        {
            string jsonRaw = await _client.GetStringAsync(uri); // await response
            return JsonConvert.DeserializeObject<ReducedResponse>(jsonRaw); // Deserialize and return data
        }
        private async Task<ReducedResponse?> GetAsyncReducedWithXUserTokenHeader(string uri, string xUserToken)
        {
            using HttpRequestMessage request = new(HttpMethod.Get, uri);
            request.Headers.TryAddWithoutValidation("X-User-Token", xUserToken); // one time addition when the function is called
            using HttpResponseMessage response = await _client.SendAsync(request);
            return JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
        }
        
        // HTTP DELETE method helpers
        private async Task<ReducedResponse?> DeleteAsyncReduced<T>(string uri, T data)
        {   
            var dataJson = JsonConvert.SerializeObject(data);
            var buffer = System.Text.Encoding.UTF8.GetBytes(dataJson);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using HttpRequestMessage request = new(HttpMethod.Delete, uri);
            request.Content = byteContent;
            using HttpResponseMessage response = await _client.SendAsync(request);
            return JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
        }
        private async Task<ReducedResponse?> DeleteAsyncReduced(string uri) // Can be reused for all GET requests
        {
            using HttpResponseMessage jsonRaw = await _client.DeleteAsync(uri); // await response
            return JsonConvert.DeserializeObject<ReducedResponse>(await jsonRaw.Content.ReadAsStringAsync()); // Deserialize and return data
        }
        
        // HTTP POST method helpers
        private async Task<Response<T2>?> PostAsync<T1, T2>(string uri, T1 data) // T1 request, T2 Response
        {   
            var dataJson = JsonConvert.SerializeObject(data); // Serialize the Data from the type passed in
            var buffer = System.Text.Encoding.UTF8.GetBytes(dataJson); // converts the string to bytes 
            var byteContent = new ByteArrayContent(buffer); // Puts the bytes into a web request format
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json"); // sets content type header
            using HttpResponseMessage response = await _client.PostAsync(uri, byteContent);    // send da request
            return JsonConvert.DeserializeObject<Response<T2>>(await response.Content.ReadAsStringAsync()); // De Serialize
        }
        private async Task<Response<T>?> PostAsync<T>(string uri)
        {
            using HttpResponseMessage response = await _client.PostAsync(uri, null);
            return JsonConvert.DeserializeObject<Response<T>>(await response.Content.ReadAsStringAsync());
        }
        private async Task<ReducedResponse?> PostAsyncReduced<T>(string uri, T data)
        {   
            var dataJson = JsonConvert.SerializeObject(data);
            var buffer = System.Text.Encoding.UTF8.GetBytes(dataJson);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using HttpResponseMessage response = await _client.PostAsync(uri, byteContent);
            return JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
        }
        private async Task<Response<T>?> PostAsyncFile<T>(string uri, Stream file)
        {   
            using var multipartFormContent = new MultipartFormDataContent();
            multipartFormContent.Add(new StreamContent(file), "file"); // load and add the file
            using HttpResponseMessage response = await _client.PostAsync(uri, multipartFormContent); // Send that jawn over
            return JsonConvert.DeserializeObject<Response<T>>(await response.Content.ReadAsStringAsync()); // Handle response
        }

        // HTTP PUT method helpers
        private async Task<ReducedResponse?> PutAsyncReduced<T>(string uri, T data)
        {   
            var dataJson = JsonConvert.SerializeObject(data);
            var buffer = System.Text.Encoding.UTF8.GetBytes(dataJson);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using HttpResponseMessage response = await _client.PutAsync(uri, byteContent);
            return JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
        }
        private async Task<ReducedResponse?> PutAsyncReduced(string uri)
        {       
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, uri);
            using HttpResponseMessage response = await _client.SendAsync(request);
            return JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
        }

        // HTTP PATCH method helpers
        private async Task<ReducedResponse?> PatchAsyncReduced<T>(string uri, T data)
        {
            var dataJson = JsonConvert.SerializeObject(data);
            var buffer = System.Text.Encoding.UTF8.GetBytes(dataJson);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("PATCH"), uri);
            request.Content = byteContent;
            using HttpResponseMessage response = await _client.SendAsync(request);
            return JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
        }
        private async Task<ReducedResponse?> PatchAsyncReduced(string uri)
        {
            using HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("PATCH"), uri);
            using HttpResponseMessage response = await _client.SendAsync(request);
            return JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
        }

    #endregion
    
    #region Avatars

        public async Task<Response<Search<AssetMeta>>?> SearchAvatar(string name, int page = 1, int itemsPerPage = 25) => // 1 and 25 are OPTIONAL from server defaults
            await GetAsync<Search<AssetMeta>>($"api/{API_VERSION}/avatar?name={name}&page={page}&itemsPerPage={itemsPerPage}");

        public async Task<Response<AssetIdResponse>?> CreateAvatar(AvatarMeta avatarMeta) =>
            await PostAsync<AvatarMeta, AssetIdResponse>($"api/{API_VERSION}/avatar", avatarMeta);

        public async Task<Response<AvatarMeta>?> GetAvatarById(string id) => 
            await GetAsync<AvatarMeta>($"api/{API_VERSION}/avatar/{id}");

        public async Task<ReducedResponse?> UpdateAvatar(string id, AvatarMeta avatarMeta) =>
            await PutAsyncReduced($"api/{API_VERSION}/avatar/{id}", avatarMeta);

        public async Task<ReducedResponse?> RemoveAvatar(string id) =>
            await DeleteAsyncReduced($"api/{API_VERSION}/avatar/{id}");

    #endregion

    #region Files
    
        public async Task<Response<Upload>?> UploadFile(Stream file) =>
            await PostAsyncFile<Upload>($"api/{API_VERSION}/file", file);

    #endregion

    #region Instances

        public async Task<Response<GameServerData>?> RequestInstance(RequestInstance requestInstance) =>
            await PostAsync<RequestInstance, GameServerData>($"api/{API_VERSION}/instance", requestInstance);
    
        public async Task<Response<GameServerData>?> PollInstance(string id) => 
            await GetAsync<GameServerData>($"api/{API_VERSION}/instance/poll/{id}");

        public async Task<Response<GameServerData>?> GetInstance(string id) => 
            await GetAsync<GameServerData>($"api/{API_VERSION}/instance/{id}");

        public async Task<ReducedResponse?> DeleteInstance(string id) => 
            await DeleteAsyncReduced($"api/{API_VERSION}/instance/{id}");

        public async Task<ReducedResponse?> AuthUser(string id, string xUserToken) => 
            await GetAsyncReducedWithXUserTokenHeader($"api/{API_VERSION}/instance/{id}/auth", xUserToken);

        public async Task<ReducedResponse?> BanUser(string id, string userId) =>
            await PutAsyncReduced($"api/{API_VERSION}/instance/{id}/bans/{userId}");
        
        public async Task<ReducedResponse?> UnbanUser(string id, string userId) => 
            await DeleteAsyncReduced($"api/{API_VERSION}/instance/{id}/bans/{userId}");

        public async Task<ReducedResponse?> JoinUser(string id, string userId) =>
            await PutAsyncReduced($"api/{API_VERSION}/instance/{id}/users/{userId}");

        public async Task<ReducedResponse?> KickUser(string id, string userId) => // Delete because it removes user from connected users array 
            await DeleteAsyncReduced($"api/{API_VERSION}/instance/{id}/users/{userId}");

    #endregion

    #region Moderation
        
        public async Task<ReducedResponse?> DeleteAvatar(string id) => 
            await DeleteAsyncReduced($"api/{API_VERSION}/moderate/avatar/{id}");
        
        public async Task<ReducedResponse?> AddBadge(string id, BadgeInfo badgeInfo) =>
            await PatchAsyncReduced($"api/{API_VERSION}/moderate/badge/{id}", badgeInfo);
    
        public async Task<ReducedResponse?> RevokeBadge(string id, BadgeInfo badgeInfo) => 
            await DeleteAsyncReduced($"api/{API_VERSION}/moderate/badge/{id}",  badgeInfo);
    
        public async Task<ReducedResponse?> BanUser(string id, BanUser banUser) =>
            await PutAsyncReduced($"api/{API_VERSION}/moderate/ban/{id}", banUser);

        public async Task<ReducedResponse?> SetRank(string id, RankInfo rankInfo) =>
            await PatchAsyncReduced($"api/{API_VERSION}/moderate/rank/{id}", rankInfo);

        public async Task<ReducedResponse?> WarnUser(string id, WarnUser warnUser) =>
            await PutAsyncReduced($"api/{API_VERSION}/moderate/warn/{id}", warnUser);

        public async Task<ReducedResponse?> DeleteWorld(string id) => 
            await DeleteAsyncReduced($"api/{API_VERSION}/moderate/world/{id}");

    #endregion
    
    #region Popularity
    
        public async Task<Response<PopularInfo[]>?> GetPopularAvatars(int type = 0, int page = 1, int itemsPerPage = 25) => 
            await GetAsync<PopularInfo[]>($"api/{API_VERSION}/popular/avatars?type={type}&page={page}&itemsPerPage={itemsPerPage}");

        public async Task<Response<PopularInfo[]>?> GetPopularWorlds(int type = 0, int page = 1, int itemsPerPage = 25) => 
            await GetAsync<PopularInfo[]>($"api/{API_VERSION}/popular/worlds?type={type}&page={page}&itemsPerPage={itemsPerPage}");

    #endregion

    #region Server
    
        public async Task<Response<ServerInformation>?> GetServerInformationAsync() =>
            await GetAsync<ServerInformation>($"api/{API_VERSION}/server/info");

    #endregion
    
    #region Users
    
        public async Task<Response<Search<UserData>>?> SearchUser(string username, int page = 1, int itemsPerPage = 25) => // 1 and 25 are OPTIONAL from server defaults
            await GetAsync<Search<UserData>>($"api/{API_VERSION}/user?username={username}&page={page}&itemsPerPage={itemsPerPage}");
        
        // TODO Register User // Not in C#

        public async Task<ReducedResponse?> UpdateBio(Bio bio)=>
            await PutAsyncReduced($"api/{API_VERSION}/user/bio", bio);
        
        public async Task<ReducedResponse?> UpdateBio(NewEmail newEmail)=>
            await PatchAsyncReduced($"api/{API_VERSION}/user/email/change", newEmail);

        public async Task<ReducedResponse?> VerifyEmail(string emailToken) => 
            await GetAsyncReduced($"api/{API_VERSION}/user/email/verify?emailToken={emailToken}");

        public async Task<ReducedResponse?> SendEmailVerification() => 
            await GetAsyncReduced($"api/{API_VERSION}/user/email/verify/send");

        public async Task<ReducedResponse?> RemoveFriend(string id) =>
            await DeleteAsyncReduced($"api/{API_VERSION}/user/friends/{id}/remove");
        
        public async Task<ReducedResponse?> SendFriendRequest(string id) =>
            await PatchAsyncReduced($"api/{API_VERSION}/user/friends{id}/request");
        
        public async Task<ReducedResponse?> RespondToFriendRequest(RespondToFriendRequest respondToFriendRequest) =>
            await PatchAsyncReduced($"api/{API_VERSION}/user/friends/respond", respondToFriendRequest);
        
        public async Task<ReducedResponse?> Heartbeat() =>
            await PatchAsyncReduced($"api/{API_VERSION}/user/heartbeat");

        public async Task<ReducedResponse?> InviteUser(string userId, InviteUser inviteUser) =>
            await PostAsyncReduced($"api/{API_VERSION}/user/invite/{userId}", inviteUser);

        // TODO Login  // Not in C#

        public async Task<Response<Mfa>?> Enable2Fa() =>
            await PostAsync<Mfa>($"api/{API_VERSION}/user/mfa");

        public async Task<ReducedResponse?> Disable2Fa() =>
            await DeleteAsyncReduced($"api/{API_VERSION}/user/mfa");
        
        public async Task<ReducedResponse?> Verify2Fa(JwtToken jwtToken) =>
            await PostAsyncReduced($"api/{API_VERSION}/user/mfa/verify", jwtToken);

        // TODO Change Password  // Not in C#
    
        // TODO Send Password Reset     // Not in C#


        public async Task<Response<JwtToken>?> RefreshToken(RefreshToken refreshToken) =>
            await PostAsync<RefreshToken, JwtToken>($"api/{API_VERSION}/user/token/refresh", refreshToken);

        public async Task<ReducedResponse?> RevokeRefreshToken(RevokeRefreshToken revokeRefreshToken) =>
            await PostAsyncReduced($"api/{API_VERSION}/user/token/revoke", revokeRefreshToken);

        public async Task<ReducedResponse?> InvalidateRefreshToken() =>
            await DeleteAsyncReduced($"api/{API_VERSION}/user/token/revoke");
        
        public async Task<ReducedResponse?> BlockUser(string id) =>
            await PatchAsyncReduced($"api/{API_VERSION}/user/{id}/block");

        public async Task<ReducedResponse?> UnblockUser(string id) =>
            await PatchAsyncReduced($"api/{API_VERSION}/user/{id}/unblock");

        public async Task<ReducedResponse?> FollowUser(string id) =>
            await PatchAsyncReduced($"api/{API_VERSION}/user/{id}/follow");
        
        public async Task<ReducedResponse?> UnfollowUser(string id) =>
            await PatchAsyncReduced($"api/{API_VERSION}/user/{id}/unfollow");
        
        public async Task<Response<PrivateUserData>?> GetUserById(string id) => 
            await GetAsync<PrivateUserData>($"api/{API_VERSION}/user/{id}");

    #endregion

    #region Worlds

        public async Task<Response<Search<AssetMeta>>?> SearchWorld(string name, int page = 1, int itemsPerPage = 25) => // 1 and 25 are OPTIONAL from server defaults
            await GetAsync<Search<AssetMeta>>($"api/{API_VERSION}/world?name={name}&page={page}&itemsPerPage={itemsPerPage}");
            
        public async Task<Response<AssetIdResponse>?> CreateWorld(WorldMeta worldMeta) =>
            await PostAsync<WorldMeta, AssetIdResponse>($"api/{API_VERSION}/world", worldMeta);

        public async Task<Response<WorldMeta>?> GetWorldById(string id) => 
            await GetAsync<WorldMeta>($"api/{API_VERSION}/world/{id}");
        
        public async Task<ReducedResponse?> UpdateWorld(string id, WorldMeta worldMeta) =>
            await PutAsyncReduced($"api/{API_VERSION}/world/{id}", worldMeta);

        public async Task<ReducedResponse?> RemoveWorld(string id) =>
            await DeleteAsyncReduced($"api/{API_VERSION}/world/{id}");

    #endregion

    // IDisposable Interface required function
    public void Dispose()
    {
        _client.Dispose(); // when the client object is done, it throws it away for us
    }
}