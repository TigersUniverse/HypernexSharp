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
public class HypernexClient(HypernexSettings _settings): IDisposable
{
    internal string userId = String.Empty;
    internal string currentToken = String.Empty;
    private readonly HttpClient _client = new()
    {
        BaseAddress = new Uri(_settings.ApiDomain),
        Timeout = TimeSpan.FromMinutes(10) // kills the connection after 10 mins no response, throws exception
    };
    
    // Auth Headers
    public bool HasAuthorizationHeader() => _client.DefaultRequestHeaders.Contains("Authorization");
    
    public void Authorize(string userId, string token)
    {
        Unauthorize();
        this.userId = userId;
        currentToken = token;
        _client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {token}");
    }

    public void Unauthorize()
    {
        userId = String.Empty;
        currentToken = String.Empty;
        _client.DefaultRequestHeaders.Remove("Authorization");
    }

    #region HTTP Helper Functions

        // HTTP GET method helpers
        private async Task<Response<T>?> GetAsync<T>(string uri) // Can be reused for all GET requests
        {
            using HttpRequestMessage request = new(HttpMethod.Get, uri);
            HttpResponseMessage jsonRaw = await _client.SendAsync(request); // await response
            int code = (int) jsonRaw.StatusCode;
            var r = JsonConvert.DeserializeObject<Response<T>>(await jsonRaw.Content.ReadAsStringAsync()); // Deserialize and return data
            if (r != null) r.StatusCode = code;
            return r;
        }
        
        private async Task<ReducedResponse?> GetAsyncReduced(string uri) // Can be reused for all GET requests
        {
            using HttpRequestMessage request = new(HttpMethod.Get, uri);
            HttpResponseMessage jsonRaw = await _client.SendAsync(request); // await response
            int code = (int) jsonRaw.StatusCode;
            var r = JsonConvert.DeserializeObject<ReducedResponse>(await jsonRaw.Content.ReadAsStringAsync()); // Deserialize and return data
            if (r != null) r.StatusCode = code;
            return r;
        }
        
        private async Task<ReducedResponse?> GetAsyncReducedWithXUserTokenHeader(string uri, string xUserToken)
        {
            using HttpRequestMessage request = new(HttpMethod.Get, uri);
            request.Headers.TryAddWithoutValidation("X-User-Token", xUserToken); // one time addition when the function is called
            using HttpResponseMessage response = await _client.SendAsync(request);
            int code = (int) response.StatusCode;
            var r = JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
            if (r != null) r.StatusCode = code;
            return r;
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
            int code = (int) response.StatusCode;
            var r = JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
            if (r != null) r.StatusCode = code;
            return r;
        }
        private async Task<ReducedResponse?> DeleteAsyncReduced(string uri) // Can be reused for all GET requests
        {
            using HttpResponseMessage jsonRaw = await _client.DeleteAsync(uri); // await response
            int code = (int) jsonRaw.StatusCode;
            var r = JsonConvert.DeserializeObject<ReducedResponse>(await jsonRaw.Content.ReadAsStringAsync()); // Deserialize and return data
            if (r != null) r.StatusCode = code;
            return r;
        }
        
        // HTTP POST method helpers
        private async Task<Response<T2>?> PostAsync<T1, T2>(string uri, T1 data) // T1 request, T2 Response
        {   
            var dataJson = JsonConvert.SerializeObject(data); // Serialize the Data from the type passed in
            var buffer = System.Text.Encoding.UTF8.GetBytes(dataJson); // converts the string to bytes 
            var byteContent = new ByteArrayContent(buffer); // Puts the bytes into a web request format
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json"); // sets content type header
            using HttpResponseMessage response = await _client.PostAsync(uri, byteContent);    // send da request
            int code = (int) response.StatusCode;
            var r = JsonConvert.DeserializeObject<Response<T2>>(await response.Content.ReadAsStringAsync()); // De Serialize
            if (r != null) r.StatusCode = code;
            return r;
        }
        
        private async Task<Response<T>?> PostAsync<T>(string uri)
        {
            using HttpResponseMessage response = await _client.PostAsync(uri, null);
            int code = (int) response.StatusCode;
            var r = JsonConvert.DeserializeObject<Response<T>>(await response.Content.ReadAsStringAsync());
            if (r != null) r.StatusCode = code;
            return r;
        }
        
        private async Task<ReducedResponse?> PostAsyncReduced<T>(string uri, T data)
        {   
            var dataJson = JsonConvert.SerializeObject(data);
            var buffer = System.Text.Encoding.UTF8.GetBytes(dataJson);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using HttpResponseMessage response = await _client.PostAsync(uri, byteContent);
            int code = (int) response.StatusCode;
            var r = JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
            if (r != null) r.StatusCode = code;
            return r;
        }
        
        private async Task<Response<T>?> PostAsyncFile<T>(string uri, Stream file)
        {   
            using var multipartFormContent = new MultipartFormDataContent();
            multipartFormContent.Add(new StreamContent(file), "file"); // load and add the file
            using HttpResponseMessage response = await _client.PostAsync(uri, multipartFormContent); // Send that jawn over
            int code = (int) response.StatusCode;
            var r = JsonConvert.DeserializeObject<Response<T>>(await response.Content.ReadAsStringAsync()); // Handle response
            if (r != null) r.StatusCode = code;
            return r;
        }

        // HTTP PUT method helpers
        private async Task<ReducedResponse?> PutAsyncReduced<T>(string uri, T data)
        {   
            var dataJson = JsonConvert.SerializeObject(data);
            var buffer = System.Text.Encoding.UTF8.GetBytes(dataJson);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            using HttpResponseMessage response = await _client.PutAsync(uri, byteContent);
            int code = (int) response.StatusCode;
            var r = JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
            if (r != null) r.StatusCode = code;
            return r;
        }
        
        private async Task<ReducedResponse?> PutAsyncReduced(string uri)
        {       
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, uri);
            using HttpResponseMessage response = await _client.SendAsync(request);
            int code = (int) response.StatusCode;
            var r = JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
            if (r != null) r.StatusCode = code;
            return r;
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
            int code = (int) response.StatusCode;
            var r = JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
            if (r != null) r.StatusCode = code;
            return r;
        }
        
        private async Task<ReducedResponse?> PatchAsyncReduced(string uri)
        {
            using HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("PATCH"), uri);
            using HttpResponseMessage response = await _client.SendAsync(request);
            int code = (int) response.StatusCode;
            var r = JsonConvert.DeserializeObject<ReducedResponse>(await response.Content.ReadAsStringAsync());
            if (r != null) r.StatusCode = code;
            return r;
        }

    #endregion
    
    #region Avatars

        public async Task<Response<Search<AssetMeta>>?> SearchAvatar(string name, int page = 1, int itemsPerPage = 25) => // 1 and 25 are OPTIONAL from server defaults
            await GetAsync<Search<AssetMeta>>($"api/{_settings.ApiVersion}/avatar?name={name}&page={page}&itemsPerPage={itemsPerPage}");

        public async Task<Response<AssetIdResponse>?> CreateAvatar(AvatarMeta avatarMeta) =>
            await PostAsync<AvatarMeta, AssetIdResponse>($"api/{_settings.ApiVersion}/avatar", avatarMeta);

        public async Task<Response<AvatarMeta>?> GetAvatarById(string id) => 
            await GetAsync<AvatarMeta>($"api/{_settings.ApiVersion}/avatar/{id}");

        public async Task<ReducedResponse?> UpdateAvatar(string id, AvatarMeta avatarMeta) =>
            await PutAsyncReduced($"api/{_settings.ApiVersion}/avatar/{id}", avatarMeta);

        public async Task<ReducedResponse?> RemoveAvatar(string id) =>
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/avatar/{id}");

    #endregion

    #region Files
    
        public async Task<Response<Upload>?> UploadFile(Stream file) =>
            await PostAsyncFile<Upload>($"api/{_settings.ApiVersion}/file", file);

    #endregion

    #region Instances

        public async Task<Response<GameServerData>?> RequestInstance(RequestInstance requestInstance) =>
            await PostAsync<RequestInstance, GameServerData>($"api/{_settings.ApiVersion}/instance", requestInstance);
    
        public async Task<Response<GameServerData>?> PollInstance(string id) => 
            await GetAsync<GameServerData>($"api/{_settings.ApiVersion}/instance/poll/{id}");

        public async Task<Response<ServerScripts[]>?> GetWorldServerScripts(string id, string worldId) =>
            await GetAsync<ServerScripts[]>($"api/{_settings.ApiVersion}/instance/{id}/scripts/{worldId}");

        public async Task<Response<GameServerData>?> GetInstance(string id) => 
            await GetAsync<GameServerData>($"api/{_settings.ApiVersion}/instance/{id}");

        public async Task<ReducedResponse?> DeleteInstance(string id) => 
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/instance/{id}");

        public async Task<ReducedResponse?> AuthUser(string id, string xUserToken) => 
            await GetAsyncReducedWithXUserTokenHeader($"api/{_settings.ApiVersion}/instance/{id}/auth", xUserToken);

        public async Task<ReducedResponse?> BanUser(string id, string userId) =>
            await PutAsyncReduced($"api/{_settings.ApiVersion}/instance/{id}/bans/{userId}");
        
        public async Task<ReducedResponse?> UnbanUser(string id, string userId) => 
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/instance/{id}/bans/{userId}");

        public async Task<ReducedResponse?> JoinUser(string id, string userId) =>
            await PutAsyncReduced($"api/{_settings.ApiVersion}/instance/{id}/users/{userId}");

        public async Task<ReducedResponse?> KickUser(string id, string userId) => // Delete because it removes user from connected users array 
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/instance/{id}/users/{userId}");

    #endregion

    #region Moderation
        
        public async Task<ReducedResponse?> DeleteAvatar(string id) => 
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/moderate/avatar/{id}");
        
        public async Task<ReducedResponse?> AddBadge(string id, BadgeInfo badgeInfo) =>
            await PatchAsyncReduced($"api/{_settings.ApiVersion}/moderate/badge/{id}", badgeInfo);
    
        public async Task<ReducedResponse?> RevokeBadge(string id, BadgeInfo badgeInfo) => 
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/moderate/badge/{id}",  badgeInfo);
    
        public async Task<ReducedResponse?> BanUser(string id, BanUser banUser) =>
            await PutAsyncReduced($"api/{_settings.ApiVersion}/moderate/ban/{id}", banUser);

        public async Task<ReducedResponse?> SetRank(string id, RankInfo rankInfo) =>
            await PatchAsyncReduced($"api/{_settings.ApiVersion}/moderate/rank/{id}", rankInfo);

        public async Task<ReducedResponse?> WarnUser(string id, WarnUser warnUser) =>
            await PutAsyncReduced($"api/{_settings.ApiVersion}/moderate/warn/{id}", warnUser);

        public async Task<ReducedResponse?> DeleteWorld(string id) => 
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/moderate/world/{id}");

    #endregion
    
    #region Popularity
    
        public async Task<Response<PopularInfo[]>?> GetPopularAvatars(int type = 0, int page = 1, int itemsPerPage = 25) => 
            await GetAsync<PopularInfo[]>($"api/{_settings.ApiVersion}/popular/avatars?type={type}&page={page}&itemsPerPage={itemsPerPage}");

        public async Task<Response<PopularInfo[]>?> GetPopularWorlds(int type = 0, int page = 1, int itemsPerPage = 25) => 
            await GetAsync<PopularInfo[]>($"api/{_settings.ApiVersion}/popular/worlds?type={type}&page={page}&itemsPerPage={itemsPerPage}");

    #endregion

    #region Server
    
        public async Task<Response<ServerInformation>?> GetServerInformation() =>
            await GetAsync<ServerInformation>($"api/{_settings.ApiVersion}/server/info");

    #endregion
    
    #region Users
    
        public async Task<Response<Search<UserData>>?> SearchUser(string username, int page = 1, int itemsPerPage = 25) => // 1 and 25 are OPTIONAL from server defaults
            await GetAsync<Search<UserData>>($"api/{_settings.ApiVersion}/user?username={username}&page={page}&itemsPerPage={itemsPerPage}");
        
        // TODO Register User // Not in C#

        public async Task<ReducedResponse?> UpdateBio(Bio bio)=>
            await PutAsyncReduced($"api/{_settings.ApiVersion}/user/bio", bio);
        
        public async Task<ReducedResponse?> UpdateBio(NewEmail newEmail)=>
            await PatchAsyncReduced($"api/{_settings.ApiVersion}/user/email/change", newEmail);

        public async Task<ReducedResponse?> VerifyEmail(string emailToken) => 
            await GetAsyncReduced($"api/{_settings.ApiVersion}/user/email/verify?emailToken={emailToken}");

        public async Task<ReducedResponse?> SendEmailVerification() => 
            await GetAsyncReduced($"api/{_settings.ApiVersion}/user/email/verify/send");

        public async Task<ReducedResponse?> RemoveFriend(string id) =>
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/user/friends/{id}/remove");
        
        public async Task<ReducedResponse?> SendFriendRequest(string id) =>
            await PatchAsyncReduced($"api/{_settings.ApiVersion}/user/friends{id}/request");
        
        public async Task<ReducedResponse?> RespondToFriendRequest(RespondToFriendRequest respondToFriendRequest) =>
            await PatchAsyncReduced($"api/{_settings.ApiVersion}/user/friends/respond", respondToFriendRequest);
        
        public async Task<ReducedResponse?> Heartbeat() =>
            await PatchAsyncReduced($"api/{_settings.ApiVersion}/user/heartbeat");

        public async Task<ReducedResponse?> InviteUser(string userId, InviteUser inviteUser) =>
            await PostAsyncReduced($"api/{_settings.ApiVersion}/user/invite/{userId}", inviteUser);

        // TODO Login  // Not in C#

        public async Task<Response<Mfa>?> Enable2Fa() =>
            await PostAsync<Mfa>($"api/{_settings.ApiVersion}/user/mfa");

        public async Task<ReducedResponse?> Disable2Fa() =>
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/user/mfa");
        
        public async Task<ReducedResponse?> Verify2Fa(JwtToken jwtToken) =>
            await PostAsyncReduced($"api/{_settings.ApiVersion}/user/mfa/verify", jwtToken);

        // TODO Change Password  // Not in C#
    
        // TODO Send Password Reset     // Not in C#


        public async Task<Response<JwtToken>?> RefreshToken(RefreshToken refreshToken) =>
            await PostAsync<RefreshToken, JwtToken>($"api/{_settings.ApiVersion}/user/token/refresh", refreshToken);

        public async Task<ReducedResponse?> RevokeRefreshToken(RevokeRefreshToken revokeRefreshToken) =>
            await PostAsyncReduced($"api/{_settings.ApiVersion}/user/token/revoke", revokeRefreshToken);

        public async Task<ReducedResponse?> InvalidateRefreshToken() =>
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/user/token/revoke");
        
        public async Task<ReducedResponse?> BlockUser(string id) =>
            await PatchAsyncReduced($"api/{_settings.ApiVersion}/user/{id}/block");

        public async Task<ReducedResponse?> UnblockUser(string id) =>
            await PatchAsyncReduced($"api/{_settings.ApiVersion}/user/{id}/unblock");

        public async Task<ReducedResponse?> FollowUser(string id) =>
            await PatchAsyncReduced($"api/{_settings.ApiVersion}/user/{id}/follow");
        
        public async Task<ReducedResponse?> UnfollowUser(string id) =>
            await PatchAsyncReduced($"api/{_settings.ApiVersion}/user/{id}/unfollow");
        
        public async Task<Response<PrivateUserData>?> GetUserById(string id) => 
            await GetAsync<PrivateUserData>($"api/{_settings.ApiVersion}/user/{id}");

    #endregion

    #region Worlds

        public async Task<Response<Search<AssetMeta>>?> SearchWorld(string name, int page = 1, int itemsPerPage = 25) => // 1 and 25 are OPTIONAL from server defaults
            await GetAsync<Search<AssetMeta>>($"api/{_settings.ApiVersion}/world?name={name}&page={page}&itemsPerPage={itemsPerPage}");
            
        public async Task<Response<AssetIdResponse>?> CreateWorld(WorldMeta worldMeta) =>
            await PostAsync<WorldMeta, AssetIdResponse>($"api/{_settings.ApiVersion}/world", worldMeta);

        public async Task<Response<WorldMeta>?> GetWorldById(string id) => 
            await GetAsync<WorldMeta>($"api/{_settings.ApiVersion}/world/{id}");
        
        public async Task<ReducedResponse?> UpdateWorld(string id, WorldMeta worldMeta) =>
            await PutAsyncReduced($"api/{_settings.ApiVersion}/world/{id}", worldMeta);

        public async Task<ReducedResponse?> RemoveWorld(string id) =>
            await DeleteAsyncReduced($"api/{_settings.ApiVersion}/world/{id}");

    #endregion
    
    // IDisposable Interface required function
    public void Dispose()
    {
        _client.Dispose(); // when the client object is done, it throws it away for us
    }
}