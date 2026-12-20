using HypernexSharp;

HypernexClient api = new HypernexClient();
var response = await api.GetServerInformationAsync();
if (response == null)
{
    Console.WriteLine("Response is null");
    return;
}
if (!response.Success)
{
    Console.WriteLine("Request failed");
    Console.WriteLine(response.Message);
    return;
}
Console.WriteLine($"Is Invite Required: {(response.Result.RequireInvite ? "yes" : "no")}");