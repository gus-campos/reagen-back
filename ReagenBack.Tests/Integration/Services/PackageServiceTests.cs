using FluentAssertions;
using ReagenBack.Core.Models;
using ReagenBack.Core.Repositories;
using ReagenBack.Core.Services;
using ReagenBack.Tests.Infrastructure;
using MeasurementUnit = ReagenBack.Core.Models.Unit;

namespace ReagenBack.Tests.Integration.Services;

public sealed class PackageServiceTests(PostgreSqlFixture database) : PostgreSqlTestBase(database)
{
    [Fact(Skip = "Regra ainda não implementada")]
    public async Task AddAsync_WhenPackageSizeBelongsToAnotherReagent_ThrowsException()
    {
        await using var db = Database.CreateDbContext(1);
        var first = await AddReagentAsync(db, Dimension.Mass);
        var second = await AddReagentAsync(db, Dimension.Mass);
        var size = await CreateSizeService(db)
            .AddAsync(
                new SizeCreateDto
                {
                    Amount = 1,
                    Unit = MeasurementUnit.Gram,
                    ReagentId = first.Id,
                }
            );
        var service = CreatePackageService(db);

        var act = () =>
            service.AddAsync(
                new PackageCreateDto
                {
                    Purity = 80,
                    InDate = new DateOnly(2026, 1, 1),
                    ExpireDate = new DateOnly(2026, 2, 1),
                    SizeId = size.Id,
                    ReagentId = second.Id,
                }
            );

        await act.Should().ThrowAsync<Exception>();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task AddAsync_WhenPurityIsOutsideRange_ThrowsException(double purity)
    {
        await using var db = Database.CreateDbContext(1);
        var service = CreatePackageService(db);
        var act = () =>
            service.AddAsync(
                new PackageCreateDto
                {
                    Purity = purity,
                    InDate = new DateOnly(2026, 2, 1),
                    ExpireDate = new DateOnly(2026, 1, 1),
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

    private static PackageService CreatePackageService(Core.Contexts.AppDbContext db) =>
        new(
            new PackageRepository(db),
            new PackageMapper(
                new SizeMapper(),
                new ReagentMapper(new ControlAgencyMapper()),
                new FundingSourceMapper(),
                new SupplierMapper()
            )
        );
}
