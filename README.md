# Reagen Back

API ASP.NET Core (.NET 8) com PostgreSQL.

## Pré-requisitos

- [Docker](https://docs.docker.com/get-docker/) com Docker Compose
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0): só para rodar a API fora do Docker ou criar migrations

## Configuração

```bash
git clone https://github.com/gus-campos/reagen-back.git
cd reagen-back
cp .env.example .env
```

Edite o `.env` com a senha do banco e a chave JWT (mínimo de 32 caracteres).

## Rodar com Docker

Na raiz do repositório (onde está o `docker-compose.yml`):

```bash
docker compose up --build
```

No Linux, caso receba um erro de permissão ao executar comandos Docker, adicione sudo antes dos comandos.

A API fica em http://localhost:5078/swagger. As migrations são aplicadas automaticamente quando a API inicia.

Para parar: `docker compose down` (adicione `-v` para apagar os dados do banco).

## Autenticação em desenvolvimento (dev-auth)

Enquanto não há login real, o endpoint `POST /dev-auth?providerUserId=<qualquer-texto>` gera um JWT sem senha. O `providerUserId` é um identificador inventado (ex.: `João`); cada valor é um usuário diferente, criado automaticamente na primeira chamada. Só funciona em `Development` (em outros ambientes retorna 404).

No Swagger:

1. Execute `POST /dev-auth` com um `providerUserId` e copie o `token` da resposta.
2. Clique em **Authorize** e cole o token.
3. A autenticação está feita, e consultas e operações serão realizadas vinculadas ao "usuário" com o providerUserId informado.

## Rodar a API localmente

Suba só o Postgres:

```bash
docker compose up -d db
```

Se a API em container estiver rodando, pare-a antes (`docker compose stop api`), pois ela usa a mesma porta 5078.

Crie `ReagenBack.Core/appsettings.Development.json` com os mesmos dados do `.env` (não use o `appsettings.json`, que é versionado):

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=reagen;Username=admin;Password=..."
  },
  "JwtSettings": {
    "Key": "..."
  }
}
```

Execute:

```bash
dotnet run --project ReagenBack.Core
```

## Migrations

Com o Postgres rodando e o `appsettings.Development.json` configurado use:

```bash
dotnet tool restore
dotnet ef migrations add <nomeDaMigration> --project ReagenBack.Core
dotnet ef database update --project ReagenBack.Core
```

## Build

```bash
dotnet publish -c Release
```
