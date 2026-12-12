using FluentAssertions;
using ReagenBack.Core.Models;
using ReagenBack.Core.Repositories;
using ReagenBack.Core.Services;
using ReagenBack.Tests.Infrastructure;

namespace ReagenBack.Tests.Integration.Services;

public sealed class UserServiceTests(PostgreSqlFixture database) : PostgreSqlTestBase(database)
{
    [Fact]
    public async Task AddUserAsync_WhenNoUserIsAuthenticated_CreatesUser()
    {
        await using var db = Database.CreateDbContext();
        var service = new UserService(new UserRepository(db), new UserMapper());

        var user = await service.AddUserAsync("provider-1", new UserDto { Name = "Ana" });

        user.Name.Should().Be("Ana");
        (await service.GetUserAsync("provider-1")).Should().NotBeNull();
    }

    [Fact]
    public async Task AddUserAsync_WhenAuthProviderIdAlreadyExists_ThrowsException()
    {
        await using var db = Database.CreateDbContext();
        var service = new UserService(new UserRepository(db), new UserMapper());
        await service.AddUserAsync("provider-1", new UserDto());

        var act = () => service.AddUserAsync("provider-1", new UserDto());

        await act.Should().ThrowAsync<Exception>();
    }
}
