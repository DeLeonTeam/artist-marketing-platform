using System.Net;
using Api.Tests.Infrastructure;

namespace Api.Tests;

[Collection(PostgresCollection.Name)]
public sealed class ApiContractTests(PostgresFixture fixture)
{
    [Fact]
    public async Task Health_ReturnsOkWhenPostgresIsAvailable()
    {
        await using var factory = new ApiFactory(fixture.ConnectionString);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task OpenApi_ContainsHealthEndpoint()
    {
        await using var factory = new ApiFactory(fixture.ConnectionString);
        using var client = factory.CreateClient();

        var document = await client.GetStringAsync("/openapi/v1.json");

        Assert.Contains("\"/health\"", document);
    }
}
