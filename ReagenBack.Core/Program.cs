using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ReagenBack.Core.Contexts;
using ReagenBack.Core.Interceptors;
using ReagenBack.Core.Middlewares;
using ReagenBack.Core.Models;
using ReagenBack.Core.Repositories;
using ReagenBack.Core.Services;
using ReagenBack.Core.Settings;
using ReagenBack.Core.Utils;

namespace ReagenBack.Core;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // -----------------------------------------------------------------------------
        // CONFIGURAÇÃO DOS CONTROLLERS
        // -----------------------------------------------------------------------------

        // Registra os controllers e configura a serialização JSON.
        // Enums são representados como strings em camelCase nas respostas da API.
        builder
            .Services.AddControllers()
            .AddJsonOptions(opt =>
                opt.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
                )
            );

        // -----------------------------------------------------------------------------
        // INJEÇÃO DE DEPENDÊNCIAS (DEPENDENCY INJECTION)
        // -----------------------------------------------------------------------------

        // Middlewares

        // Middleware responsável por disponibilizar informações do usuário autenticado
        // durante o processamento das requisições HTTP.
        builder.Services.AddScoped<UserIdProviderMiddleware>();

        // Interceptors

        // Intercepta operações de persistência do Entity Framework Core para aplicar
        // regras de que cada usuário só acessa suas próprias entidades
        builder.Services.AddScoped<OwnedEntityInterceptor>();

        // Mappers

        // Centralizam a conversão entre entidades do domínio e modelos utilizados
        // na comunicação da API, evitando duplicação de lógica de transformação.
        builder.Services.AddScoped<UserMapper>();
        builder.Services.AddScoped<PackageMapper>();
        builder.Services.AddScoped<VialMapper>();
        builder.Services.AddScoped<ReagentMapper>();
        builder.Services.AddScoped<SizeMapper>();
        builder.Services.AddScoped<SupplierMapper>();
        builder.Services.AddScoped<FundingSourceMapper>();
        builder.Services.AddScoped<LaboratoryMapper>();
        builder.Services.AddScoped<ControlAgencyMapper>();

        // Repositories

        // Responsáveis pelo acesso e pela persistência dos dados,
        // abstraindo as operações realizadas diretamente sobre o banco de dados.
        builder.Services.AddScoped<UserRepository>();
        builder.Services.AddScoped<PackageRepository>();
        builder.Services.AddScoped<VialRepository>();
        builder.Services.AddScoped<ReagentRepository>();
        builder.Services.AddScoped<SizeRepository>();
        builder.Services.AddScoped<SupplierRepository>();
        builder.Services.AddScoped<FundingSourceRepository>();
        builder.Services.AddScoped<LaboratoryRepository>();
        builder.Services.AddScoped<ControlAgencyRepository>();

        // Services

        // Contêm as regras de negócio da aplicação e coordenam as operações
        // entre repositórios, mappers e demais componentes do sistema.
        builder.Services.AddScoped<UserService>();
        builder.Services.AddScoped<PackageService>();
        builder.Services.AddScoped<VialService>();
        builder.Services.AddScoped<ReagentService>();
        builder.Services.AddScoped<SizeService>();
        builder.Services.AddScoped<SupplierService>();
        builder.Services.AddScoped<FundingSourceService>();
        builder.Services.AddScoped<LaboratoryService>();
        builder.Services.AddScoped<ControlAgencyService>();

        // Utils

        // Disponibiliza uma abstração para acesso estruturado às informações
        // da requisição HTTP, reduzindo o acoplamento com o HttpContext.
        builder.Services.AddScoped<IStructuredHttpContext, StructuredHttpContext>();

        // Permite que componentes da aplicação acessem o contexto HTTP
        // por meio da injeção de dependência.
        builder.Services.AddHttpContextAccessor();

        // -----------------------------------------------------------------------------
        // CONFIGURAÇÃO DO BANCO DE DADOS
        // -----------------------------------------------------------------------------

        // Obtém a connection string "Default" a partir das configurações da aplicação.
        // Em ambiente Docker, o endereço do banco deve apontar para o serviço
        // PostgreSQL definido na rede do Docker Compose.
        var connectionString = builder.Configuration.GetConnectionString("Default")
            ?? throw new Exception("Connection string 'Default' não encontrada.");

        // Registra o AppDbContext utilizando o Entity Framework Core com PostgreSQL.
        // O interceptor é integrado ao contexto para executar regras adicionais
        // durante as operações de persistência.
        builder.Services.AddDbContext<AppDbContext>(
            (sp, options) =>
                options
                    .UseNpgsql(connectionString)
                    .UseSnakeCaseNamingConvention()
                    // Aplica o interceptor para cada usuário ter acesso a suas entidades somente
                    .AddInterceptors(sp.GetRequiredService<OwnedEntityInterceptor>())
        );

        // -----------------------------------------------------------------------------
        // AUTENTICAÇÃO E AUTORIZAÇÃO
        // -----------------------------------------------------------------------------

        // Carrega as configurações de autenticação JWT a partir da seção "JwtSettings".
        var section = builder.Configuration.GetSection("JwtSettings");

        builder.Services.Configure<JwtSettings>(section);

        // Configura a autenticação utilizando tokens JWT no esquema Bearer.
        builder
            .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                var jwt = section.Get<JwtSettings>()
                    ?? throw new Exception("Chave de JWT não encontrada.");

                // Define os parâmetros utilizados para validar os tokens recebidos.
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false, // FIXME: mudar pra produção
                    ValidateAudience = false, // FIXME: mudar pra produção
                    ValidateLifetime = true,

                    // Exige que a assinatura do token seja válida.
                    ValidateIssuerSigningKey = true,

                    // Utiliza a chave secreta configurada para verificar a assinatura do JWT.
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                };
            });

        // Habilita o mecanismo de autorização para proteger os endpoints da aplicação.
        builder
            .Services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        // -----------------------------------------------------------------------------
        // DOCUMENTAÇÃO DA API (SWAGGER / OPENAPI)
        // -----------------------------------------------------------------------------

        // Registra os serviços necessários para gerar a documentação da API.
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc(
                "v1",
                new Microsoft.OpenApi.Models.OpenApiInfo() { Title = "Reagen API", Version = "v1" }
            );

            // Permite autenticar requisições diretamente pela interface do Swagger
            // utilizando tokens JWT no cabeçalho Authorization.
            c.AddSecurityDefinition(
                "Bearer",
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                }
            );

            // Informa ao Swagger que os endpoints podem utilizar autenticação Bearer.
            c.AddSecurityRequirement(
                new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer",
                            },
                        },
                        Array.Empty<string>()
                    },
                }
            );
        });

        // -----------------------------------------------------------------------------
        // CONSTRUÇÃO DA APLICAÇÃO
        // -----------------------------------------------------------------------------

        var app = builder.Build();

        // -----------------------------------------------------------------------------
        // INICIALIZAÇÃO E ATUALIZAÇÃO DO BANCO DE DADOS
        // -----------------------------------------------------------------------------

        // Cria um escopo de dependências para obter o contexto do banco.
        // Aplica automaticamente as migrations pendentes antes de iniciar a API,
        // mantendo a estrutura do banco sincronizada com o modelo da aplicação.
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
        }

        // -----------------------------------------------------------------------------
        // PIPELINE HTTP
        // -----------------------------------------------------------------------------

        // Disponibiliza a documentação interativa da API somente em desenvolvimento.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Reagen API V1");
            });
        }
        // Em produção, redireciona as requisições HTTP para HTTPS.
        else if (app.Environment.IsProduction())
        {
            app.UseHttpsRedirection();
        }

        // Adiciona ao pipeline o middleware responsável por autenticar as requisições
        // utilizando o esquema configurado (JWT Bearer).
        app.UseAuthentication();

        // Adiciona o middleware responsável por disponibilizar informações
        // do usuário autenticado para os componentes seguintes do pipeline.
        app.UseMiddleware<UserIdProviderMiddleware>();

        // Adiciona o middleware que verifica as permissões de acesso
        // às requisições, conforme as políticas de autorização configuradas.
        app.UseAuthorization();

        // Mapeia os controllers para que suas actions possam ser acessadas
        // por meio dos respectivos endpoints HTTP.
        app.MapControllers();

        // Inicia o servidor HTTP e começa a aceitar requisições.
        app.Run();
    }
}
