using Aquality.Selenium.Browsers;
using RestSharp;
using TestPortal.Framework.Constants;
using TestPortal.TestPortalTests.Constants;

namespace TestPortal.Framework.Utils;

public abstract class ApiClient
{
    public readonly RestClient restClient;

    protected ApiClient(string baseUrl)
    {
        var cleanedBaseUrl = baseUrl.TrimEnd(UrlConstants.UrlSeparator);
        restClient = new RestClient($"{cleanedBaseUrl}{UrlConstants.UrlSeparator}");
    }

    protected async Task<RestResponse> PostRawAsync(string endpoint, Dictionary<string, string> queryParams)
    {
        var relativePath = endpoint.TrimStart(UrlConstants.UrlSeparator);
        var request = new RestRequest(relativePath, Method.Post);
        request.AddHeader(KnownHeaders.Accept, ContentTypes.Json);
        AddQueryParameters(request, queryParams);
        var response = await restClient.ExecuteAsync(request);
        AqualityServices.Logger.Info($"POST {relativePath} -> {(int)response.StatusCode}");
        return response;
    }

    protected async Task<RestResponse> PostFormAsync(string endpoint, Dictionary<string, string> formData)
    {
        var relativePath = endpoint.TrimStart(UrlConstants.UrlSeparator);
        var request = new RestRequest(relativePath, Method.Post);
        request.AddHeader(KnownHeaders.ContentType, ContentTypes.FormUrlEncoded);

        foreach (var kv in formData)
        {
            request.AddParameter(kv.Key, kv.Value, ParameterType.GetOrPost);
        }

        var response = await restClient.ExecuteAsync(request);
        AqualityServices.Logger.Info($"POST {relativePath} (form) -> {(int)response.StatusCode}");
        return response;
    }

    private static void AddQueryParameters(RestRequest request, Dictionary<string, string> queryParams)
    {
        if (queryParams == null || queryParams.Count == 0)
        {
            return;
        }

        foreach (var kv in queryParams)
        {
            request.AddQueryParameter(kv.Key, kv.Value ?? string.Empty);
        }
    }
}
