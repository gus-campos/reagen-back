using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReagenBack.Core.Models;

namespace ReagenBack.Core.Contexts.Configurations;

public class VialConfiguration : IEntityTypeConfiguration<Vial>
{
    public void Configure(EntityTypeBuilder<Vial> builder)
    {
        builder.HasOne(v => v.Package).WithMany().OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(v => v.Laboratory).WithMany().OnDelete(DeleteBehavior.SetNull);

        builder.Navigation(v => v.Package).AutoInclude();
        builder.Navigation(v => v.Laboratory).AutoInclude();
    }
}