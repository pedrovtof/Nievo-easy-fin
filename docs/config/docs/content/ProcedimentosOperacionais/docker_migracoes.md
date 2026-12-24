# Docker, Clusters e Migrações de Banco de Dados

Este documento descreve os procedimentos operacionais avançados para gestão da infraestrutura containerizada, replicação de bancos de dados e execução de migrações no **Nievo EasyFin**.

---

## 🐳 1. Build Multi-Stage (`Dockerfile` + `docker-bake.hcl`) e Docker Compose

As imagens da stack são compiladas a partir de um único **`Dockerfile` multi-stage** na raiz do repositório (protegido pelo `.dockerignore`) e orquestradas via **`docker-bake.hcl`** com **8 alvos de execução**:

- **`group "default"` (4 imagens de aplicação):** `analytics` (`nievo-analytics:latest`), `auth` (`nievo-auth:latest`), `core` (`nievo-core:latest`, todos em `mcr.microsoft.com/dotnet/aspnet:11.0`) e `web` (`nievo-web:latest` em `nginx:1.27-alpine`, com `/docker-entrypoint.d/40-env-config.sh` gerando `/usr/share/nginx/html/env-config.js` / `window.__ENV__` no startup).
- **`group "all"` (8 imagens completas):** adiciona os 4 runners de migração Alembic (`alembic_core`, `alembic_core_downgrade`, `alembic_auth`, `alembic_auth_downgrade`), construídos sobre `python:3.15-slim-trixie` e um estágio compartilhado `runner_alembic_base` otimizado (`--no-cache-dir --no-compile`, remoção de `pip`/`setuptools`/`wheel`/`__pycache__`).

A infraestrutura containerizada local é gerenciada via Docker Compose em `infraestrutura/docker/docker-compose.yml` (executando `auth`, `core`, `analytics`, `web`, `alembic-*`, `postgres_nodea`, `postgres_nodeb`, `redis_main` e `kong`).

### 📌 Comandos Principais:

```bash
# Compilar as 4 imagens padrão da aplicação (group "default")
make docker-build-all
# ou diretamente:
docker buildx bake --load

# Compilar todas as 8 imagens (aplicação + 4 runners Alembic — group "all")
docker buildx bake all --load

# Subir toda a infraestrutura em segundo plano
make infra-up

# Verificar o status dos containers ativos
docker ps --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"

# Visualizar logs em tempo real do API Gateway Kong
docker logs -f kong-cp

# Visualizar logs do PostgreSQL Master
docker logs -f postgres_nodea

# Derrubar a infraestrutura mantendo os volumes de dados
make infra-down
```

> **Deploy em Kubernetes:** Para implantar as 8 imagens geradas pelo `docker-bake.hcl` em um cluster Kubernetes (Minikube, `kind` ou cluster remoto) utilizando `infraestrutura/kubernets/`, consulte o guia completo **[Deploy em Kubernetes (K8s)](deploy_kubernetes.md)**.

---

## 🗄️ 2. Cluster PostgreSQL e Replicação Streaming

O PostgreSQL (`postgres:16.9-bullseye`) utiliza uma arquitetura com dois nós configurada em `infraestrutura/docker/postgres/` (com `pg_hba.conf` incluindo `local all all trust`, replicação e autenticação `md5`):

1. **`postgres_nodea` (Master - Porta 5432):** Recebe todas as operações de escrita (INSERT, UPDATE, DELETE), migrações Alembic e consultas de leitura.
2. **`postgres_nodeb` (Read-Replica - Porta 5433):** Recebe replicação contínua em tempo real via *Streaming Replication* (inicializada por `pg_basebackup`) e atende consultas de leitura dos serviços Auth, Core e, exclusivamente, do serviço somente-réplica `NievoEasyFin.Analytics`.

### 🔄 Verificação do Status de Replicação:

Para confirmar se a réplica está sincronizada com o Master, execute a consulta no container Master:

```bash
docker exec -it postgres_nodea psql -U postgres -c "SELECT client_addr, state, sync_state, sync_priority FROM pg_stat_replication;"
```

---

## ⚡ 3. Redis 8.2 e Kong Gateway 3.7 (DB-less)

> **Remoção do ClickHouse e Zookeeper:** Os serviços legados de ClickHouse (`clickhouse_nodea`, `clickhouse_nodeb`) e Zookeeper (`infraestrutura/docker/clickhouse/`) foram removidos da infraestrutura. As consultas analíticas são atendidas pelo microsserviço `NievoEasyFin.Analytics` (`.NET 11`) diretamente sobre as réplicas de leitura do PostgreSQL (`AuthReplica` e `CoreReplica`).

- **Redis (`redis:8.2-m01-bookworm`, container `redish` / alias DNS `redis-main`, porta `6379`):** Utilizado para cache de entidades bancárias, PINs temporários e backend do plugin `rate-limiting` do Kong (database `1`).
- **Kong Gateway (`kong/kong-gateway:3.7`, container `kong-cp`, modo DB-less):** Carrega `infraestrutura/docker/tools/kong/kong.yml` com **36 rotas explícitas / 52 endpoints** (`auth-service`, `core-service`, `analytics-service`), `request-transformer` por serviço e CORS + Rate Limiting globais (sem plugin JWT, validado pelos microsserviços `.NET 11`).

### 🔍 Validação da Configuração Declarativa do Kong e Conectividade Redis:

```bash
# Validar sintaxe do kong.yml sem subir o stack
docker run --rm -e KONG_DATABASE=off \
  -v "$PWD/infraestrutura/docker/tools/kong/kong.yml:/kong.yml:ro" \
  kong/kong-gateway:3.7 kong config parse /kong.yml

# Testar conectividade com o Redis
docker exec -it redish redis-cli ping
```

---

## 📜 4. Migrações de Banco de Dados

As migrações de esquema são separadas por microsserviço e podem ser executadas tanto localmente via CLI Python quanto via **containers Alembic otimizados** (`python:3.15-slim-trixie` com `alembic`, `python-dotenv`, `psycopg2-binary` e `psycopg[binary]==3.3.11` em `backend/requirements.txt`).

### 🐳 Migrações via Runners Containerizados (Docker / Kubernetes)

Após compilar `docker buildx bake all --load`, as 4 imagens dedicadas aplicam ou revertem revisões de forma determinística:

| Imagem | Comando (`ENTRYPOINT`) | Escopo |
| :--- | :--- | :--- |
| `runner-alembic-auth-upgrade:latest` | `alembic upgrade head` | Schemas `user_details` e `journey` (banco `signup`) |
| `runner-alembic-auth-downgrade:latest` | `alembic downgrade -1` | Rollback de 1 revisão em Auth |
| `runner-alembic-core-upgrade:latest` | `alembic upgrade head` | Schemas `accounts`, `goals` e `payment` (banco `core`) |
| `runner-alembic-core-downgrade:latest` | `alembic downgrade -1` | Rollback de 1 revisão em Core |

> No Kubernetes, os Jobs `alembic-auth-upgrade` e `alembic-core-upgrade` rodam automaticamente no deploy, enquanto `alembic-auth-downgrade` e `alembic-core-downgrade` ficam suspensos (`suspend: true`) até liberação manual — veja os detalhes em **[Deploy em Kubernetes (K8s)](deploy_kubernetes.md)**.

### 🐍 Migrações via Alembic CLI Local (Python) - Schemas `user_details`, `journey`, `accounts`, `goals` e `payment`

Nos projetos `NievoEasyFin.Auth` e `NievoEasyFin.Core`, as alterações de esquema do PostgreSQL são estritamente versionadas via scripts Python do **Alembic**:

```bash
# Ativar o ambiente virtual de dependências Python
source backend/venv/bin/activate

# Aplicar migrações pendentes no microsserviço de Auth (schemas user_details e journey)
cd backend/NievoEasyFin.Auth
alembic upgrade head

# Gerar uma nova migração após alterar entidades no Auth
alembic revision --autogenerate -m "nome_da_migracao"

# Aplicar migrações no microsserviço Core (schemas accounts, goals e payment)
cd ../NievoEasyFin.Core
alembic upgrade head
```

#### 📌 Principais Migrações do Schema `goals`:
- **`2aaf6a5ab21b_create_goals_tables.py`:** Criação das tabelas `goals.goals` e `goals.category`, concessão de privilégios de `USAGE` e permissões CRUD para os usuários de banco `cross_database_user` e `app_core_service_efn`.
- **`7159b0d736ad_create_goals_constrains.py`:** Criação da constraint de chave estrangeira `fk_goals_category`, criação de índices de performance (`idx_goals_category_parent`, `idx_goals_category_active`, `idx_goals_category_user`, `idx_goals_user`, `idx_goals_active`, `idx_goals_expire_at`) e liberação de acesso às *sequences*.

---

## 📖 5. Implantação e Build da Documentação (MkDocs Material)

A documentação é mantida com **MkDocs Material** e empacotada via container Docker.

```bash
# Iniciar o container da documentação localmente
make docs-up

# Compilar arquivos estáticos HTML na pasta site/
docker run --rm -v $(pwd)/docs/config:/docs squidfunk/mkdocs-material:9 build
```
