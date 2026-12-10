using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReagenBack.Core.Models;

namespace ReagenBack.Core.Contexts.Configurations;

public class ReagentConfiguration : IEntityTypeConfiguration<Reagent>
{
    public void Configure(EntityTypeBuilder<Reagent> builder)
    {
        builder.HasOne(r => r.ControlAgency).WithMany().OnDelete(DeleteBehavior.SetNull);
        builder.Navigation(r => r.ControlAgency).AutoInclude();
    }
}