using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using ReagenBack.Core;

namespace ReagenBack.Tests.Infrastructure;

public sealed class ApiWebApplicationFactory(PostgreSqlFixture database)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Sobrescrevendo configurações padrões para usar o banco de teste conteinerizado

        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration(
            (_, configuration) =>
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:Default"] = database.ConnectionString,
                    }
                )
        );
    }
}
