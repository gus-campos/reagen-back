using Microsoft.EntityFrameworkCore;
using ReagenBack.Core.Contexts;
using ReagenBack.Core.Interceptors;
using Testcontainers.PostgreSql;

namespace ReagenBack.Tests.Infrastructure;

/// <summary>
/// Banco PostgreSQL descartável para testes de integração. O schema é criado
/// pelas mesmas migrations usadas pela aplicação.
/// </summary>
public sealed class PostgreSqlFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:16")
        .WithDatabase("reagen_test")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync() => await _container.DisposeAsync();

    public string ConnectionString => _container.GetConnectionString();

    /// <summary>
    /// Cria um contexto configurado como o da aplicação, incluindo convenção
    /// snake_case e o interceptor de entidades pertencentes ao usuário.
    /// </summary>
    public AppDbContext CreateDbContext(int? userId = null)
    {
        var httpContext = new TestStructuredHttpContext { UserId = userId };
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(new OwnedEntityInterceptor(httpContext))
            .Options;

        return new AppDbContext(options, httpContext);
    }

    /// <summary>
    /// Remove os dados entre testes e preserva o histórico de migrations.
    /// A coleção de testes é executada sem paralelismo porque todos compartilham
    /// este único banco.
    /// </summary>
    public async Task ResetAsync()
    {
        await using var db = CreateDbContext();
        await db.Database.ExecuteSqlRawAsync(
            """
            DO $$
            DECLARE tables text;
            BEGIN
                SELECT string_agg(format('%I.%I', schemaname, tablename), ', ')
                INTO tables
                FROM pg_tables
                WHERE schemaname = 'public'
                  AND tablename <> '__EFMigrationsHistory';

                IF tables IS NOT NULL THEN
                    EXECUTE 'TRUNCATE TABLE ' || tables || ' RESTART IDENTITY CASCADE';
                END IF;
            END $$;
            """
        );
    }
}
