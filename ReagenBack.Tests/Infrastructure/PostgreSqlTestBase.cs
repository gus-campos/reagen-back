namespace ReagenBack.Tests.Infrastructure;

[Collection(PostgreSqlCollection.Name)]
public abstract class PostgreSqlTestBase(PostgreSqlFixture database) : IAsyncLifetime
{
    protected PostgreSqlFixture Database { get; } = database;

    public Task InitializeAsync() => Database.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;
}
