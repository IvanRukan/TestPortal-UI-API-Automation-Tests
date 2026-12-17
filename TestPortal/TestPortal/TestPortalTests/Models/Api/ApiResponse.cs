using System.Net;
using RestSharp;

namespace TestPortal.TestPortalTests.Models.Api;

public class ApiResponse<T>
{
    public HttpStatusCode StatusCode { get; }
    public string Content { get; }
    public bool IsSuccessful { get; }
    public T? Data { get; private set; }

    public ApiResponse(RestResponse response)
    {
        StatusCode = response.StatusCode;
        Content = response.Content ?? string.Empty;
        IsSuccessful = response.IsSuccessful;
    }

    public void SetData(T? data)
    {
        Data = data;
    }

    public T GetDataOrThrow()
    {
        if (!IsSuccessful)
        {
            throw new Exception($"Request failed with status {StatusCode}: {Content}");
        }

        if (Data == null)
        {
            throw new Exception("Response data is null");
        }

        return Data;
    }
}
