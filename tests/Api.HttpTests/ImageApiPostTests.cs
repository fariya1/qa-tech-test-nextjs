namespace Api.HttpTests;

using Api.HttpTests.Builders;
using Api.HttpTests.Fixtures;
using Api.HttpTests.Models;
using FluentAssertions;
using System;
using System.Net;

public class ImageApiPostTests : IClassFixture<ApiClientFixture>
{
    private readonly ApiClientFixture _fixture;

    public ImageApiPostTests(ApiClientFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    [Trait("Category", "POST")]
    [Trait("Priority", "High")]
    public async Task PostImage_WithValidData_ReturnsCreatedStatusCode()
    {
        // Arrange
        var newImage = ImageRequestBuilder.Default()
            .WithRandomTitle()
            .BuildNew();

        // Act
        var response = await _fixture.ImagesApiClient.CreateImageAsync(newImage);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    [Trait("Category", "POST")]
    [Trait("Priority", "High")]
    public async Task PostImage_WithValidData_ReturnsCreatedImage()
    {
        // Arrange
        var newImage = ImageRequestBuilder.Default()
            .WithRandomTitle()
            .WithImage("https://example.com/valid-image.jpg")
            .WithKeywords("test", "automated")
            .BuildNew();

        // Act
        var response = await _fixture.ImagesApiClient.CreateImageTypedAsync(newImage);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.IsSuccessful.Should().BeTrue();
        response.Data.Should().NotBeNull();
        response.Data!.Id.Should().NotBeEmpty();
    }

    [Fact]
    [Trait("Category", "POST")]
    [Trait("Priority", "High")]
    public async Task PostImage_MissingTitle_ReturnsBadRequest()
    {
        // Arrange
        var incompleteImage = new
        {
            image = "https://example.com/test.jpg",
            keywords = new[] { "test" },
            uploadDate = DateTime.UtcNow
        };

        // Act
        var response = await _fixture.ImagesApiClient.CreateImageAsync(incompleteImage);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    [Trait("Category", "POST")]
    [Trait("Priority", "High")]
    public async Task PostImage_MissingImage_ReturnsBadRequest()
    {
        // Arrange
        var incompleteImage = new
        {
            title = "Test Image",
            keywords = new[] { "test" },
            uploadDate = DateTime.UtcNow
        };

        // Act
        var response = await _fixture.ImagesApiClient.CreateImageAsync(incompleteImage);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    [Trait("Category", "POST")]
    [Trait("Priority", "High")]
    public async Task PostImage_MissingKeywords_ReturnsBadRequest()
    {
        // Arrange
        var incompleteImage = new
        {
            title = "Test Image",
            image = "https://example.com/test.jpg",
            uploadDate = DateTime.UtcNow
        };

        // Act
        var response = await _fixture.ImagesApiClient.CreateImageAsync(incompleteImage);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    [Trait("Category", "POST")]
    [Trait("Priority", "High")]
    public async Task PostImage_MissingUploadDate_ReturnsBadRequest()
    {
        // Arrange
        var incompleteImage = new
        {
            title = "Test Image",
            image = "https://example.com/test.jpg",
            keywords = new[] { "test" }
        };

        // Act
        var response = await _fixture.ImagesApiClient.CreateImageAsync(incompleteImage);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    [Trait("Category", "POST")]
    [Trait("Priority", "Medium")]
    public async Task PostImage_WithMultipleKeywords_CreatesImageSuccessfully()
    {
        // Arrange
        var newImage = ImageRequestBuilder.Default()
            .WithRandomTitle()
            .WithKeywords("keyword1", "keyword2", "keyword3", "keyword4")
            .BuildNew();

        // Act
        var response = await _fixture.ImagesApiClient.CreateImageTypedAsync(newImage);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Data!.Keywords.Should().HaveCount(4);
    }

    [Fact]
    [Trait("Category", "POST")]
    [Trait("Priority", "Medium")]
    public async Task PostImage_GeneratesUniqueId()
    {
        // Arrange
        var image1 = ImageRequestBuilder.Default()
            .WithRandomTitle()
            .BuildNew();

        var image2 = ImageRequestBuilder.Default()
            .WithRandomTitle()
            .BuildNew();

        // Act
        var response1 = await _fixture.ImagesApiClient.CreateImageTypedAsync(image1);
        var response2 = await _fixture.ImagesApiClient.CreateImageTypedAsync(image2);

        // Assert
        response1.Data!.Id.Should().NotBe(response2.Data!.Id);
    }
}
