# Caderneta

API em .NET 10 com PostgreSQL, containerizada com Docker.

## Pré-requisitos

- [Docker](https://docs.docker.com/get-docker/) e Docker Compose
- Não é necessário instalar .NET ou PostgreSQL localmente para rodar via Docker.

## Configuração

1. Copie o arquivo de exemplo de variáveis de ambiente:

   ```bash
   cp .env.example .env
   ```

2. Ajuste os valores em `.env` conforme necessário (usuário, senha e nome do banco, portas, etc). **Nunca commite o arquivo `.env`** — ele já está no `.gitignore`.

## Executando o ambiente

Com o Docker em execução, suba toda a infraestrutura (API + PostgreSQL) com um único comando:

```bash
docker compose up --build
```

A API ficará disponível em `http://localhost:8080` (porta configurável via `API_HTTP_PORT` no `.env`).

Para rodar em background:

```bash
docker compose up --build -d
```

Para derrubar o ambiente:

```bash
docker compose down
```

Para derrubar o ambiente **e remover os dados do banco**:

```bash
docker compose down -v
```

## Estrutura

- `Caderneta.Api/` — projeto .NET (Web API)
- `Caderneta.Api/Dockerfile` — build multi-stage (SDK para build/publish, runtime ASP.NET para execução)
- `docker-compose.yml` — orquestra os containers da API e do PostgreSQL
- `.env.example` — modelo das variáveis de ambiente necessárias

## Variáveis de ambiente

| Variável | Descrição | Padrão |
|---|---|---|
| `POSTGRES_DB` | Nome do banco de dados | `caderneta` |
| `POSTGRES_USER` | Usuário do PostgreSQL | `caderneta` |
| `POSTGRES_PASSWORD` | Senha do PostgreSQL | - |
| `POSTGRES_PORT` | Porta exposta do PostgreSQL no host | `5432` |
| `API_HTTP_PORT` | Porta exposta da API no host | `8080` |
| `ASPNETCORE_ENVIRONMENT` | Ambiente do ASP.NET Core | `Development` |
| `ConnectionStrings__DefaultConnection` | String de conexão usada pela API para acessar o PostgreSQL | - |

Os dados do PostgreSQL são persistidos no volume Docker `caderneta-db-data`, sobrevivendo a reinicializações dos containers.

## Produção

O mesmo `docker-compose.yml` pode servir de base para produção, mas recomenda-se:

- Definir as variáveis de ambiente (incluindo credenciais) através do orquestrador/secret manager utilizado (ex.: Docker Swarm secrets, Kubernetes Secrets, variáveis do provedor de nuvem), em vez de um arquivo `.env` em disco.
- Não expor a porta do PostgreSQL publicamente (remover o mapeamento `ports` do serviço `db`), mantendo o acesso apenas pela rede interna do Docker.
- Definir `ASPNETCORE_ENVIRONMENT=Production`.
