using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReagenBack.Core.Models;

namespace ReagenBack.Core.Contexts.Configurations;

public class SizeConfiguration : IEntityTypeConfiguration<Size>
{
    public void Configure(EntityTypeBuilder<Size> builder)
    {
        builder.HasOne(s => s.Reagent).WithMany().OnDelete(DeleteBehavior.Cascade);

        builder.Property(s => s.Unit).HasConversion<string>().HasMaxLength(20);

        builder.Property(s => s.Dimension).HasConversion<string>().HasMaxLength(20);
    }
}
