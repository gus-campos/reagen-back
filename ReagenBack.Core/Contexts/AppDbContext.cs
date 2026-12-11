using System.Reflection;
using Microsoft.EntityFrameworkCore;
using ReagenBack.Core.Contexts.Configurations;
using ReagenBack.Core.Contexts.Conventions;
using ReagenBack.Core.Models;
using ReagenBack.Core.Utils;

namespace ReagenBack.Core.Contexts;

public class AppDbContext(
    DbContextOptions<AppDbContext> options,
    IStructuredHttpContext structuredHttpContext
) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Package> Packages { get; set; } = null!;
    public DbSet<Vial> Vials { get; set; } = null!;
    public DbSet<Reagent> Reagents { get; set; } = null!;
    public DbSet<Size> Sizes { get; set; } = null!;
    public DbSet<Supplier> Suppliers { get; set; } = null!;
    public DbSet<ControlAgency> ControlAgencies { get; set; } = null!;
    public DbSet<FundingSource> FundingSources { get; set; } = null!;
    public DbSet<Laboratory> Laboratories { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // RELATIOSHIPS

        modelBuilder.ApplyConfiguration(new PackageConfiguration());
        modelBuilder.ApplyConfiguration(new VialConfiguration());
        modelBuilder.ApplyConfiguration(new ReagentConfiguration());
        modelBuilder.ApplyConfiguration(new SizeConfiguration());

        ApplyOwnedEntityQueryFilters(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Conventions.Add(_ => new NamedOptionUniqueNameConvention());
    }

    private int? GetCurrentUserId()
    {
        return structuredHttpContext.UserId;
    }

    private void ApplyOwnedEntityQueryFilters(ModelBuilder modelBuilder)
    {
        var method = typeof(AppDbContext).GetMethod(
            nameof(SetOwnedFilter),
            BindingFlags.NonPublic | BindingFlags.Instance
        )!;

        var ownedTypes = modelBuilder
            .Model.GetEntityTypes()
            .Select(e => e.ClrType)
            .Where(t => typeof(IOwnedEntity).IsAssignableFrom(t));

        foreach (var type in ownedTypes)
        {
            method.MakeGenericMethod(type).Invoke(this, [modelBuilder]);
        }
    }

    private void SetOwnedFilter<T>(ModelBuilder modelBuilder)
        where T : class, IOwnedEntity
    {
        modelBuilder.Entity<T>().HasQueryFilter(e => e.UserId == GetCurrentUserId());
        modelBuilder.Entity<T>().Property(e => e.UserId).IsConcurrencyToken();
    }
}
