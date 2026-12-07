using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MyApi.Tests;

public class ApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Live_returns_200()
    {
        var response = await _client.GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Root_returns_app_name()
    {
        var body = await _client.GetFromJsonAsync<RootResponse>("/");

        Assert.NotNull(body);
        Assert.Equal("MyApi", body.App);
    }

    private sealed record RootResponse(string App, string Version);
}
