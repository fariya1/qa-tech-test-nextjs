namespace Api.HttpTests;

using Api.HttpTests.Builders;
using Api.HttpTests.Fixtures;
using Api.HttpTests.Models;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
        
public class ImageApiGetTests : IClassFixture<ApiClientFixture>
{
    private readonly ApiClientFixture _fixture;

    public ImageApiGetTests(ApiClientFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    [Trait("Category", "GET")]
    [Trait("Priority", "High")]
    public async Task GetImages_ReturnsOkStatusCode()
    {
        // Act
        var response = await _fixture.ImagesApiClient.GetImagesAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "GET")]
    [Trait("Priority", "High")]
    public async Task GetImages_ReturnsListOfImages()
    {
        // Act
        var response = await _fixture.ImagesApiClient.GetImagesTypedAsync();

        // Assert
        response.IsSuccessful.Should().BeTrue();
        response.Data.Should().NotBeNull();
        response.Data.Should().BeOfType<List<ImageDto>>();
        response.Data.Should().NotBeEmpty("API should return at least the default images");
    }

    [Fact]
    [Trait("Category", "GET")]
    [Trait("Priority", "High")]
    public async Task GetImages_ReturnsImagesWithValidStructure()
    {
        // Act
        var response = await _fixture.ImagesApiClient.GetImagesTypedAsync();

        // Assert
        response.IsSuccessful.Should().BeTrue();
        response.Data.Should().AllSatisfy(image =>
        {
            image.Id.Should().NotBeEmpty();
            image.Title.Should().NotBeEmpty();
            image.Image.Should().NotBeEmpty();
            image.Keywords.Should().NotBeEmpty();
        });
    }

    [Fact]
    [Trait("Category", "GET")]
    [Trait("Priority", "Medium")]
    public async Task GetImages_WithValidKeyword_ReturnsFilteredResults()
    {
        // Arrange
        const string keyword = "book";

        // Act
        var response = await _fixture.ImagesApiClient.GetImagesWithKeywordTypedAsync(keyword);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.IsSuccessful.Should().BeTrue();
        response.Data.Should().NotBeNull();
        response.Data.Should().AllSatisfy(image =>
        {
            image.Keywords.Should().Contain(k => string.Equals(k, keyword, StringComparison.OrdinalIgnoreCase));
        });
    }

    [Fact]
    [Trait("Category", "GET")]
    [Trait("Priority", "Low")]
    public async Task GetImages_MultipleConsecutiveCalls_ReturnConsistentResults()
    {
        // Act
        var response1 = await _fixture.ImagesApiClient.GetImagesTypedAsync();
        var response2 = await _fixture.ImagesApiClient.GetImagesTypedAsync();

        // Assert
        response1.IsSuccessful.Should().BeTrue();
        response2.IsSuccessful.Should().BeTrue();
        response1.Data.Should().HaveSameCount(response2.Data);
    }
}
