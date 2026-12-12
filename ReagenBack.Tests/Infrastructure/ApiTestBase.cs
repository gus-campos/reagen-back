using Microsoft.Extensions.DependencyInjection;
using ReagenBack.Core.Contexts;
using ReagenBack.Core.Models;

namespace ReagenBack.Tests.Infrastructure;

public abstract class ApiTestBase(PostgreSqlFixture database)
    : PostgreSqlTestBase(database),
        IDisposable
{
    protected ApiWebApplicationFactory Factory { get; } = new(database);

    // Each call creates a different user, so tests don't share data
    protected async Task<HttpClient> CreateClientForNewUserAsync()
    {
        var providerId = Guid.NewGuid().ToString();

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.Users.Add(new User { AuthProviderId = providerId });
        await db.SaveChangesAsync();

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, providerId);

        return client;
    }

    public void Dispose() => Factory.Dispose();
}
