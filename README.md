# Reagen Back

API para controle de estoque de reagentes químicos de laboratório. Permite cadastrar reagentes (com dimensão, como massa ou volume, e órgão de controle), seus tamanhos de embalagem, os pacotes recebidos (pureza, datas de entrada e validade, fornecedor e fonte de financiamento) e os frascos individuais distribuídos entre laboratórios. Cada usuário enxerga e altera apenas os seus próprios dados.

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

A senha do banco só é aplicada na primeira criação do volume. Se alterar `POSTGRES_USER` ou `POSTGRES_PASSWORD` depois, rode `docker compose down -v` para recriá-lo (apaga os dados).

## Rodar com Docker

Na raiz do repositório (onde está o `docker-compose.yml`):

```bash
docker compose up --build
```

No Linux, se aparecer erro de permissão ao executar comandos Docker, use `sudo` antes dos comandos ou adicione seu usuário ao grupo `docker`.

A API fica em http://localhost:5078/swagger. As migrations são aplicadas automaticamente quando a API inicia.

Para ver os logs: `docker compose logs -f api`

Para parar: `docker compose down` (adicione `-v` para apagar os dados do banco).

## Autenticação em desenvolvimento (dev-auth)

Enquanto não há login real, o endpoint `POST /dev-auth?providerUserId=<qualquer-texto>` gera um JWT sem senha. O `providerUserId` é um identificador inventado (ex.: `João`); cada valor é um usuário diferente, criado automaticamente na primeira chamada. Só funciona em `Development` (em outros ambientes retorna 404).

No Swagger:

1. Execute `POST /dev-auth` com um `providerUserId` e copie o `token` da resposta.
2. Clique em **Authorize** e cole o token.
3. Pronto: consultas e operações passam a valer para o "usuário" com o providerUserId informado.

## Rodar a API localmente

Suba só o Postgres (a porta 5432 é publicada no host):

```bash
docker compose up -d db
```

Se a API em container estiver rodando, pare-a antes (`docker compose stop api`), pois ela usa a mesma porta 5078.

Crie `ReagenBack.Core/appsettings.Development.json` com os mesmos dados do `.env` (não use o `appsettings.json`, que é versionado). Usuário, senha e nome do banco devem ser iguais a `POSTGRES_USER`, `POSTGRES_PASSWORD` e `POSTGRES_DB`, e a chave JWT igual a `JWT_KEY`. Dentro do Docker o host do banco é `db`; fora, é `localhost`:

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

Para listar as migrations ou remover a última (ainda não aplicada):

```bash
dotnet ef migrations list --project ReagenBack.Core
dotnet ef migrations remove --project ReagenBack.Core
```

## Build

```bash
dotnet publish ReagenBack.Core -c Release
```

## Testes de integração

Os testes usam um PostgreSQL 16 descartável via Testcontainers. O banco recebe
as migrations reais da aplicação e é limpo antes de cada teste; não é necessário
subir o `docker compose` nem configurar variáveis de ambiente.

É preciso ter o Docker em execução. 

```bash
sudo systemctl start docker
```

Para rodar os testes:

```bash
dotnet test
```

Para criar um teste de integração, herde de `PostgreSqlTestBase` e receba o
`PostgreSqlFixture` no construtor. Use `Database.CreateDbContext(userId)` para
obter um `AppDbContext` configurado com PostgreSQL, `snake_case` e o mesmo
`OwnedEntityInterceptor` da aplicação.
