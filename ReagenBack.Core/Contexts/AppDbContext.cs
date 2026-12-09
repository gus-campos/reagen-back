
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using ReagenBack.Core.Models;
using ReagenBack.Core.Utils;

namespace ReagenBack.Core.Contexts;

public class AppDbContext(
    DbContextOptions<AppDbContext> options,
    IStructuredHttpContext structuredHttpContext
) : DbContext(options)
{   
    public DbSet<Package> Packages { get; set; } = null!;
    public DbSet<Vial> Vials { get; set; } = null!;
    public DbSet<Reagent> Reagents { get; set; } = null!;
    public DbSet<Size> Sizes { get; set; } = null!;
    public DbSet<Supplier> Suppliers { get; set; } = null!;
    public DbSet<ControlAgency> ControlAgencies { get; set; } = null!;
    public DbSet<FundingSource> FundingSources { get; set; } = null!;
    public DbSet<Laboratory> Laboratories { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // TABLES

        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<Package>().ToTable("Packages");
        modelBuilder.Entity<Vial>().ToTable("Vials");
        modelBuilder.Entity<Reagent>().ToTable("Reagents");
        modelBuilder.Entity<Size>().ToTable("Sizes");
        modelBuilder.Entity<Supplier>().ToTable("Suppliers");
        modelBuilder.Entity<FundingSource>().ToTable("FundingSources");
        modelBuilder.Entity<ControlAgency>().ToTable("ControlAgencies");
        modelBuilder.Entity<Laboratory>().ToTable("Laboratories");

        // RELATIOSHIPS

        // Package

        modelBuilder.Entity<Package>()
            .HasOne(p => p.Size)
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Package>()
            .HasOne(p => p.Reagent)
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Package>()
            .HasOne(p => p.FundingSource)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Package>()
            .HasOne(p => p.Supplier)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull);

        // Vial

        modelBuilder.Entity<Vial>()
            .HasOne(v => v.Package)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull);
        
        modelBuilder.Entity<Vial>()
            .HasOne(v => v.Laboratory)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull);

        // Reagent

        modelBuilder.Entity<Reagent>()
            .HasOne(r => r.ControlAgency)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull);

        // Size

        modelBuilder.Entity<Size>()
            .HasOne(s => s.Reagent)
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade);

        // AUTO INCLUDE

        // Reagent

        modelBuilder.Entity<Reagent>()
            .Navigation(r => r.ControlAgency)
            .AutoInclude();

        // Package

        modelBuilder.Entity<Package>()
            .Navigation(p => p.Reagent)
            .AutoInclude();

        modelBuilder.Entity<Package>()
            .Navigation(p => p.FundingSource)
            .AutoInclude();

        modelBuilder.Entity<Package>()
            .Navigation(p => p.Supplier)
            .AutoInclude();

        modelBuilder.Entity<Package>()
            .Navigation(p => p.Size)
            .AutoInclude();

        // Vial

        modelBuilder.Entity<Vial>()
            .Navigation(v => v.Laboratory)
            .AutoInclude();
        
        modelBuilder.Entity<Vial>()
            .Navigation(v => v.Package)
            .AutoInclude();

        // Size

        modelBuilder.Entity<Size>()
            .Navigation(s => s.Reagent)
            .AutoInclude();

        // Define que entidades proprietárias tem PK composta com userId
        ApplyOwnedEntityKeys(modelBuilder);

        // Aplica que todos as entidades com referências a entidades proprietárias
        // tem FK composta com userId
        ApplyOwnedEntityRelationships(modelBuilder);

        // Contrói e aplica expressão dinâmica para sempre filtrar entidades pelo 
        // usuário atual
        ApplyOwnedEntityQueryFilters(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        AssertEntityIsOwnedByCurrentUser();

        return await base.SaveChangesAsync(ct);
    }

    // Obter auth provider id a partir do contexto, capturado em middleware
    private int? GetCurrentUserId()
    {
        return structuredHttpContext.UserId;
    }

    private void AssertEntityIsOwnedByCurrentUser()
    {
        // Garante que entidades proprietárias só estão sendo alteradas
        // pelo seu dono

        var currentUserId = GetCurrentUserId();

        var entries = ChangeTracker.Entries<IOwnedEntity>()
            .Where(e => e.State is EntityState.Added 
                or EntityState.Modified
                or EntityState.Deleted
            );
            
        foreach (var entry in entries)
        {
            if (entry.Entity.UserId != currentUserId)
                throw new UnauthorizedAccessException("Não é permitido modificar entidades de outros usuários.");
        }
    }

    private void ApplyOwnedEntityQueryFilters(ModelBuilder modelBuilder)
    {
        // Materializa a coleção antes da iteração para evitar modificações
        // na estrutura do modelo durante a configuração dos filtros.
        var entityTypes = modelBuilder.Model.GetEntityTypes().ToList();

        foreach (var entityType in entityTypes)
        {
            // Ignora entidades que não implementam a interface IOwnedEntity.
            if (!typeof(IOwnedEntity).IsAssignableFrom(entityType.ClrType))
                continue;

            // Obtém o tipo CLR da entidade para construir uma expressão genérica.
            var entityClrType = entityType.ClrType;

            // Cria o parâmetro que representa uma instância da entidade
            // dentro da expressão: entity => ...
            var parameter = Expression.Parameter(entityClrType, "entity");

            // Acessa a propriedade UserId da entidade:
            // entity => entity.UserId
            var userId = Expression.Property(
                parameter,
                nameof(IOwnedEntity.UserId)
            );

            // Cria uma chamada dinâmica ao método GetCurrentUserId() do DbContext.
            // O valor será obtido durante a execução da consulta, considerando
            // o usuário associado ao contexto atual.
            var currentUserId = Expression.Call(
                Expression.Constant(this),
                typeof(AppDbContext).GetMethod(
                    nameof(GetCurrentUserId),
                    BindingFlags.NonPublic | BindingFlags.Instance
                )!
            );

            // Converte o UserId da entidade para int? para permitir
            // a comparação com o retorno de GetCurrentUserId().
            var convertedUserId = Expression.Convert(userId, typeof(int?));

            // Constrói a condição de igualdade:
            // entity.UserId == GetCurrentUserId()
            var filterCondition = Expression.Equal(
                convertedUserId,
                currentUserId
            );

            // Transforma a condição em uma expressão lambda:
            // entity => entity.UserId == GetCurrentUserId()
            var filter = Expression.Lambda(
                filterCondition,
                parameter
            );

            // Registra o filtro global no Entity Framework Core.
            // Consultas sobre essa entidade passarão a considerar
            // automaticamente apenas os registros do usuário atual.
            modelBuilder.Entity(entityClrType).HasQueryFilter(filter);
        }
    }

    private void ApplyOwnedEntityRelationships(ModelBuilder modelBuilder)
    {
        var foreignKeys = modelBuilder.Model
            .GetEntityTypes()
            .SelectMany(entity => entity.GetForeignKeys())
            .ToList();

        foreach (var foreignKey in foreignKeys)
        {
            var dependentType = foreignKey.DeclaringEntityType;
            var principalType = foreignKey.PrincipalEntityType;

            // Ambos os lados precisam implementar IOwnedEntity.
            if (!typeof(IOwnedEntity).IsAssignableFrom(dependentType.ClrType) ||
                !typeof(IOwnedEntity).IsAssignableFrom(principalType.ClrType))
                continue;

            // Preserva as propriedades FK existentes e adiciona UserId.
            var foreignKeyProperties = foreignKey.Properties
                .Select(property => property.Name)
                .Prepend(nameof(IOwnedEntity.UserId))
                .Distinct()
                .ToArray();

            // Preserva as propriedades da chave principal e adiciona UserId.
            var principalKeyProperties = foreignKey.PrincipalKey.Properties
                .Select(p => p.Name)
                .Prepend(nameof(IOwnedEntity.UserId))
                .Distinct()
                .Select(principalType.FindProperty)
                .ToArray();

            var principalKey = principalType.FindKey(principalKeyProperties!);

            if (principalKey is null)
                throw new InvalidOperationException("Chave principal não encontrada.");

            // Configura a relação existente com as novas chaves compostas.
            foreignKey.SetProperties(
                foreignKeyProperties
                    .Select(dependentType.FindProperty)
                    .ToArray()!,
                principalKey
            );
        }
    }


    private void ApplyOwnedEntityKeys(ModelBuilder modelBuilder)
    {
        var entityTypes = modelBuilder.Model.GetEntityTypes().ToList();

        foreach (var entityType in entityTypes)
        {
            if (!typeof(IOwnedEntity).IsAssignableFrom(entityType.ClrType))
                continue;

            modelBuilder.Entity(entityType.ClrType)
                .HasKey(
                    nameof(IOwnedEntity.UserId),
                    "Id"
                );
        }
    }
}
