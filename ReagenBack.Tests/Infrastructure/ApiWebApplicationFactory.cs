using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using ReagenBack.Core;

namespace ReagenBack.Tests.Infrastructure;

public sealed class ApiWebApplicationFactory(PostgreSqlFixture database)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // Sobrescrevendo configurações padrões para usar o banco de teste conteinerizado
        builder.UseSetting("ConnectionStrings:Default", database.ConnectionString);

        // Adiciona a autenticação de teste e a torna o padrão no lugar do JWT
        builder.ConfigureTestServices(services =>
            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                    options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthHandler.SchemeName,
                    _ => { }
                )
        );
    }
}
