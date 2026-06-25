namespace Api.HttpTests.Builders;

using Api.HttpTests.Models;

public class ImageRequestBuilder
{
    private string _title = "Test Image";
    private string _image = "https://example.com/test.jpg";
    private List<string> _keywords = new() { "test" };
    private DateTime _uploadDate = DateTime.UtcNow;

    public ImageRequestBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }

    public ImageRequestBuilder WithImage(string image)
    {
        _image = image;
        return this;
    }

    public ImageRequestBuilder WithKeywords(params string[] keywords)
    {
        _keywords = keywords.ToList();
        return this;
    }

    public ImageRequestBuilder WithUploadDate(DateTime uploadDate)
    {
        _uploadDate = uploadDate;
        return this;
    }

    public ImageRequestBuilder WithRandomTitle()
    {
        _title = $"Test Image {Guid.NewGuid().ToString().Substring(0, 8)}";
        return this;
    }

    public object BuildNew()
    {
        return new
        {
            title = _title,
            image = _image,
            keywords = _keywords,
            uploadDate = _uploadDate
        };
    }

    public static ImageRequestBuilder Default()
    {
        return new ImageRequestBuilder();
    }
}