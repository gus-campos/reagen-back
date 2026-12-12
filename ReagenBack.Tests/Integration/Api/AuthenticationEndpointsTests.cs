using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using ReagenBack.Tests.Infrastructure;

namespace ReagenBack.Tests.Integration.Api;

public sealed class AuthenticationEndpointsTests(PostgreSqlFixture database)
    : PostgreSqlTestBase(database)
{
    [Fact]
    public async Task PostDevAuth_WhenRequestHasNoBearerToken_CreatesUserAndReturnsToken()
    {
        using var factory = new ApiWebApplicationFactory(Database);
        using var client = factory.CreateClient();

        var response = await client.PostAsync("/dev-auth?providerUserId=ana", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<TokenResponse>();

        payload!.Token.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GetSuppliers_WhenRequestHasNoBearerToken_ReturnsUnauthorized()
    {
        using var factory = new ApiWebApplicationFactory(Database);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/suppliers");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private sealed class TokenResponse
    {
        public string Token { get; init; } = string.Empty;
    }
}
