using System.Net;
using System.Net.Http.Json;
using ReagenBack.Tests.Infrastructure;

namespace ReagenBack.Tests.Integration.Api;

public class NamedOptionValidationApiTests(PostgreSqlFixture database) : ApiTestBase(database)
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Post_EmptyName_ShouldReturnBadRequest(string name)
    {
        var client = await CreateClientForNewUserAsync();

        var response = await client.PostAsJsonAsync("/api/suppliers", new { name });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
