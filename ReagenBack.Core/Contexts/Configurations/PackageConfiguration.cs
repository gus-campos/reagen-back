using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReagenBack.Core.Models;

namespace ReagenBack.Core.Contexts.Configurations;

public class PackageConfiguration : IEntityTypeConfiguration<Package>
{
    public void Configure(EntityTypeBuilder<Package> builder)
    {
        builder.HasOne(p => p.Size).WithMany().OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(p => p.Reagent).WithMany().OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(p => p.FundingSource).WithMany().OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(p => p.Supplier).WithMany().OnDelete(DeleteBehavior.SetNull);

        builder.Navigation(p => p.Reagent).AutoInclude();
        builder.Navigation(p => p.FundingSource).AutoInclude();
        builder.Navigation(p => p.Supplier).AutoInclude();
        builder.Navigation(p => p.Size).AutoInclude();
    }
}