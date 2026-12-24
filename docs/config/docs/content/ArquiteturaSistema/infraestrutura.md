# Gateway e Infraestrutura

A infraestrutura do **Nievo EasyFin** foi projetada para garantir segurança, resiliência e facilidade de orquestração via **Docker Compose** e **Kubernetes (K8s)**.

---

## 🚪 1. API Gateway (Kong Gateway 3.7 DB-less)

Todas as requisições oriundas do cliente (Frontend React/Vite) ou de clientes externos entram centralizadamente através do **Kong API Gateway `3.7`** (Porta `8000` / HTTPS `8443`).

### 🛠️ Configuração Declarativa (`kong.yml` — `_format_version: "3.0"`)

O Kong é executado em **modo DB-less** (`KONG_DATABASE=off`), utilizando o arquivo declarativo único `infraestrutura/docker/tools/kong/kong.yml` — compartilhado de forma idêntica entre **Docker Compose** (via aliases DNS na `tools_network`: `nievo-auth`, `nievo-core`, `nievo-analytics` e `redis-main`) e **Kubernetes** (via `ConfigMap/kong-declarative-config`).

Cada serviço possui o plugin **`request-transformer`** configurado no nível do serviço (`replace.uri: "$(uri_captures[1])"`), reescrevendo o prefixo do serviço sobre expressões regulares compatíveis com o Kong 3.7 (`~/(?i)<serviço>(/api/...)/?$`, `strip_path: false`) com suporte explícito a preflight `OPTIONS`.

#### Serviços e Rotas Explícitas Mapeadas (36 rotas / 52 endpoints):

| Nome do Serviço | Upstream Interno | Prefixo de Entrada | Rotas / Endpoints | Reescrita de URI | Descrição |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **`auth-service`** | `http://nievo-auth:8080` | `/auth/api/...` | **13 rotas / 14 endpoints** | `$(uri_captures[1])` | Roteia chamadas públicas (`Authenticator`, `User`) e administrativas (`HealthCheck`) para `NievoEasyFin.Auth` (`.NET 11`). |
| **`core-service`** | `http://nievo-core:8080` | `/core/api/...` | **20 rotas / 35 endpoints** | `$(uri_captures[1])` | Roteia chamadas públicas, privadas (`Bank`) e administrativas (`HealthCheck`) para `NievoEasyFin.Core` (`.NET 11`). |
| **`analytics-service`** | `http://nievo-analytics:8080` | `/analytics/api/...` | **3 rotas / 3 endpoints** | `$(uri_captures[1])` | Roteia chamadas analíticas somente-réplica (`summary-balance`, `summary-goals`) e `HealthCheck` para `NievoEasyFin.Analytics` (`.NET 11`), substituindo o antigo `data-service`. |

---

### 🛡️ Plugins Ativos no Gateway e Estratégia de JWT

1. **Rate Limiting Plugin (`rate-limiting`):**
   - **Mecanismo:** Protege a aplicação contra ataques de força bruta e negação de serviço (DoS), com `fault_tolerant: true` e `limit_by: ip`.
   - **Política de Armazenamento:** Redis `8.2` usando bloco aninhado `config.redis.*` do Kong 3.7 (`host: redis-main`, `port: 6379`, `database: 1`, `timeout: 2000`).
   - **Limites Configurados:**
     - 5 requisições por segundo (`second: 5`).
     - 280 requisições por minuto (`minute: 280`).
     - 1.500 requisições por hora (`hour: 1500`).
   - **Resposta em caso de excesso:** HTTP `429 Too Many Requests` com a mensagem `"API rate limit exceeded in Kong"`.

2. **CORS (Cross-Origin Resource Sharing) Plugin (`cors`):**
   - **Protocolos:** HTTP e HTTPS (`private_network: true`, `preflight_continue: false`).
   - **Métodos Permitidos:** `GET`, `PUT`, `POST`, `PATCH`, `DELETE`, `OPTIONS`.
   - **Headers Permitidos:** `Authorization`, `Content-Type`.
   - **Max Age:** 7.200 segundos (2 horas de cache de preflight).

3. **Request Transformer Plugin (por serviço):**
   - Remove o prefixo de serviço (`/auth`, `/core`, `/analytics`) utilizando o grupo de captura regex `$(uri_captures[1])` antes de encaminhar para o upstream `.NET 11` na porta `8080`.

> **Autenticação JWT delegada aos microsserviços `.NET 11`:** O plugin JWT do Kong foi removido para evitar duplicação de validação e divergência de envelopes de erro. O cabeçalho `Authorization: Bearer <token_jwt>` é repassado integralmente aos serviços `NievoEasyFin.Auth`, `NievoEasyFin.Core` e `NievoEasyFin.Analytics`, que validam assinatura, claims e expiração via `JwtBearer` + `ApiResponsePipelineExtensions`, garantindo envelopes `ResponseApiError` padronizados (`code: [358]` para `401` e `code: [359]` para `403`).

---

## 🐳 2. Orquestração com Docker Compose

O ambiente de infraestrutura e execução containerizada local é provisionado pelo arquivo `infraestrutura/docker/docker-compose.yml` (os serviços legados **ClickHouse** e **Zookeeper** foram removidos).

Os serviços `.NET 11` e o Redis registram aliases DNS compatíveis com DNS-1035 na `tools_network` (`nievo-auth`, `nievo-core`, `nievo-analytics`, `redis-main`), garantindo paridade total com os nomes de `Service` do Kubernetes.

### Topologia dos Containers:

```mermaid
flowchart TD
    subgraph NetTools["tools_network (Aliases DNS-1035)"]
        KongContainer["kong-cp (Kong Gateway 3.7 DB-less :8000/:8001/:8002)"]
        WebContainer["nievo_web (Nginx 1.27 + React/Vite :8080 -> :80)"]
        RedisContainer["redish / alias redis-main (Redis 8.2 :6379)"]
        AuthContainer["nievo_auth / alias nievo-auth (.NET 11 :5090 -> :8080)"]
        CoreContainer["nievo_core / alias nievo-core (.NET 11 :5203 -> :8080)"]
        AnalyticsContainer["nievo_analytics / alias nievo-analytics (.NET 11 :5204 -> :8080)"]
    end

    subgraph NetPostgres["cluster_postgres"]
        PostgresNodeA[("postgres_nodea (PostgreSQL 16.9 Master :5432)")]
        PostgresNodeB[("postgres_nodeb (PostgreSQL 16.9 Replica :5433)")]
        AlembicRunners["alembic-auth / alembic-core (upgrade & downgrade - Python 3.15)"]
    end

    WebContainer -->|"VITE_BASE_*_URL (window.__ENV__)"| KongContainer
    KongContainer -->|"Rate Limit (DB 1)"| RedisContainer
    KongContainer -->|"/auth/api/..."| AuthContainer
    KongContainer -->|"/core/api/..."| CoreContainer
    KongContainer -->|"/analytics/api/..."| AnalyticsContainer

    AuthContainer --> PostgresNodeA
    AuthContainer --> PostgresNodeB
    AuthContainer --> RedisContainer
    CoreContainer --> PostgresNodeA
    CoreContainer --> PostgresNodeB
    CoreContainer --> RedisContainer
    AnalyticsContainer -->|"Somente Replica"| PostgresNodeB

    AlembicRunners -->|"alembic upgrade/downgrade"| PostgresNodeA
    PostgresNodeA -.->|"Streaming Replication"| PostgresNodeB
```

---

## ☸️ 3. Orquestração em Kubernetes (K8s)

A stack completa conta com manifestos oficiais em `infraestrutura/kubernets/manifest.yaml` e `infraestrutura/kubernets/kustomization.yaml`, provisionando **29 recursos Kubernetes** no namespace **`nievo-easy-fin`**:

- **Configuração e Segredos via Kustomize:** `Secret/nievo-env-secret` (a partir de `infraestrutura/docker/.env`), `ConfigMap/kong-declarative-config` (a partir do mesmo `kong.yml`) e `ConfigMap/postgres-config`.
- **Camada Stateful (`StatefulSets` + PVCs):** `postgres-nodea` (`5Gi`), `postgres-nodeb` (`5Gi`, réplica streaming) e `redis-main` (`2Gi`, Redis `8.2-m01-bookworm`) com Services `ClusterIP` e `Headless` seguindo DNS-1035.
- **Jobs de Migração Alembic:** `alembic-auth-upgrade` e `alembic-core-upgrade` (executados automaticamente após `initContainer` aguardar `postgres-nodea:5432`), além de `alembic-auth-downgrade` e `alembic-core-downgrade` criados em modo seguro `suspend: true` para rollback sob demanda.
- **Workloads de Aplicação e Gateway:** Deployments `.NET 11` (`nievo-auth`, `nievo-core`, `nievo-analytics` em `ClusterIP :8080`), `nievo-web` (`LoadBalancer :8080 -> :80` com injeção runtime de `window.__ENV__`) e `kong` (`kong/kong-gateway:3.7` DB-less com `kong-proxy` `LoadBalancer :8000/:8443` e `kong-admin` estritamente interno em `ClusterIP`).
- **Roteamento Externo (`Ingress/nievo-ingress`):** Roteamento baseado em host via NGINX Ingress para `app.nievo.br`, `api.nievo.br`, `auth.nievo.br`, `core.nievo.br` e `analytics.nievo.br`, além dos alvos locais no `makefile` (`make k8s-tunnel`, `make k8s-forward-web`, `make k8s-forward-kong`, `make k8s-forward-all`).

> Para o guia operacional passo a passo de pré-requisitos, formatação do `.env`, build e carregamento das 8 imagens Docker, aplicação com Kustomize/`kubectl`, migrações/rollback Alembic, Ingress e troubleshooting, consulte **[Deploy em Kubernetes (K8s)](../ProcedimentosOperacionais/deploy_kubernetes.md)**.
