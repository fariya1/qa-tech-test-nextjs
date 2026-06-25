using Api.HttpTests.Fixtures;
using System.Net;

namespace Api.HttpTests;

public sealed class ImagesApiTests : IClassFixture<ApiClientFixture>
{
    private readonly ApiClientFixture _fixture;

    public ImagesApiTests(ApiClientFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetImages_ReturnsSeededImages()
    {
        var response = await _fixture.ImagesApiClient.GetImagesTypedAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var images = response.Data;
        Assert.NotNull(images);
        Assert.Contains(images, image => image.Id == "data_id_1" && image.Title == "Book");
        Assert.Contains(images, image => image.Id == "data_id_2" && image.Title == "Mountains");
        Assert.Contains(images, image => image.Id == "data_id_3" && image.Title == "Coffee");
    }

    [Fact]
    public async Task GetImages_WithKeyword_ReturnsFilteredImages()
    {
        var response = await _fixture.ImagesApiClient.GetImagesWithKeywordTypedAsync("coffee");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var images = response.Data;
        Assert.NotNull(images);

        var image = Assert.Single(images);
        Assert.Equal("Coffee", image.Title);
        Assert.Contains("coffee", image.Keywords);
    }

    [Fact]
    public async Task PostImage_CreatesImage()
    {
        var request = CreateImageRequest("API test created image");

        var response = await _fixture.ImagesApiClient.CreateImageTypedAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var createdImage = response.Data;
        Assert.NotNull(createdImage);
        Assert.False(string.IsNullOrWhiteSpace(createdImage.Id));
        Assert.Equal(request.title, createdImage.Title);
        Assert.Equal(request.image, createdImage.Image);
        Assert.Equal(request.keywords, createdImage.Keywords);
        Assert.Equal(request.uploadDate, createdImage.UploadDate);
    }

    [Fact]
    public async Task DeleteImage_RemovesExistingImage()
    {
        var createResponse = await _fixture.ImagesApiClient.CreateImageTypedAsync(
            CreateImageRequest("API test image to delete"));

        var createdImage = createResponse.Data;
        Assert.NotNull(createdImage);

        var deleteResponse = await _fixture.ImagesApiClient.DeleteImageAsync(createdImage.Id);

        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);

        var getResponse = await _fixture.ImagesApiClient.GetImagesTypedAsync();

        var images = getResponse.Data;
        Assert.NotNull(images);
        Assert.DoesNotContain(images, image => image.Id == createdImage.Id);
    }

    [Fact]
    public async Task DeleteImage_WhenImageDoesNotExist_ReturnsNotFound()
    {
        var response = await _fixture.ImagesApiClient.DeleteImageAsync($"{Guid.NewGuid():N}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static CreateImageDto CreateImageRequest(string title)
    {
        return new CreateImageDto(
            title,
            "https://example.com/api-test-image.png",
            new List<string> { "api-test", "restsharp" },
            new DateTime(2026, 6, 25, 0, 0, 0, DateTimeKind.Utc));
    }

    private sealed record CreateImageDto(
        string title,
        string image,
        List<string> keywords,
        DateTime uploadDate);
}
