using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using ReagenBack.Core.Models;

namespace ReagenBack.Core.Contexts.Conventions;

public class NamedOptionUniqueNameConvention : IModelFinalizingConvention
{
    public void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context)
    {
        foreach (var entityType in modelBuilder.Metadata.GetEntityTypes().ToList())
        {
            if (entityType.BaseType != null ||
                !typeof(NamedOption).IsAssignableFrom(entityType.ClrType))
                continue;

            entityType.Builder
                .HasIndex([nameof(NamedOption.UserId), nameof(NamedOption.Name)])
                ?.IsUnique(true);
        }
    }
}