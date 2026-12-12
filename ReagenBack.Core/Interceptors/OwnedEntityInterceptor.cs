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
        DbContextEventData eventData,
        InterceptionResult<int> result
    )
    {
        // Com async: false nada fica pendente, então não há bloqueio
        ValidateAsync(eventData, async: false, CancellationToken.None).GetAwaiter().GetResult();
        return result;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken ct = default
    )
    {
        await ValidateAsync(eventData, async: true, ct);
        return result;
    }

    private async ValueTask ValidateAsync(
        DbContextEventData eventData,
        bool async,
        CancellationToken ct
    )
    {
        var entries = GetChangedOwnedEntries(eventData);

        if (entries.Count == 0)
            return;

        var userId = GetCurrentUserId();

        var referencesToValidate = AssertOwnershipAndGetReferences(entries, userId);

        foreach (var reference in referencesToValidate)
        {
            if (reference.CurrentValue is null)
            {
                if (async)
                    await reference.LoadAsync(ct);
                else
                    reference.Load();
            }

            if (IsResolvedAndOwned(reference, userId))
                continue;

            var query = QueryForAnyUser(reference);
            var exists = async ? await query.AnyAsync(ct) : query.Any();

            // FK inexistente passa: não é trabalho deste interceptor
            if (exists)
                throw InvalidReference(reference);
        }
    }

    private static List<EntityEntry<IOwnedEntity>> GetChangedOwnedEntries(
        DbContextEventData eventData
    )
    {
        var context = eventData.Context
            ?? throw new InvalidOperationException("DbContext não disponível.");

        return context
            .ChangeTracker.Entries<IOwnedEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();
    }

    private static List<ReferenceEntry> AssertOwnershipAndGetReferences(
        List<EntityEntry<IOwnedEntity>> entries,
        int userId
    )
    {
        List<ReferenceEntry> references = [];

        foreach (var entry in entries)
        {
            ApplyAssertOwner(entry, userId);

            if (entry.State != EntityState.Deleted)
                references.AddRange(GetReferencesToValidate(entry));
        }

        return references;
    }

    private static void ApplyAssertOwner(EntityEntry<IOwnedEntity> entry, int userId)
    {
        var userIdProp = entry.Property(e => e.UserId);

        if (entry.State == EntityState.Added)
        {
            userIdProp.CurrentValue = userId;
            return;
        }

        if (userIdProp.OriginalValue != userId || userIdProp.CurrentValue != userId)
            throw new UnauthorizedAccessException("Entidade não pertence ao usuário atual.");
    }

    private static IEnumerable<ReferenceEntry> GetReferencesToValidate(EntityEntry entry)
    {
        return entry.References.Where(reference =>
            PointsToOwnedEntity(reference) && HasForeignKeyToCheck(entry, reference)
        );
    }

    private static bool PointsToOwnedEntity(ReferenceEntry reference)
    {
        return reference.Metadata is INavigation { IsOnDependent: true } nav
            && typeof(IOwnedEntity).IsAssignableFrom(nav.TargetEntityType.ClrType);
    }

    private static bool HasForeignKeyToCheck(EntityEntry entry, ReferenceEntry reference)
    {
        var fkProps = ((INavigation)reference.Metadata)
            .ForeignKey.Properties.Select(p => entry.Property(p.Name))
            .ToList();

        if (fkProps.Any(p => p.CurrentValue is null))
            return false;

        return entry.State == EntityState.Added || fkProps.Any(p => p.IsModified);
    }

    // true: referência carregada e do usuário atual. false: não carregada (null).
    // Lança se carregada mas de outro usuário.
    private static bool IsResolvedAndOwned(ReferenceEntry reference, int userId)
    {
        if (reference.CurrentValue is not IOwnedEntity target)
            return false;

        if (target.UserId != userId)
            throw InvalidReference(reference);

        return true;
    }

    private static IQueryable<object> QueryForAnyUser(ReferenceEntry reference)
    {
        // Ignora filtros para poder ver além das instâncias que pertencem ao usuário
        return ((IQueryable<object>)reference.Query()).IgnoreQueryFilters();
    }

    private static UnauthorizedAccessException InvalidReference(ReferenceEntry reference)
    {
        return new UnauthorizedAccessException(
            $"Referência inválida em '{reference.Metadata.Name}'."
        );
    }

    private int GetCurrentUserId()
    {
        return httpContext.UserId
            ?? throw new UnauthorizedAccessException("Usuário não autenticado.");
    }
}
