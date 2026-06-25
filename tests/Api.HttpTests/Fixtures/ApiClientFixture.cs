namespace Api.HttpTests.Fixtures;

using Api.HttpTests.Clients;

public class ApiClientFixture
{
    public ImagesApiClient ImagesApiClient { get; }

    public ApiClientFixture()
    {
        const string baseUrl = "http://localhost:3000";

        ImagesApiClient = new ImagesApiClient(baseUrl);
    }
}
