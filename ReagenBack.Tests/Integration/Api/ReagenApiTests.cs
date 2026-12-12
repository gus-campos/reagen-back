// Target: Infra/Api/
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using ReagenBack.Tests.Infrastructure;

namespace ReagenBack.Tests.Integration.Api;

public class ReagentValidationApiTests(PostgreSqlFixture database) : ApiTestBase(database)
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Post_EmptyName_ShouldReturnBadRequest(string name)
    {
        var client = await CreateClientForNewUserAsync();

        var response = await client.PostAsJsonAsync("/api/reagents", new { name, dimension = 0 });

        await AssertNameErrorAsync(response);
    }

    [Fact]
    public async Task Post_NameTooLong_ShouldReturnBadRequest()
    {
        var client = await CreateClientForNewUserAsync();
        var name = new string('a', 201);

        var response = await client.PostAsJsonAsync("/api/reagents", new { name, dimension = 0 });

        await AssertNameErrorAsync(response);
    }

    // Checks that the 400 was caused by the name, not by something else
    private static async Task AssertNameErrorAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.Contains("Name", problem!.Errors.Keys);
    }
}
