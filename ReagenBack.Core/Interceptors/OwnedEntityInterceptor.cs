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
        var entries = GetChangedOwnedEntries(eventData);
        if (entries.Count == 0)
            return result;

        var userId = GetCurrentUserId();

        foreach (var reference in Prepare(entries, userId))
        {
            if (reference.CurrentValue is null)
                reference.Load();

            if (IsResolvedAndOwned(reference, userId))
                continue;

            // Load voltou null: se existe para outro usuário, bloqueia; se não existe, a FK do banco recusa
            if (ExistsForAnyUser(reference).Any())
                throw InvalidReference(reference);
        }

        return result;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken ct = default
    )
    {
        var entries = GetChangedOwnedEntries(eventData);
        if (entries.Count == 0)
            return result;

        var userId = GetCurrentUserId();

        foreach (var reference in Prepare(entries, userId))
        {
            if (reference.CurrentValue is null)
                await reference.LoadAsync(ct);

            if (IsResolvedAndOwned(reference, userId))
                continue;

            if (await ExistsForAnyUser(reference).AnyAsync(ct))
                throw InvalidReference(reference);
        }

        return result;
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

    private static List<ReferenceEntry> Prepare(List<EntityEntry<IOwnedEntity>> entries, int userId)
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

    // Consulta a referência ignorando o filtro global de usuário
    private static IQueryable<object> ExistsForAnyUser(ReferenceEntry reference)
    {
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
