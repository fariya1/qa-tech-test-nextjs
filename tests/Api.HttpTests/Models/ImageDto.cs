namespace Api.HttpTests.Models;

public class ImageDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public List<string> Keywords { get; set; } = new();
    public DateTime UploadDate { get; set; }
}
public class CreateImageDto
{
    public string Title { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public List<string> Keywords { get; set; } = new();
    public DateTime UploadDate { get; set; }
}
 