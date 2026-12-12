using FluentAssertions;
using ReagenBack.Core.Models;
using ReagenBack.Core.Repositories;
using ReagenBack.Core.Services;
using ReagenBack.Tests.Infrastructure;
using MeasurementUnit = ReagenBack.Core.Models.Unit;

namespace ReagenBack.Tests.Integration.Services;

public sealed class SizeServiceTests(PostgreSqlFixture database) : PostgreSqlTestBase(database)
{
    [Fact]
    public async Task AddAsync_WhenSizeAmountIsNotPositive_ThrowsException()
    {
        await using var db = Database.CreateDbContext(1);
        var service = CreateSizeService(db);

        var act = () =>
            service.AddAsync(
                new SizeCreateDto
                {
                    Amount = 0,
                    Unit = MeasurementUnit.Gram,
                    ReagentId = 1,
                }
            );

        await act.Should().ThrowAsync<Exception>();
    }

    [Fact(Skip = "Regra ainda não implementada")]
    public async Task AddAsync_WhenSizeUnitDoesNotMatchReagentDimension_ThrowsException()
    {
        await using var db = Database.CreateDbContext(1);
        var reagent = await AddReagentAsync(db, Dimension.Mass);
        var service = CreateSizeService(db);

        var act = () =>
            service.AddAsync(
                new SizeCreateDto
                {
                    Amount = 1,
                    Unit = MeasurementUnit.Liter,
                    ReagentId = reagent.Id,
                }
            );

        await act.Should().ThrowAsync<Exception>();
    }

    private static async Task<Reagent> AddReagentAsync(
        Core.Contexts.AppDbContext db,
        Dimension dimension
    )
    {
        var reagent = new Reagent { Name = Guid.NewGuid().ToString(), Dimension = dimension };
        db.Reagents.Add(reagent);
        await db.SaveChangesAsync();
        return reagent;
    }

    private static SizeService CreateSizeService(Core.Contexts.AppDbContext db) =>
        new(new SizeRepository(db), new SizeMapper());
}
