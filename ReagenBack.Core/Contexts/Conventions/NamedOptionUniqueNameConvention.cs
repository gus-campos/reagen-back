using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using ReagenBack.Core.Models;

namespace ReagenBack.Core.Contexts.Conventions;

public class NamedOptionUniqueNameConvention : IModelFinalizingConvention
{
    public void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context
    )
    {
        var entityTypes = modelBuilder.Metadata.GetEntityTypes().Where(NamedOptionFilter).ToList();

        foreach (var entityType in entityTypes)
        {
            var index = entityType.Builder.HasIndex([
                nameof(NamedOption.UserId),
                nameof(NamedOption.Name),
            ])
                ?? throw new InvalidOperationException(
                    $"Não foi possível criar o índice único de nome em '{entityType.ClrType.Name}'."
                );

            index.IsUnique(true);
        }
    }

    private static bool NamedOptionFilter(IConventionEntityType entityType)
    {
        return entityType.ClrType != typeof(NamedOption)
            && typeof(NamedOption).IsAssignableFrom(entityType.ClrType);
    }
}
