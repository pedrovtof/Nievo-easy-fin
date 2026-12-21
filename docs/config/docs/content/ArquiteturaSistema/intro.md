# Arquitetura do Sistema

O **Nievo EasyFin** adota uma **arquitetura híbrida**, combinando um monólito robusto com microsserviços especializados para equilibrar a consistência do negócio com alta escalabilidade e isolamento de responsabilidades.

---

## 🏗️ Visão Geral da Arquitetura

```mermaid
flowchart TD
    Client["Client App (React / Vite / MUI)"]
    
    subgraph Gateway["API Gateway (Kong)"]
        Kong["Kong Gateway (Port 8000)"]
        RateLimit["Rate Limiter (Redis DB 1)"]
        JWTPlugin["JWT Auth Plugin"]
    end

    subgraph Backend["Serviços Backend"]
        AuthService["NievoEasyFin.Auth (C# / .NET 10) - Port 8081"]
        CoreService["NievoEasyFin.Core (C# / .NET 10) - Port 8082"]
        AnalyticsService["NievoEasyFin.Analytics (C# / .NET 10) - Local Port 5204"]
        DataService["Data Service (Python / Flask) - Port 8083"]
    end

    subgraph Database["Persistência Poliglota"]
        PostgresMaster[("PostgreSQL Master (Node A - Port 5432)")]
        PostgresReplica[("PostgreSQL Replica (Node B - Port 5433)")]
        RedisCache[("Redis Cache (Port 6379)")]
        ClickHouseCluster[("ClickHouse OLAP Cluster (Nodes A & B + Zookeeper)")]
    end

    Client -->|HTTP / REST| Kong
    Kong --> RateLimit
    Kong --> JWTPlugin
    Kong -->|/api/auth| AuthService
    Kong -->|/api/core| CoreService
    Kong -->|/api/data| DataService

    AuthService -->|user_details e journey| PostgresMaster
    AuthService -->|Read Replica| PostgresReplica
    AuthService -->|Cache / Tokens| RedisCache

    CoreService -->|accounts, goals, payment| PostgresMaster
    CoreService -->|Read Replica| PostgresReplica
    CoreService -->|Cache Bancos| RedisCache

    AnalyticsService -->|Read-Replica Only: AuthReplica / CoreReplica| PostgresReplica

    DataService -->|Analytics / Reports| ClickHouseCluster
    PostgresMaster -.->|Streaming Replication| PostgresReplica
```

---

## 🧩 Componentes Principais

### 1. Microsserviço de Autenticação e Segurança (`NievoEasyFin.Auth`)
- **Tecnologia:** C# / .NET 10.
- **Responsabilidades:** 
  - Gestão de usuários e status no schema `user_details` (`user_details.user` e `user_details.user_status`).
  - Gestão de login social SSO Google no schema `journey` (`journey.sso_provider` e `journey.user_provider_sso`).
  - Emissão e validação de tokens JWT (HS256 com claims customizadas).
  - Autenticação e verificação de senhas com hashing seguro PBKDF2.
  - Recuperação de senha por e-mail via PIN temporário (armazenado em cache Redis).
  - Gestão de termos de uso e auditoria de aceites (`journey.accept_terms` e `journey.users_accepted_terms`).
  - Pipeline HTTP padronizado via `ApiResponsePipelineExtensions` (`Startup.cs`), garantindo envelopes `ResponseApiSucess` e `ResponseApiError` com `code: [<enumId>]` em todos os endpoints públicos, `HealthCheck` (`343..350`) e interceptadores globais (`356..360`).

### 2. Monólito Core (`NievoEasyFin.Core`)
- **Tecnologia:** C# / .NET 10 (Arquitetura orientada a objetos com injeção de dependência).
- **Responsabilidades:**
  - Regras do domínio de contas e cartões no schema `accounts` (`accounts.bank`, `accounts.bank_type`, `accounts.user_bank`, `accounts.bank_card`, `accounts.bank_card_type`, `accounts.bank_card_flag`, `accounts.user_bank_card`).
  - Planejamento financeiro, metas de economia e categorização no schema `goals` (`goals.goals` e `goals.category`), implementados via `GoalModel` e `CategoryModel` com suporte a listagens paginadas via Dapper.
  - Lançamentos e transações de pagamento no schema `payment`.
  - Pipeline HTTP padronizado via `ApiResponsePipelineExtensions` (`Startup.cs`), garantindo envelopes `ResponseApiSucess` e `ResponseApiError` com `code: [<enumId>]` em todos os endpoints públicos, privados, `HealthCheck` (`351..355`) e interceptadores globais (`356..360`).

### 3. Microsserviço de Analytics (`NievoEasyFin.Analytics`)
- **Tecnologia:** C# / .NET 10 (`backend/NievoEasyFin.Analytics/analytics.csproj`, portas locais `http://localhost:5204` e `https://localhost:7282`, execução via `make dotnet-run-analytics`, alinhado a `DOCKER_NAME_ANALYTICS=analytics`).
- **Responsabilidades:**
  - Microsserviço `.NET` dedicado às operações analíticas (*Analytics*) referenciando a camada compartilhada `NievoEasyFin.Application` com arquitetura **estritamente somente-réplica** (`AuthReplica` e `CoreReplica`, sem jamais registrar `AuthOrigin` nem `CoreOrigin`).
  - Disponibiliza o endpoint administrativo de disponibilidade `GET /api/admin/v1/HealthCheck` (`[AllowAnonymous]`) via `HealthCheckController` e `IAnalyticsHealthCheckService` / `AnalyticsHealthCheckService`, retornando `GetAnalyticsHealthCheckResponse` (`{ "message": "Alive" }`) com código `361` (`HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE`).
  - Disponibiliza o endpoint público autenticado `GET /api/public/v1/payment/summary-balance` (`[Authorize]`) via `PaymentController`, `IAnalyticsPaymentService` / `AnalyticsPaymentService`, `AnalyticsUserModel` (EF Core `.AsNoTracking()` em `AuthReplica`) e `AnalyticsTransactionModel` (Dapper SQL parametrizado em `CoreReplica`), agregando entradas (`ENTRADA`), saídas (`SAIDA`) e saldo líquido diário (`YYYY-MM-DD`, excluindo `CANCELADO` e `ESTORNADO`) em janela máxima de 1 ano com paginação por dias distintos e códigos `EnumErrosApi` `362..372`.
  - Disponibiliza o endpoint público autenticado `GET /api/public/v1/payment/summary-goals` (`[Authorize]`) via `PaymentController`, `IAnalyticsPaymentService` / `AnalyticsPaymentService`, `AnalyticsUserModel` (`AuthReplica`) e `AnalyticsTransactionModel` (`CoreReplica`), agregando transações mensais (`YYYY-MM`, até 12 meses agrupados inclusivos com lookback máximo de 2 anos) por metas financeiras ativas e categorias com resolução sob demanda de hierarquias de subcategorias em memória (protegida contra ciclos), filtros opcionais de status/situação, paginação por metas ativas distintas, chaves dinâmicas `YYYY-MM` (`[JsonExtensionData]`) e códigos `EnumErrosApi` `373..388`.
  - Consumido diretamente pelo Dashboard Analítico (`/`) do frontend React/Vite via cliente `analyticsApi` (`VITE_BASE_ANALYTICS_URL`, porta local padrão `5204`), detalhado em [Dashboard Analítico (Analytics)](../Frontend/dashboard_analitico.md).
  - Pipeline HTTP padronizado via `ApiResponsePipelineExtensions` e `GlobalExceptionMiddleware` (`Startup.cs`), Swagger v1 (`"NievoEasyFin Analytics API"` com XML docs e Bearer JWT), FluentValidation (`CascadeMode.Stop`) e interceptadores globais (`356..360`).

### 4. Microsserviço de Análise e Inteligência (`Data Service`)
- **Tecnologia:** Python / Flask.
- **Responsabilidades:**
  - Processamento analítico de alto desempenho sobre o histórico financeiro.
  - Geração de relatórios consolidados e previsões consumindo dados do **ClickHouse**.

---

## 💾 Estratégia de Persistência Poliglota (Polyglot Persistence)

1. **PostgreSQL 16 (Relacional Transacional):**
   - Configurado em cluster Master-Replica (`postgres_nodea` e `postgres_nodeb`).
   - Dividido nos schemas `user_details`, `journey`, `accounts`, `goals` e `payment`.

2. **Redis 7 (Armazenamento em Memória):**
   - Cache de entidades bancárias (`BankCacheEntity`) e tipos de banco (`BankTypeCacheEntity`).
   - Armazenamento temporário de PINs de cadastro e redefinição de senha com TTL (Time-To-Live).
   - Backend dos contadores de Rate Limiting do Kong Gateway (database 1).

3. **ClickHouse (Banco Colunar OLAP):**
   - Armazenamento analítico otimizado para grandes volumes em cluster de 2 nós com coordenação via **Apache Zookeeper**.