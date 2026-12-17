using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using RestSharp;
using TestPortal.Framework.Constants;
using TestPortal.Framework.Utils;
using TestPortal.TestPortalTests.Constants;
using TestPortal.TestPortalTests.Models.Api;
using TestPortal.TestPortalTests.Models.RequestModels;
using TestPortal.TestPortalTests.Models.TestModels;
using TestPortal.TestPortalTests.Utils;

namespace TestPortal.TestPortalTests.Services;

public class ReportingWebService : ApiClient
{
    private readonly JsonSerializerSettings jsonSettings = new()
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver()
    };

    public ReportingWebService() : base(Configuration.ProjectConfig.BaseUrl) { }

    public async Task<ApiResponse<string>> GetTokenAsync()
    {
        var url = UrlBuilder.BuildApiUrl(ApiEndpoints.Token, ApiEndpoints.Get);
        var queryParams = new Dictionary<string, string> { { QueryParams.VariantParam, TestDataProvider.TestData.Variant } };
        var response = await PostRawAsync(url, queryParams);
        var apiResponse = new ApiResponse<string>(response);
        apiResponse.SetData(response.Content);
        return apiResponse;
    }

    public async Task<ApiResponse<List<TestObject>>> GetTestsJsonAsync(string projectId)
    {
        var url = UrlBuilder.BuildApiUrl(ApiEndpoints.Test, ApiEndpoints.Get, ApiEndpoints.Json);
        var queryParams = new Dictionary<string, string> { { QueryParams.ProjectIdParam, projectId } };
        var response = await PostRawAsync(url, queryParams);
        var apiResponse = new ApiResponse<List<TestObject>>(response);

        if (response.IsSuccessful && !string.IsNullOrEmpty(response.Content))
        {
            var tests = JsonConvert.DeserializeObject<List<TestObject>>(response.Content, jsonSettings);
            
            if (tests != null && tests.Any())
            {
                apiResponse.SetData(tests);
            }
        }

        return apiResponse;
    }

    public async Task<ApiResponse<long>> PutTestAsync(CreateTestRequest request)
    {
        var url = UrlBuilder.BuildApiUrl(ApiEndpoints.Test, ApiEndpoints.Put);
        var form = new Dictionary<string, string>
        {
            { RequestParams.Sid, request.SID },
            { RequestParams.ProjectName, request.ProjectName },
            { RequestParams.TestName, request.TestName },
            { RequestParams.MethodName, request.MethodName },
            { RequestParams.Env, request.Env }
        };
        var response = await PostFormAsync(url, form);
        var apiResponse = new ApiResponse<long>(response);

        if (response.IsSuccessful && long.TryParse(response.Content, out var testId))
        {
            apiResponse.SetData(testId);
        }

        return apiResponse;
    }

    public async Task<ApiResponse<bool>> PutLogAsync(PutLogRequest request)
    {
        var url = UrlBuilder.BuildApiUrl(ApiEndpoints.Test, ApiEndpoints.Put, ApiEndpoints.Log);
        var form = new Dictionary<string, string>
        {
            { RequestParams.TestIdParam, request.TestId.ToString() },
            { RequestParams.Content, request.Content },
            { RequestParams.IsException, request.IsException.ToString().ToLower() }
        };
        var response = await PostFormAsync(url, form);
        var apiResponse = new ApiResponse<bool>(response);
        apiResponse.SetData(response.IsSuccessful);
        return apiResponse;
    }

    public async Task<ApiResponse<bool>> PutAttachmentAsync(PutAttachmentRequest request)
    {
        var url = UrlBuilder.BuildApiUrl(ApiEndpoints.Test, ApiEndpoints.Put, ApiEndpoints.Attachment);
        var endpoint = $"{url}?{QueryParams.TestId}={request.TestId}";
        var relativePath = endpoint.TrimStart(UrlConstants.UrlSeparator);
        var restRequest = new RestRequest(relativePath, Method.Post);
        restRequest.AddJsonBody(new
        {
            content = request.ContentBase64,
            contentType = request.ContentType
        });
        var response = await restClient.ExecuteAsync(restRequest);
        var apiResponse = new ApiResponse<bool>(response);
        apiResponse.SetData(response.IsSuccessful);
        return apiResponse;
    }
}
