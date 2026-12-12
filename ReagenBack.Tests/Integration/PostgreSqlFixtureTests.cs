using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ReagenBack.Tests.Infrastructure;

namespace ReagenBack.Tests.Integration;

public sealed class PostgreSqlFixtureTests(PostgreSqlFixture database)
    : PostgreSqlTestBase(database)
{
    [Fact]
    public async Task MigrateAsync_WhenFixtureIsInitialized_AppliesMigrations()
    {
        await using var db = Database.CreateDbContext();

        var migrations = await db.Database.GetAppliedMigrationsAsync();

        migrations.Should().Contain("20261211223253_InitialCreate");
        var canConnect = await db.Database.CanConnectAsync();

        canConnect.Should().BeTrue();
    }
}
