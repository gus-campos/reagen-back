using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;
using ReagenBack.Core.Models;
using ReagenBack.Core.Utils;

namespace ReagenBack.Core.Interceptors;

public class OwnedEntityInterceptor(IStructuredHttpContext httpContext) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        foreach (var reference in Prepare(eventData))
        {
            if (reference.CurrentValue is null) reference.Load();
            AssertReference(reference);
        }

        return result;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        foreach (var reference in Prepare(eventData))
        {
            if (reference.CurrentValue is null) await reference.LoadAsync(ct);
            AssertReference(reference);
        }

        return result;
    }

    // Injeta/valida o UserId e devolve as FKs que precisam ser conferidas
    private List<ReferenceEntry> Prepare(DbContextEventData eventData)
    {
        var context = eventData.Context
            ?? throw new InvalidOperationException("DbContext não disponível.");

        var ownedEntries = context.ChangeTracker.Entries<IOwnedEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        // Só exige usuário quando há entidades com dono sendo alteradas (ex.: criar User não exige)
        if (ownedEntries.Count == 0)
            return [];

        var userId = httpContext.UserId
            ?? throw new UnauthorizedAccessException("Usuário não autenticado.");

        var references = new List<ReferenceEntry>();

        foreach (var entry in ownedEntries)
        {
            var userIdProp = entry.Property(e => e.UserId);

            switch (entry.State)
            {
                case EntityState.Added:
                    // Na criação, injeta o UserId automaticamente
                    userIdProp.CurrentValue = userId;
                    break;

                case EntityState.Modified:
                case EntityState.Deleted:
                    // Na atualização/deleção, o registro já precisa ser do usuário
                    // e o UserId não pode ser trocado
                    if (userIdProp.OriginalValue != userId || userIdProp.CurrentValue != userId)
                        throw new UnauthorizedAccessException("Entidade não pertence ao usuário atual.");
                    break;
            }

            if (entry.State == EntityState.Deleted) continue;

            foreach (var reference in entry.References)
            {
                if (reference.Metadata is not INavigation nav ||
                    !nav.IsOnDependent ||
                    !typeof(IOwnedEntity).IsAssignableFrom(nav.TargetEntityType.ClrType))
                    continue;

                var fkProps = nav.ForeignKey.Properties.Select(p => entry.Property(p.Name)).ToList();

                if (fkProps.Any(p => p.CurrentValue is null)) continue;
                if (entry.State != EntityState.Added && !fkProps.Any(p => p.IsModified)) continue;

                references.Add(reference);
            }
        }

        return references;
    }

    // Load respeita o query filter: entidade de outro usuário não é
    // carregada e CurrentValue fica nulo
    private void AssertReference(ReferenceEntry reference)
    {
        if (reference.CurrentValue is not IOwnedEntity target || target.UserId != httpContext.UserId)
            throw new UnauthorizedAccessException(
                $"Referência inválida em '{reference.Metadata.Name}'.");
    }
}