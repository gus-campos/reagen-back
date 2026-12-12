using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ReagenBack.Core;

namespace ReagenBack.Tests.Infrastructure;

public sealed class ApiWebApplicationFactory(PostgreSqlFixture database)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Sobrescrevendo configurações padrões para usar o banco de teste conteinerizado

        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:Default", database.ConnectionString);
    }
}
