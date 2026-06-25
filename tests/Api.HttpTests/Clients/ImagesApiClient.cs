namespace Api.HttpTests.Clients;

using Api.HttpTests.Models;
using RestSharp;
using System.Text.Json;

public class ImagesApiClient
{
    private readonly RestClient _restClient;
    private const string ImagesEndpoint = "/api/images";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ImagesApiClient(string baseUrl = "http://localhost:3000")
    {
        var options = new RestClientOptions(baseUrl)
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
        _restClient = new RestClient(options);
    }

    #region GET Methods

    /// <summary>
    /// Get all images using RestSharp
    /// </summary>
    public async Task<RestResponse> GetImagesAsync()
    {
        var request = new RestRequest(ImagesEndpoint, Method.Get);
        return await _restClient.ExecuteAsync(request);
    }

    /// <summary>
    /// Get images with keyword filter using RestSharp
    /// </summary>
    public async Task<RestResponse> GetImagesWithKeywordAsync(string keyword)
    {
        var request = new RestRequest(ImagesEndpoint, Method.Get);
        request.AddQueryParameter("keyword", keyword);
        return await _restClient.ExecuteAsync(request);
    }

    /// <summary>
    /// Get all images as list using RestSharp
    /// </summary>
    public async Task<List<ImageDto>?> GetImagesAsListAsync()
    {
        var typedResponse = await _restClient.ExecuteAsync<List<ImageDto>>(new RestRequest(ImagesEndpoint, Method.Get));
        if (!typedResponse.IsSuccessful || typedResponse.Data is null)
            return null;

        return typedResponse.Data;
    }

    #endregion

    #region POST Methods

    /// <summary>
    /// Create a new image using RestSharp
    /// </summary>
    public async Task<RestResponse> CreateImageAsync(object imageData)
    {
        var request = new RestRequest(ImagesEndpoint, Method.Post);
        request.AddJsonBody(imageData);
        return await _restClient.ExecuteAsync(request);
    }

    /// <summary>
    /// Create image and get result using RestSharp
    /// </summary>
    public async Task<ImageDto?> CreateImageAndGetResultAsync(object imageData)
    {
        // Use the typed ExecuteAsync to let RestSharp deserialize into ImageDto when possible.
        var request = new RestRequest(ImagesEndpoint, Method.Post);
        request.AddJsonBody(imageData);

        var typedResponse = await _restClient.ExecuteAsync<ImageDto>(request);

        if (typedResponse.IsSuccessful && typedResponse.Data is not null)
            return typedResponse.Data;

        // Fallback: if RestSharp didn't populate Data but returned content, attempt manual deserialization
        if (!typedResponse.IsSuccessful || string.IsNullOrEmpty(typedResponse.Content))
            return null;

        return JsonSerializer.Deserialize<ImageDto>(typedResponse.Content, JsonOptions);
    }

    #endregion

    #region DELETE Methods

    /// <summary>
    /// Delete an image by ID using RestSharp
    /// </summary>
    public async Task<RestResponse> DeleteImageAsync(string imageId)
    {
        var request = new RestRequest(ImagesEndpoint, Method.Delete);
        request.AddQueryParameter("id", imageId);
        return await _restClient.ExecuteAsync(request);
    }

    #endregion

    #region Typed Response Methods (RestSharp v107+)

    /// <summary>
    /// Get images as typed response using RestSharp
    /// </summary>
    public async Task<RestResponse<List<ImageDto>>> GetImagesTypedAsync()
    {
        var request = new RestRequest(ImagesEndpoint, Method.Get);
        return await _restClient.ExecuteAsync<List<ImageDto>>(request);
    }

    /// <summary>
    /// Get filtered images as typed response using RestSharp
    /// </summary>
    public async Task<RestResponse<List<ImageDto>>> GetImagesWithKeywordTypedAsync(string keyword)
    {
        var request = new RestRequest(ImagesEndpoint, Method.Get);
        request.AddQueryParameter("keyword", keyword);
        return await _restClient.ExecuteAsync<List<ImageDto>>(request);
    }

    /// <summary>
    /// Create image and get typed response using RestSharp
    /// </summary>
    public async Task<RestResponse<ImageDto>> CreateImageTypedAsync(object imageData)
    {
        var request = new RestRequest(ImagesEndpoint, Method.Post);
        request.AddJsonBody(imageData);
        return await _restClient.ExecuteAsync<ImageDto>(request);
    }

    #endregion

}
