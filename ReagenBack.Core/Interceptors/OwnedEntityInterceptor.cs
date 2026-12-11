using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.IdentityModel.Tokens;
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
        var references = Prepare(eventData);

        foreach (var reference in references)
        {
            if (reference.CurrentValue is null)
                reference.Load();

            AssertIsOwnedByCurrent(reference);
        }

        return result;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken ct = default
    )
    {
        foreach (var reference in Prepare(eventData))
        {
            if (reference.CurrentValue is null)
                await reference.LoadAsync(ct);

            AssertIsOwnedByCurrent(reference);
        }

        return result;
    }

    private List<ReferenceEntry> Prepare(DbContextEventData eventData)
    {
        var context = eventData.Context
            ?? throw new InvalidOperationException("DbContext não disponível.");

        var entries = context
            .ChangeTracker.Entries<IOwnedEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        if (entries.Count == 0)
            return [];

        var userId = GetCurrentUserId();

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

    private void AssertIsOwnedByCurrent(ReferenceEntry reference)
    {
        // Só verifica para garantir tipagem na verificação abaixo
        if (reference.CurrentValue is not IOwnedEntity target)
            throw new Exception("Tipo inválido para checagem.");

        if (target.UserId != GetCurrentUserId())
            throw new UnauthorizedAccessException(
                $"Referência inválida em '{reference.Metadata.Name}'."
            );
    }

    private int GetCurrentUserId()
    {
        return httpContext.UserId
            ?? throw new UnauthorizedAccessException("Usuário não autenticado.");
    }
}
