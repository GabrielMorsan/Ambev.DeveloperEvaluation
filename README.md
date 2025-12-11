# Backend – Como rodar o projeto

Este guia explica como configurar, executar, migrar o banco e testar o backend.

## Requisitos
- .NET SDK 8.0
- Opcional: Docker e Docker Compose (para banco Postgres e execução via container)

## Estrutura
- Solução: `Ambev.DeveloperEvaluation.sln`
- Web API: `src/Ambev.DeveloperEvaluation.WebApi/`
- ORM/EF Core: `src/Ambev.DeveloperEvaluation.ORM/`
- Domínio/Aplicação/IoC: `src/*`
- Testes: `tests/*`

## Configuração do Banco
Você pode usar Postgres local ou via Docker Compose.

- Postgres local (padrão do `appsettings.json` da WebApi):
  - Connection String: `Host=localhost;Port=5432;Database=DeveloperEvaluation;Username=postgres;Password=Pass@word`
  - Após criar o banco, habilite a extensão usada nos UUIDs:
    - `CREATE EXTENSION IF NOT EXISTS pgcrypto;`

- Postgres via Docker Compose:
  - Subir serviços de banco: `docker-compose up -d ambev.developerevaluation.database`
  - Credenciais padrão no Compose:
    - Database: `developer_evaluation`
    - Username: `developer`
    - Password: `ev@luAt10n`
  - Se optar por usar esse banco, ajuste a Connection String da WebApi para:
    - `Host=localhost;Port=5432;Database=developer_evaluation;Username=developer;Password=ev@luAt10n`

## Restaurar e Compilar
No diretório `template/backend`:
- `dotnet restore Ambev.DeveloperEvaluation.sln`
- `dotnet build Ambev.DeveloperEvaluation.sln`

## Aplicar Migrações
Certifique-se de ter o EF Core CLI instalado (se necessário): `dotnet tool install --global dotnet-ef`

- Atualizar o banco com as migrações:
```
dotnet ef database update \
  --project src/Ambev.DeveloperEvaluation.ORM/Ambev.DeveloperEvaluation.ORM.csproj \
  --startup-project src/Ambev.DeveloperEvaluation.WebApi/Ambev.DeveloperEvaluation.WebApi.csproj
```

Observação: se o banco não possui `pgcrypto`, execute `CREATE EXTENSION IF NOT EXISTS pgcrypto;` antes.

## Executar a Web API (modo local)
- `dotnet run --project src/Ambev.DeveloperEvaluation.WebApi/Ambev.DeveloperEvaluation.WebApi.csproj`
- Swagger: `http://localhost:5119/swagger`

## Executar via Docker Compose
- Subir WebApi e banco:
```
docker-compose up -d ambev.developerevaluation.database ambev.developerevaluation.webapi
```
- Swagger (container): `http://localhost:8080/swagger`

## Endpoints Principais
- CRUD de Vendas: `api/sales`
  - POST `api/sales` (criar)
  - GET `api/sales` (listar)
  - GET `api/sales/{id}` (detalhar)
  - PUT `api/sales/{id}` (atualizar)
  - DELETE `api/sales/{id}` (excluir)
  - POST `api/sales/{id}/cancel` (cancelar venda)
  - POST `api/sales/{id}/items/{itemId}/cancel` (cancelar item)

Regras de desconto por quantidade foram aplicadas no domínio:
- 4–9 itens: 10%
- 10–20 itens: 20%
- Até 3 itens: sem desconto
- Acima de 20 itens: inválido

## Health Check
- `GET /health` – status geral
- `GET /health/live` – liveness
- `GET /health/ready` – readiness

## Autenticação/JWT
- A Web API lê `Jwt:SecretKey` do `appsettings.json`. Ajuste conforme necessário.

## Testes
- `dotnet test Ambev.DeveloperEvaluation.sln`

## Problemas comuns
- Erro de `gen_random_uuid()`: habilite `pgcrypto` no Postgres
- Conexão recusada: confira a Connection String (local vs Docker Compose)
