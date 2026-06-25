namespace Api.HttpTests;

using Api.HttpTests.Builders;
using Api.HttpTests.Fixtures;
using Api.HttpTests.Models;
using FluentAssertions;
using System.Collections.Generic;
using System.Linq;

public class ImageApiIntegrationTests : IClassFixture<ApiClientFixture>
{
    private readonly ApiClientFixture _fixture;

    public ImageApiIntegrationTests(ApiClientFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Priority", "High")]
    public async Task FullWorkflow_CreateFilterAndDelete()
    {
        // Arrange
        const string keyword = "integration-test";
        var newImage = ImageRequestBuilder.Default()
            .WithRandomTitle()
            .WithKeywords(keyword, "workflow")
            .BuildNew();

        // Act - Create image
        var createResponse = await _fixture.ImagesApiClient.CreateImageTypedAsync(newImage);
        var createdImage = createResponse.Data;

        // Act - Filter by keyword
        var filterResponse = await _fixture.ImagesApiClient.GetImagesWithKeywordTypedAsync(keyword);

        // Act - Delete image
        var deleteResponse = await _fixture.ImagesApiClient.DeleteImageAsync(createdImage!.Id);

        // Assert
        createResponse.IsSuccessful.Should().BeTrue();
        filterResponse.IsSuccessful.Should().BeTrue();
        filterResponse.Data.Should().Contain(img => img.Id == createdImage.Id);
        deleteResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);

        // Verify deletion
        var filterAfterDelete = await _fixture.ImagesApiClient.GetImagesWithKeywordTypedAsync(keyword);
        filterAfterDelete.Data.Should().NotContain(img => img.Id == createdImage.Id);
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Priority", "Medium")]
    public async Task BulkCreateAndVerify()
    {
        // Arrange
        var imagesToCreate = Enumerable.Range(1, 5)
            .Select(_ => ImageRequestBuilder.Default()
                .WithRandomTitle()
                .WithKeywords($"bulk-test-{Guid.NewGuid().ToString().Substring(0, 8)}")
                .BuildNew())
            .ToList();

        var createdImageIds = new List<string>();

        // Act - Create multiple images
        foreach (var image in imagesToCreate)
        {
            var response = await _fixture.ImagesApiClient.CreateImageTypedAsync(image);
            createdImageIds.Add(response.Data!.Id);
        }

        // Get all images
        var allImagesResponse = await _fixture.ImagesApiClient.GetImagesTypedAsync();

        // Assert
        createdImageIds.Should().HaveCount(5);
        allImagesResponse.IsSuccessful.Should().BeTrue();
        allImagesResponse.Data.Should().Contain(img => createdImageIds.Contains(img.Id));

        // Cleanup
        foreach (var id in createdImageIds)
        {
            await _fixture.ImagesApiClient.DeleteImageAsync(id);
        }
    }
}
