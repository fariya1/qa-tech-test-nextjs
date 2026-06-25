namespace Api.HttpTests;
using Api.HttpTests.Builders;
using Api.HttpTests.Fixtures;
using Api.HttpTests.Models;
using FluentAssertions;
using System.Collections.Generic;
using System.Net;

public class ImageApiDeleteTests : IClassFixture<ApiClientFixture>
{
    private readonly ApiClientFixture _fixture;

    public ImageApiDeleteTests(ApiClientFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    [Trait("Category", "DELETE")]
    [Trait("Priority", "High")]
    public async Task DeleteImage_WithValidId_ReturnsOkStatusCode()
    {
        // Arrange - Create an image to delete
        var newImage = ImageRequestBuilder.Default()
            .WithRandomTitle()
            .BuildNew();

        var createdImage = await _fixture.ImagesApiClient.CreateImageAndGetResultAsync(newImage);

        // Act
        var deleteResponse = await _fixture.ImagesApiClient.DeleteImageAsync(createdImage!.Id);

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("Category", "DELETE")]
    [Trait("Priority", "High")]
    public async Task DeleteImage_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var invalidId = "non_existent_id_999999";

        // Act
        var response = await _fixture.ImagesApiClient.DeleteImageAsync(invalidId);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    [Trait("Category", "DELETE")]
    [Trait("Priority", "High")]
    public async Task DeleteImage_VerifyImageIsRemoved()
    {
        // Arrange - Create an image
        var newImage = ImageRequestBuilder.Default()
            .WithRandomTitle()
            .BuildNew();

        var createdImage = await _fixture.ImagesApiClient.CreateImageAndGetResultAsync(newImage);
        var imageIdToDelete = createdImage!.Id;

        var imagesBefore = await _fixture.ImagesApiClient.GetImagesAsListAsync();
        var countBefore = imagesBefore!.Count;

        // Act
        await _fixture.ImagesApiClient.DeleteImageAsync(imageIdToDelete);

        // Assert
        var imagesAfter = await _fixture.ImagesApiClient.GetImagesAsListAsync();
        var countAfter = imagesAfter!.Count;

        countAfter.Should().Be(countBefore - 1);
        imagesAfter.Should().NotContain(img => img.Id == imageIdToDelete);
    }

    [Fact]
    [Trait("Category", "DELETE")]
    [Trait("Priority", "Medium")]
    public async Task DeleteImage_CanDeleteMultipleImages()
    {
        // Arrange - Create multiple images
        var imageIds = new List<string>();

        for (int i = 0; i < 3; i++)
        {
            var newImage = ImageRequestBuilder.Default()
                .WithRandomTitle()
                .BuildNew();

            var createdImage = await _fixture.ImagesApiClient.CreateImageAndGetResultAsync(newImage);
            imageIds.Add(createdImage!.Id);
        }

        var imagesBefore = await _fixture.ImagesApiClient.GetImagesAsListAsync();
        var countBefore = imagesBefore!.Count;

        // Act
        foreach (var id in imageIds)
        {
            await _fixture.ImagesApiClient.DeleteImageAsync(id);
        }

        // Assert
        var imagesAfter = await _fixture.ImagesApiClient.GetImagesAsListAsync();
        var countAfter = imagesAfter!.Count;

        countAfter.Should().Be(countBefore - imageIds.Count);
        imagesAfter.Should().NotContain(img => imageIds.Contains(img.Id));
    }

    [Fact]
    [Trait("Category", "DELETE")]
    [Trait("Priority", "Low")]
    public async Task DeleteImage_Idempotency_SecondDeleteReturnsSameStatus()
    {
        // Arrange - Create and delete an image
        var newImage = ImageRequestBuilder.Default()
            .WithRandomTitle()
            .BuildNew();

        var createdImage = await _fixture.ImagesApiClient.CreateImageAndGetResultAsync(newImage);

        // Delete once
        await _fixture.ImagesApiClient.DeleteImageAsync(createdImage!.Id);

        // Act - Try to delete again
        var secondDeleteResponse = await _fixture.ImagesApiClient.DeleteImageAsync(createdImage.Id);

        // Assert
        secondDeleteResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
