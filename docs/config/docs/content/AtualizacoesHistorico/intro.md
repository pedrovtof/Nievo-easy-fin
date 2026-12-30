# Histórico de Alterações e Linha do Tempo (Changelog)

Este documento registra a **linha do tempo precisa** do desenvolvimento do **Nievo EasyFin**, construída a partir do histórico oficial de commits, ramificações (*branches*) e *Pull Requests* do repositório.

---

## ⏳ Linha do Tempo Visual do Projeto

```mermaid
timeline
    title Linha do Tempo do Desenvolvimento (Nievo EasyFin)
    section Q1 2026 (Fundação & Auth)
        Janeiro 2026 : Criação do Repositório : Documentação Inicial : Setup MkDocs via Docker
        Fevereiro 2026 : Models C# : Suporte PostgreSQL (Npgsql) : EasyFinDbContext (Auth)
        Março 2026 : Hashing PBKDF2 : API Singup : Padronização Swagger/DTOs
    section Q2 2026 (SSO, JWT & Frontend)
        Abril 2026 : Google SSO (OAuth2) : Tokens JWT (HS256) : Reset de Senha via SMTP/Redis
        Maio 2026 : Monólito Core Service : Migração Frontend para Vite + MUI
        Junho 2026 : Aceite de Termos de Uso (Auditoria Host/UserAgent) : Suíte de Testes
    section Q3 2026 (Domínio Core, Accounts, Goals & CI/CD)
        Julho 2026 : AccountsService : PostUserBanks : GetBanks Paginado
        Agosto 2026 : Catálogo de Cartões : Tipos, Bandeiras e UserBankCard
        Setembro 2026 : Schema Goals (Alembic) : Metas e Categorias : Pacotes .NET : CI/CD GitHub Actions
    section Q4 2026 (SOLID & APIs RESTful)
        Outubro 2026 : SOLID nas Interfaces (ISP/SRP) : Endpoints RESTful : Versionamento v1 Controllers
```

---

## 📜 Histórico Detalhado por Milestones e Pull Requests

### 📅 Dezembro / 2026 — Atualização do Submódulo `Nievo-AI` (#96), Padrão de Deploy Docker/Kubernetes & `.NET 11` (#94), Resumo Analítico por Metas (`summary-goals`), Resumo Analítico de Saldo (#92), Microsserviço Analytics (#87), Pipeline de CI do Frontend (#89), Enumeradores Tipados de Domínio (#58) e Atualização de Entidades Core (#79)
* **Issue #96 — Branch `chore/board-4-card-96-update-nievo-ai` — Atualização do Submódulo `Nievo-AI` (`1084f6c -> 192e77b`), Diretrizes Multi-IA, Symlinks (`devops-admin` + 26 skills DevOps/Locust) e Workflow `gemini-pr-review.yml`:**
  - **Submódulo `Nievo-AI` (`develop` @ `192e77b`):** Avanço do ponteiro de `1084f6c` para `192e77b`, incorporando o agente `devops-admin`, 25 skills modulares DevOps (`setup-devops`, `ci-cd`, `docker`, `kubernetes`, `nginx`, `kong-api-gateway`, `open-telemetry`, `prometheus`, `grafana-loki`, `grafana`, `openbao`, `rustfs`, `kafka`, `apache-iceberg`, `postgres`, `arcade-db`, `redis`, `mysql`, `mongo`, `clickhouse`, `cert-manager`, `letsencrypt`, `terraform`, `mega-linter` e `git-submodules`) e a skill `locust` para testes de massa por endpoint.
  - **Symlinks & Diretrizes Multi-IA:** Adição dos symlinks relativos `.agents/agents/devops-admin.md` (6 agentes) e das 26 novas skills em `.agents/skills/` (56 symlinks do `Nievo-AI`, preservando `.agents/skills/fluentassertions` e todos os 15 links virtuais Multi-IA), além da regeneração e validação sem drift dos 8 arquivos de diretrizes Multi-IA via `generate_directives.py`.
  - **CI/CD & Documentação:** Alinhamento do prompt de revisão automatizada em `.github/workflows/gemini-pr-review.yml` (*security issues*, *performance optimizations*, *best practices* e concisão) e atualização das seções de CI/CD e governança em `ProcedimentosOperacionais/intro.md`, `BoasPraticas/intro.md`, `docs/config/docs/index.md` e `README.MD` bilíngue.

* **Issue #94 — Branch `feature/board-4-card-94-deploy-pattern` — Atualização para `.NET 11`, Build Multi-Stage (`docker-bake.hcl`), Kong 3.7 DB-less, Stack Kubernetes (29 recursos) e CI/CD (`docker-build.yml`):**
  - **Atualização do Backend para `.NET 11` (`net11.0`):** Migração de todos os 5 arquivos `.csproj` (`analytics`, `application`, `auth`, `core`, `tests`) para `net11.0` e pacotes NuGet `11.x`, inclusão de `Microsoft.Bcl.Cryptography 11.0.1` (mitigando `GHSA-jhxf-6qff-p2jg`) e correção de precisão decimal no SQLite de testes (`482/482` testes passando, 0 warnings).
  - **Dockerfile Multi-Stage, `.dockerignore` e `docker-bake.hcl`:** Empacotamento unificado de **8 imagens** em `group "default"` (`nievo-analytics`, `nievo-auth`, `nievo-core` em `aspnet:11.0`; `nievo-web` em `nginx:1.27-alpine` com `40-env-config.sh` gerando `/usr/share/nginx/html/env-config.js`) e `group "all"` (adicionando os 4 runners Alembic em `python:3.15-slim-trixie` otimizado via `runner_alembic_base`).
  - **Remoção do ClickHouse/Zookeeper & Kong 3.7 DB-less:** Remoção de `infraestrutura/docker/clickhouse/`, atualização do `kong.yml` (`_format_version: "3.0"`) com **36 rotas explícitas cobrindo todos os 52 endpoints** (`auth-service`, `core-service`, `analytics-service`), `request-transformer` (`$(uri_captures[1])`), CORS (`PATCH`, `OPTIONS`), rate-limiting em Redis 8.2 (`config.redis.host: redis-main`) e remoção do plugin JWT (validado pelos serviços `.NET 11`), além de aliases DNS-1035 na `tools_network` do `docker-compose.yml` e `local all all trust` no `pg_hba.conf`.
  - **Injeção Runtime no Frontend (`window.__ENV__`) & Alinhamento de Rotas:** Introdução de `src/config/env.js`, `public/env-config.js` e `src/config/env.test.js` (`87/87` testes passando em 14 arquivos, 0 erros de lint) e correção das rotas de Auth User em `Register/api.js` e `ForgotPassword/api.js` para `/api/public/v1/User/...`.
  - **Stack Kubernetes (`infraestrutura/kubernets/`) & `makefile`:** Criação de `manifest.yaml` e `kustomization.yaml` (namespace `nievo-easy-fin`, **29 recursos**: `Secret/nievo-env-secret`, `ConfigMap/kong-declarative-config`, `ConfigMap/postgres-config`, StatefulSets + PVCs de `postgres-nodea`, `postgres-nodeb` e `redis-main`, Jobs Alembic upgrade + downgrade suspenso, Deployments `.NET 11`, `nievo-web`, `kong` DB-less, Services e `Ingress/nievo-ingress` `*.nievo.br`), alvos `make k8s-tunnel` / `make k8s-forward-*` e guia completo em [Deploy em Kubernetes (K8s)](../ProcedimentosOperacionais/deploy_kubernetes.md).
  - **CI/CD no GitHub Actions:** Criação do workflow `.github/workflows/docker-build.yml` (`Docker Build & Infra Validation` — validação de `40-env-config.sh`, build dos 8 targets via `docker/bake-action@v6`, `docker compose config`, `kong config parse` e `kubectl kustomize` + PyYAML nos 29 recursos) e atualização de `.github/workflows/backend-tests.yml` para `.NET 11.0.x`, `workflow_dispatch`, `permissions: contents: read` e `concurrency`.

* **Endpoint Público `GET /api/public/v1/payment/summary-goals` (`NievoEasyFin.Analytics`):**
  - **Contrato e Validação Plana (`GetPaymentSummaryGoalsRequest`, `GetPaymentSummaryGoalsValidatorAsync`, `PaymentController`):** Exposição da rota pública autenticada (`[Authorize]`) `GET /api/public/v1/payment/summary-goals` aceitando estritamente 6 query parameters case-insensitive (`page > 0`, `page_size` `1..50`, opcionais `transaction_status_id` / `transaction_situation_id`, obrigatórios `start_period` e `end_period` no formato `YYYY-MM`, `start_period <= end_period`, máximo de 12 meses agrupados inclusivos e lookback máximo de 2 anos do mês atual UTC).
  - **Consultas Somente-Réplica & Resolução em Memória (`AnalyticsTransactionModel`, `AnalyticsPaymentService`):** Validação prévia de usuário ativo em `AuthReplica` (`AnalyticsUserModel`), Query 1 parametrizada em `CoreReplica` (`GetPaymentSummaryGoalsTransactionsAsync`) agrupando `SUM(pt.amount)` com sinal original por `YYYY-MM` e categoria (excluindo `CANCELADO = 5` e `ESTORNADO = 6` quando status é omitido), Query 2 sob demanda (`GetUserCategoryGoalHierarchyAsync`, executada apenas quando há subcategorias com `GoalId == null && ParentCategory != null`) e resolução em memória (`ResolveActiveGoal`) com `Dictionary` + `HashSet<int>` contra ciclos, descartando metas inativas e paginando metas ativas distintas com chaves dinâmicas `YYYY-MM` DESC via `[JsonExtensionData]` (`GetPaymentSummaryGoalsResponse`, `PaymentSummaryGoalsDetailItemResponse`, `PaymentSummaryGoalsCategoryItemResponse`).
  - **Códigos `EnumErrosApi` (`373..388`):** Adição de `#region AnalyticsPaymentSummaryGoals` ao final do enumerador (`0..388`, preservando `0..372`, totalizando **52 endpoints** padronizados entre Auth, Core e Analytics).
  - **Testes Automatizados (`NievoEasyFin.Tests` — 482/482 passando, sendo 65 testes de Analytics):** Criação de `GetPaymentSummaryGoalsRequestBuilder.cs` e `GetPaymentSummaryGoalsAsyncTest.cs` (26 `[Fact]`: 15 BadRequest, 2 NotFound, 9 Success) e atualização de `AnalyticsServiceTestBase.cs`, `PaymentControllerPublicTest.cs` (11 `[Fact]`), `ResponseEnvelopeAndPipelineTest.cs` e `AllEndpointsEnumCodeContractTest.cs`.

* **Issue #92 — Branch `feature/board-4-card-92-dashboard-ai` — Endpoint Público `GET /api/public/v1/payment/summary-balance` (`NievoEasyFin.Analytics`):**
  - **Arquitetura Somente-Réplica (`NievoEasyFin.Analytics/Startup.cs`):** Registro exclusivo dos contextos `AuthReplica` e `CoreReplica` (sem `AuthOrigin` nem `CoreOrigin`), `AnalyticsUserModel`, `AnalyticsTransactionModel` e `IAnalyticsPaymentService -> AnalyticsPaymentService`.
  - **Endpoint Público Autenticado & Agregação Diária (`PaymentController`, `AnalyticsPaymentService`, `AnalyticsUserModel`, `AnalyticsTransactionModel`):** Exposição da rota pública autenticada (`[Authorize]`) `GET /api/public/v1/payment/summary-balance` aceitando estritamente `page`, `page_size` (`1..50`), `from_date` e `to_date` (janela máxima de `1 ano`), validando usuário ativo via EF Core `.AsNoTracking()` em `AuthReplica` antes de tocar `CoreReplica`, executando agregação diária (`TO_CHAR(t.pay_date, 'YYYY-MM-DD')`, excluindo `CANCELADO = 5` e `ESTORNADO = 6`, `COUNT(*) OVER()` sobre dias distintos, `ORDER BY Period DESC`, `LIMIT`/`OFFSET`) via Dapper SQL parametrizado em `CoreReplica` e totalizando `from_period`/`to_period` (`yyyy-MM-dd`), `total_income`, `total_outcome`, `total` e `details` (`list[dict]` por chave `YYYY-MM-DD`) com precisão `decimal` na camada de aplicação.
  - **Códigos `EnumErrosApi` (`362..372`):** Adição de `#region AnalyticsPaymentSummaryBalance` ao final do enumerador (`0..372`, preservando `0..361`, totalizando **51 endpoints** padronizados entre Auth, Core e Analytics).
  - **Testes Automatizados (`NievoEasyFin.Tests` — 450/450 passando, sendo 33/33 de Analytics):** Criação e atualização de `AnalyticsServiceTestBase.cs` (helper SQLite `TO_CHAR` suportando `YYYY-MM-DD` e `YYYY-MM`), `PaymentControllerPublicTest.cs` (6 `[Fact]`), `GetPaymentSummaryBalanceAsyncTest.cs` (20 `[Fact]`: 10 BadRequest, 3 NotFound, 7 Success cobrindo agrupamento diário, múltiplos lançamentos no mesmo dia, dias distintos no mesmo mês em `Period DESC`, janela exata de 1 ano/bissexto e paginação sobre dias distintos) e `GetPaymentSummaryBalanceRequestBuilder.cs`, além da atualização de `ResponseEnvelopeAndPipelineTest.cs` e `AllEndpointsEnumCodeContractTest.cs`.

* **Issue #87 — Criação do Microsserviço `NievoEasyFin.Analytics`:**
  - **Projeto Web API `.NET 10` (`backend/NievoEasyFin.Analytics/analytics.csproj`):** Adicionado à solução `backend/NievoEasyFin.slnx` sob `/NievoEasyFin.Analytics/` referenciando `NievoEasyFin.Application` (`application.csproj`) e referenciado por `NievoEasyFin.Tests` (`test.csproj`), com perfis locais em `Properties/launchSettings.json` (`http://localhost:5204` e `https://localhost:7282;http://localhost:5204`), alinhado a `DOCKER_NAME_ANALYTICS=analytics` e comando `make dotnet-run-analytics` no `makefile`.
  - **Pipeline Global e Startup (`backend/NievoEasyFin.Analytics/Startup.cs`):** Configuração de FluentValidation (`CascadeMode.Stop`), CORS, `InvalidModelStateResponseFactory` (`356`), Swagger v1 (`"NievoEasyFin Analytics API"` + XML docs + Bearer JWT), autenticação JWT Bearer com `CreateStandardizedJwtBearerEvents()` (`358`/`359`), `UseGlobalExceptionMiddleware()` (`360`) e registro de DI (`JsonWebTokenConfiguration` como `Singleton`, `JsonWebTokenService` e `IAnalyticsHealthCheckService -> AnalyticsHealthCheckService` como `Scoped`).
  - **Endpoint Administrativo `GET /api/admin/v1/HealthCheck`:** Implementação de `HealthCheckController` (`[AllowAnonymous]`), `IAnalyticsHealthCheckService`, `AnalyticsHealthCheckService` e `GetAnalyticsHealthCheckResponse` (`{ "message": "Alive" }`), adicionando `EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE = 361` (`[Description("Analytics service is alive.")]`) ao final do enumerador (`0..361`, totalizando 50 endpoints padronizados entre Auth, Core e Analytics).
  - **Testes Automatizados (`NievoEasyFin.Tests`):** Criação de `HealthCheckControllerAnalyticsTest.cs` (5 testes xUnit com logging via `ITestOutputHelper`) e atualização de `ResponseEnvelopeAndPipelineTest.cs` e `AllEndpointsEnumCodeContractTest.cs` (423 testes passando).

* **Issue #89 — Pipeline de CI para Testes do Frontend (`frontend-tests.yml`):**
  - **GitHub Actions (`.github/workflows/frontend-tests.yml`):** Criação do workflow `Frontend Tests` acionado em `pull_request` (sem filtro `paths`, espelhando `.github/workflows/backend-tests.yml`) e `workflow_dispatch`, com `permissions: { contents: read }`, `concurrency` agrupada por PR/branch com `cancel-in-progress: true`, Node.js `24.x` + cache `npm` (`frontend/web/package-lock.json`) e execução sequencial de `npm ci`, `npm run lint`, `npm test` e `npm run build` em `frontend/web`.
  - **Portabilidade dos Testes & Automação Local:** Proteção do glob em `frontend/web/package.json` (`"test": "node --test \"src/**/*.test.js\""`) para descoberta recursiva portátil das 10 suítes (67 testes) e implementação do alvo `make web-test` no `makefile`.

* **Issue #58 — Branch `feature/board-4-card-58-entity-type-enums`:**
  - **Enumeradores Tipados de Domínio (`NievoEasyFin.Application/Interfaces/Enum/`):** Criação dos 7 enumeradores alinhados às tabelas de domínio do PostgreSQL (`EnumBankType`, `EnumBankCardType`, `EnumBankCardFlag`, `EnumSchedulerType` com sentinela `DEFAULT = 0` `[Description("Default")]`, `EnumSsoProvider`, `EnumTransactionStatus` e `EnumTransactionType`), complementando `EnumTransactionSituation` e `EnumUserStatus`.
  - **Alinhamento de Contratos, Validadores, Models e Serviços Core:**
    - Tipagem das propriedades de domínio nos 7 DTOs de requisição (`PostUserBanksRequest`, `PostAccountsBanksRequest`, `PostBankCardRequest`, `GetBankCardRequest`, `GetPaymentTransactionRequest`, `PostPaymentTransactionRequest`, `PatchPaymentTransactionRequest`), `BankCardModel.GetBankCardsAsync` e `TransactionModel.GetPaymentTransactionAsync`.
    - **`POST /api/public/v1/Payment`:** Suporte a `scheduler = 0` (`EnumSchedulerType.DEFAULT`) gravando `scheduler_id = NULL` (equivalente a `null`), comparação por ID (`situation.Id == (int)EnumTransactionSituation.SAIDA`) e descrição explícita `"Scheduler identifier must be zero or greater."` em `POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER` (`165`).
    - **`PATCH /api/public/v1/Payment`:** `name` opcional (`When(x => x.Name != null)`, não vazio/espaços e máx. 150 chars); remoção da checagem `NO_FIELDS_TO_UPDATE` do validator mantendo `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE` (`261`) em `EnumErrosApi` apenas para estabilidade numérica (`PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED = 285`); `category_name` rejeitando vazio/espaços antes de I/O (`272`); `description` bloqueando `> 255` chars inclusive espaços em branco (`271`); `scheduler = 0` (`EnumSchedulerType.DEFAULT`) limpando `scheduler_id = NULL` e mensagem `"Scheduler identifier must be greater than -1."` em `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER` (`267`); leitura desconectada `.AsNoTracking()` em `TransactionModel.GetPaymentTransactionByIdAndUserIdAsync`.
    - **`GET /api/public/v1/Bank/card`:** Correção da validação nullable de `CardType` em `GetBankCardValidatorAsync` via `Valid((int?)x)`.
  - **Seeds Determinísticos (IDs Explícitos) e Downgrade Seguro no Alembic:** Atualização de 8 migrações de seed em Auth (`cfc9672516f6`) e Core (`130900e3dce0`, `261ef0065a37`, `9284eee391c3`, `a98361d60409`, `ce28e30461d9`, `ec155a6d740b`, `ee02405d95e2`) para inserir IDs explícitos correspondentes aos enums C#, além da limpeza prévia `DELETE FROM accounts.bank_card` no `downgrade()` de `b1de12c452e5_create_constrains_accounts.py`.

### 📅 Novembro / 2026 — Limpeza da Página de Configurações (#72), Detalhes do Usuário (#69), Valores Decimais em Transações (#66), Situação de Transações (#65), Integração Web Core API, Submódulo Nievo-AI e Correção de Unicidade de Cartões (#55)
* **Issue #72 — Branch `fix/card-72-remove-duplicated-settings`:**
  - **Endpoint `PATCH /api/public/v1/User`, Integração na Página Settings, Layout Vertical Empilhado, Padronização da Moeda Brasileira (`BRL` / `R$`), Bloqueio de Edição de E-mail e Limpeza de Campos:**
    - Criação da migração Alembic `85784eaa0427_add_new_user_prop_for_budget_alert.py` adicionando `budget_warning` (`BOOL DEFAULT false NOT NULL`) em `user_details.user`, implementação de `PatchUserRequest`, `PatchUserValidatorAsync`, `UserModel.UpdateUserConfigAsync`, `CoreUserService.PatchUser` e rota `PATCH /api/public/v1/User` no `UserController`, além de integração de `updateSettings` / `patchUser` no Frontend (`frontend/web/src/pages/Settings/api.js`, `index.jsx`, `View.jsx` e `mockData.js`) com componente reutilizável `NotificationPopup` (`frontend/web/src/components/NotificationPopup/`, popup `Snackbar` no topo da tela com timeout padrão `DEFAULT_NOTIFICATION_TIMEOUT = 3500` ms / 3.5 segundos) substituindo o `alert()` nativo do navegador, e testes unitários/integração (`PatchUserAsyncTest`, `UserServiceDirectTest`, `Settings.test.js`, `NotificationPopup.test.js`).
    - Reorganização do layout da página `Settings` (`frontend/web/src/pages/Settings/View.jsx`) para empilhar verticalmente tanto os cards de seção (`User Details`, `Security`, `Preferences` e ações) quanto os campos de perfil (`Full Name`, `Email Address`, `Phone Number`), com espaçamento compacto (`gap: 1`) entre os botões `Save Changes` e `Cancel`.
    - Remoção do seletor `Default Currency` da página `Settings` (`frontend/web/src/pages/Settings/View.jsx`), fixação da moeda em `BRL` no controlador e serviço (`index.jsx`, `api.js`) e padronização de todos os valores monetários exibidos nas telas do Frontend (`Dashboard`, `Transactions`, `Budget`, `Categories` e `MockGuidePopup`) para Real Brasileiro (`R$`).
    - Remoção do banner redundante `ProfileHeroCard` ("Authenticated Account Holder") e das exibições duplicadas de `Phone` e `User status` em `frontend/web/src/pages/Settings/View.jsx` (mantendo a exibição do status no `Header` principal e do telefone no campo `Phone Number` da seção `User Details` seguindo o Design System *"The Silent Navigator"*).
    - Bloqueio do campo `Email Address` (`disabled` e `readOnly`) em `View.jsx` e proteção contra alteração de `email` em `index.jsx`.
    - Remoção dos toggles não implementados (`Two-Factor Authentication (2FA)`, `Weekly Spending Digest` e `Unusual Activity Alerts`) em `View.jsx`, `index.jsx` e `api.js`.
    - Atualização da suíte de testes unitários do Frontend (`Settings.test.js`).

* **Issue #69 — Branch `feature/card-69-user-details`:**
  - **Endpoint de Detalhes do Usuário (`GET /api/public/v1/User/details`) e Exibição no Frontend:**
    - Implementação de `UserDetailsViews`, `GetUserDetailsRequest`, `GetUserDetailsResponse`, `GetUserDetailsValidatorAsync`, `UserModel.GetUserDetailsByEmail` (consulta com `INNER JOIN` entre `user_details."user"` e `user_details.user_status`), `CoreUserService.GetUserDetails` e rota `GET /api/public/v1/User/details` no `UserController`.
    - Integração no Frontend em `Header` (`frontend/web/src/components/Header/`) e `Settings` (`frontend/web/src/pages/Settings/`) sob o Design System *"The Silent Navigator"*, exibindo nome, e-mail, telefone e status do usuário autenticado, além de suporte ao endpoint em `mockData.js`.
    - Criação de testes unitários e de integração no Backend (`GetUserDetailsAsyncTest`, `UserServiceDirectTest`, `GetUserDetailsRequestBuilder`) e no Frontend (`Settings.test.js`).

* **Issue #66 — Branch `feature/card-66-transaction-decimal`:**
  - **Suporte a Valores Monetários Decimais (`Decimal` / `DECIMAL`) em Transações (`payment.transaction`):**
    - Alteração do tipo da propriedade `Amount` de `long`/`BIGINT` para `Decimal`/`DECIMAL` em `TransactionEntity`, `TransactionView`, `PostPaymentTransactionRequest`, `GetPaymentTransactionAsyncResponse`, `TransactionModel`, `PostPaymentTransactionValidatorAsync` (`GreaterThan(0.00m)`) e migração Alembic `05dfe2dffece_create_payment_tables.py`.
    - Adaptação da página `Transactions` no Frontend (`frontend/web/src/pages/Transactions/`) e `mockData.js` para validar no máximo 2 casas decimais na criação (`step="0.01"`, `min="0.01"`) preservando múltiplas casas decimais na exibição, com cobertura de testes unitários e de integração.

* **Issue #65 — Branch `feature/card-65-transaction-situation`:**
  - **Domínio de Situação de Transação (`payment.transaction_situation` — `Entrada` / `Saida`):**
    - Criação das migrações Alembic `a3b8cb1f9b53_create_situation_table_for_transaction.py`, `ee02405d95e2_insert_situation_values.py` e `e30ce4be995a_create_situation_constrain.py` adicionando a tabela `payment.transaction_situation`, seed inicial (`Entrada`, `Saida`), coluna `transaction_situation_id` em `payment.transaction` e constraint `fk_payment_transaction_situation`.
    - Implementação de `EnumTransactionSituation`, `TransactionSituationEntity`, `TransactionSituationView`, `TransactionSituationModel`, `GetPaymentTransactionSituationRequest`, `GetPaymentTransactionSituationAsyncResponse` e `GetPaymentTransactionSituationValidatorAsync`.
    - Adição do endpoint `GET /api/public/v1/Payment/situation` no `PaymentController` e `PaymentService`, além da inclusão de `transaction_situation` no `POST /api/public/v1/Payment` (com conversão automática de sinal contábil `Amount * -1` quando `situation.Name == "Saida"` e ajustes de limites de validação em `PostPaymentTransactionValidatorAsync`) e filtro `transaction_situation_id` / campo `situation` no `GET /api/public/v1/Payment`.
    - Atualização da página `Transactions` no Frontend (`frontend/web/src/pages/Transactions/`) seguindo o Design System *"The Silent Navigator"* com filtro de situação, seletor no modal de nova transação, badges tonais (`Entrada` / `Saida`) e suporte completo no `mockData.js`.
    - Criação e atualização de testes unitários e de integração no Backend (`GetPaymentTransactionSituationAsyncTest`, `PostPaymentTransactionAsyncTest`, `GetPaymentTransactionAsyncTest`, `PaymentControllerPublicTest`) e Frontend (`Transactions.test.js`).

* **Issue #55 — Branch `fix/card-55-user-bank-card`:**
  - **Validação de Unicidade de Cartão do Usuário (`idx_unic_user_bank_card`):**
    - Inclusão de verificação prévia em `CoreUserService.PostUserCard` utilizando `UserBankCardModel.GetUserBankCardByCardIdAndUserId(card.Id, user.Id)` para impedir exceção de banco na constraint `idx_unic_user_bank_card` (`card_id` + `user_id`).
    - Adição do código de erro `POSTUSERCARDASYNC_CORESERVICE_400_USER_CARD_ALREADY_EXISTS` em `EnumErrosApi` retornando `400 Bad Request` quando o usuário já possui o cartão ativo cadastrado.
    - Expansão da cobertura de testes unitários e de integração em `PostUserCardAsyncTest` e `UserServiceDirectTest`.

### 📅 Outubro / 2026 — Refatoração SOLID de Interfaces, Endpoints RESTful e Versionamento v1
* **Branch `fix/endpoint-services-filepath` (`390e5f4`, `bf34034`, `c27d6d0`):**
  - **Adequação aos Princípios SOLID:**
    - **Interface Segregation Principle (ISP):** Desacoplamento da interface monolítica `IAccountsService` em interfaces granulares com responsabilidades estritas: `ICardService` (tipos e bandeiras), `IPublicBankService` (consulta de bancos e cartões de bancos), `IPrivateBankService` (criação de bancos e cartões no catálogo global) e `IUserService` (recursos do usuário autenticado: contas bancárias, cartões, metas e categorias).
    - **Composição de Interfaces:** Criação de `IBankService` (unindo `IPublicBankService` e `IPrivateBankService`) e `IAccountsService` (herdando `ICardService`, `IBankService` e `IUserService`) mantendo alta coesão e baixo acoplamento.
    - **Single Responsibility Principle (SRP):** Segregação de responsabilidades no serviço de autenticação entre `IUsersService` (criação de usuários tradicionais e SSO, além do ciclo de redefinição de senha com PIN) e `IAuthenticatorService` (autenticação de sessão, validação de e-mail e consulta de termos).
    - **Injeção de Dependências (DIP):** Registro individualizado de `ICardService`, `IPublicBankService`, `IPrivateBankService`, `IUserService` e `IAccountsService` no container IoC do `Startup.cs` do Core.
  - **Padrões de API RESTful e Versionamento v1:**
    - **Descentralização dos Controllers:** Divisão do antigo `AccountsController` monolítico em controladores temáticos orientados a recursos:
      - `UserController` (`/api/public/v1/User`): rotas `/banks`, `/bank-card`, `/goal` e `/category` para manipulação de recursos do usuário logado.
      - `BankController` Público (`/api/public/v1/Bank`): rotas `/` e `/card` para consulta de catálogo.
      - `CardController` (`/api/public/v1/Card`): rotas `/type` e `/flag` para metadados de cartões.
      - `BankController` Privado (`/api/private/v1/Bank`): rotas `/` e `/card` para cadastro administrativo de bancos e produtos de cartão.
    - **Ajustes de Rotas em Auth:** Migração do fluxo de redefinição de senha (`password-reset`) do `AuthenticatorController` para o `UsersController` (`/api/public/v1/Users/password-reset` para POST e PATCH).
    - **Organização Física dos Controllers:** Reestruturação da árvore de diretórios dos controladores com pastas explícitas de versão (`Controllers/Public/v1/`, `Controllers/Private/v1/`, `Controllers/Admin/v1/`).
    - **Atualização da Suíte de Testes:** Atualização das classes base e testes unitários (`AccountsTestBase`, `UsersServiceTestBase`, `PatchResetPasswordAsyncTest`, `PostResetPasswordAsyncTest`) para refletir a nova injeção de dependência das interfaces segregadas.
    - **Atualização das Rotas no Frontend:** Endpoint path no frontend atualizados (`c27d6d0`).

* **Branch `add-gemini-pr-review` (`378c1a0`):**
  - **Update Gemini model:** Atualizado o modelo do Gemini para `2.5-flash`.

* **PR #53 — Branch `Fix/change-responsability-from-account-service` (`01627aa`, `d225a03`):**
  - **Segregação de Responsabilidades (AccountsService):**
    - Desmembramento do serviço monolítico `AccountsService` de acordo com as responsabilidades dos controladores em `BankService`, `CardService` e `UserService`.
    - Remoção de `AccountsService` e da interface `IAccountsService`.
    - Atualização das configurações de Injeção de Dependência (DI) no `Startup.cs` do Core e Auth com ligações diretas `AddScoped`.
    - Adição de testes para `BankController`, `CardController` e serviços individuais segregados.

* **Branch `Feat/Payment` (`c7f013f`):**
  - **Resolução de Conflitos e Extração de PaymentService:** Extraído o `PaymentService` para resolver conflitos da segregação do `AccountsService` na branch de Payment.

### 📅 Setembro / 2026 — Domínio de Metas & Categorias, Pipeline de CI/CD e Infraestrutura
* **PR #48 — `Feat(build): add a ci-cd test` (`7b96f62`):**
  - Implementação da pipeline automatizada de integração contínua (CI/CD) no GitHub Actions (`.github/workflows/backend-tests.yml`), acionada em todo Pull Request com setup de runner .NET 10.0.x, restore, build e execução de `dotnet test`.
  - Criação da classe auxiliar `NievoEasyFin.Tests/Mocks/Helpers/TestEnvironment.cs` para injeção idempotente de variáveis de ambiente em memória, desacoplando a suíte de testes de arquivos `.env` em disco.
  - Refatoração das classes de teste base (`AuthenticatorServiceTestBase`, `UsersServiceTestBase`, `AccountsServiceTestBase`) para garantir execução isolada.
* **PR #47 — `Feat/get goals and categories` (`78101a2`):**
  - Implementação dos endpoints de consulta paginada `GET /api/public/v1/Accounts/user:goal` e `GET /api/public/v1/Accounts/user:category` no `AccountsController`.
  - Criação de views de leitura otimizadas com Dapper:
    - `UserGoalView`: paginação via *window function* `count(*) over() as Records`, ordenação por ID e filtros por estado ativo.
    - `UserCategoryView`: `LEFT JOIN` entre `goals.category` e `goals.goals` retornando o nome e descrição da meta vinculada.
  - Adição de DTOs (`GetUserGoalRequest`, `GetUserGoalResponse`, `GetUserCategoryRequest`, `GetUserCategoryResponse`) e validadores FluentValidation (`GetUserGoalValidatorAsync`, `GetUserCategoryValidatorAsync`).
  - Criação de builders de requisição (`GetUserGoalRequestBuilder`, `GetUserCategoryRequestBuilder`) e suíte completa de testes unitários (`GetUserGoalAsyncTest.cs`, `GetUserCategoryAsyncTest.cs`).
* **PR #46 — `Feat/category` (`f8007ae`):**
  - Criação do endpoint de cadastro de categorias financeiras do usuário (`POST /api/public/v1/Accounts/user:category`).
  - Mapeamento da entidade `CategoryEntity` na tabela `goals.category` e implementação do modelo `CategoryModel`.
  - Implementação da **regra de negócio de exclusividade mútua**: uma categoria deve ser vinculada obrigatoriamente a uma meta (`goal > 0`) OU a uma categoria pai (`parent_category > 0`), sendo rejeitadas requisições com ambos ou nenhum (`POSTUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_BE_CREATED_WITH_ONE_GOAL_OR_PARENT`).
  - Validação de existência da categoria pai, unicidade de nome ativo por usuário e testes unitários com builder (`PostUserCategoryAsyncTest.cs`).
  - Registro de `DbSet<CategoryEntity> Category` em `AuthDbContext.cs` e injeção no container DI do `NievoEasyFin.Core/Startup.cs`.
* **PR #45 — `Feat/goals` (`9166a18`):**
  - Criação do endpoint de cadastro de metas orçamentárias (`POST /api/public/v1/Accounts/user:goal`).
  - Mapeamento da entidade `GoalEntity` na tabela `goals.goals` e modelo `GoalModel`.
  - Criação de DTOs e validações: `PostUserGoalRequest`, `PostUserGoalValidatorAsync` (validação de `amount > 0`, prazo futuro `expire_at > DateTime.Today` e nome de 2 a 99 caracteres).
  - Regra de unicidade de nome para metas ativas por usuário (`POSTUSERGOALASYNC_CORESERVICE_400_GOAL_ALREADY_EXIST`).
  - Registro de `DbSet<GoalEntity> Goal` em `AuthDbContext.cs`, injeção em `Startup.cs` e suíte de testes com builder (`PostUserGoalAsyncTest.cs`).
* **PR #44 — `Update(dotnet): package` (`86a87e8`):**
  - Atualização abrangente de pacotes NuGet em todos os projetos da solução (`NievoEasyFin.Application`, `NievoEasyFin.Auth`, `NievoEasyFin.Core` e `NievoEasyFin.Tests`), alinhando dependências com o .NET 10.
* **PR #43 — `Feat(alembic): add new tables for schema goals` (`091475c`):**
  - Criação das migrações Alembic `2aaf6a5ab21b_create_goals_tables.py` e `7159b0d736ad_create_goals_constrains.py`.
  - Definição estrutural das tabelas `goals.goals` e `goals.category`.
  - Criação da constraint relacional `fk_goals_category` conectando `goals.category(goals_id)` a `goals.goals(id)`.
  - Criação de índices de busca (`idx_goals_category_parent`, `idx_goals_category_active`, `idx_goals_category_user`, `idx_goals_user`, `idx_goals_active`, `idx_goals_expire_at`).
  - Atribuição de permissões de `USAGE`, DML e sequences aos usuários de banco `cross_database_user` e `app_core_service_efn`.
* **PR #42 — `Docs: update docs and chancelog using the current state of the project and the history (git)` (`a50bae5`):**
  - Revisão e reorganização global da documentação técnica no MkDocs com inclusão de diagramas Mermaid, mapeamento de persistência poliglota, catálogo de APIs e histórico detalhado.
* **PR #41 — `Update/get-banks-path-to-public` (`b3b2c0f`, `4132338`):** Alteração da rota do endpoint de listagem de bancos para o caminho público (`/api/public/v1/Accounts/banks`).
* **PR #40 — `add/ci-compose-infra-down` (`9c0375b`, `7acd1f1`):** Inclusão de novas opções no `Makefile` para derrubar a infraestrutura (`make infra-down`) e atualização das variáveis de ambiente de exemplo.

---

### 📅 Agosto / 2026 — Domínio Financeiro: Cartões de Crédito/Débito e Bandeiras
* **PR #39 — `Feat/flag-card` (`89ce6be`, `8ad5bce`, `29162d8`):** Implementação da tabela `accounts.bank_card_flag`, suporte às bandeiras de cartão (Visa, Mastercard, Elo, Amex), migração no Alembic e testes de integração.
* **PR #38 — `Feat/user-card` (`015fd56`, `9441e68`, `4aa809a`, `76cce86`):** Criação dos endpoints de cadastro e consulta de cartões de banco vinculados ao usuário (`GET` e `POST /api/public/v1/Accounts/user:bank-card`) na tabela `accounts.user_bank_card`.
* **PR #37 — `feat/get-bank-card` (`908ec7c`, `13626f2`, `383faa1`):** Endpoints para consulta do catálogo de cartões de banco com filtros por tipo, instituição e bandeira (`GET /api/public/v1/Accounts/bank-card`).
* **PR #36 — `Feat/card-bank` (`16f0aff`, `bbbf657`, `a652bb4`):** Criação dos endpoints para listagem de tipos de cartão (`GET /card-type`) e adição da coluna `flag_id` na tabela `accounts.bank_card`.
* **PR #35 — `Feat/get-user-bank` (`152d61b`, `59b4e64`, `d9f83ba`):** Criação do endpoint `GET /api/public/v1/Accounts/user-banks` para listagem de contas do usuário logado e expansão da suíte de testes.

---

### 📅 Julho / 2026 — Domínio Core: Contas Bancárias e Instituições Financeiras
* **PR #34 — `Feat/get-banks` (`5713238`, `944c4a0`, `7274dd3`):** Implementação do endpoint de busca paginada de bancos (`GET /Accounts/banks`) com testes unitários.
* **PR #33 — `Feat/user-bank` (`3fe8572`, `455eaf2`, `6c1db7f`):** Implementação do endpoint de vínculo de conta bancária ao usuário (`POST /Accounts/user-banks`) gravando na tabela `accounts.user_bank`.
* **PR #32 — `Feat/Accounts-service` (`69ca01c`, `8843f64`):** Criação da estrutura base do serviço `AccountsService` no monólito Core.

---

### 📅 Junho / 2026 — Aceite Obrigatório de Termos de Uso e Deploy do Core
* **PR #31 — `Create test for get terms users` (`c2b7554`):** Criação da suíte de testes unitários para consulta do histórico de termos aceitos por usuário.
* **PR #30 — `Fix: deploy core service` (`e9bb499`):** Ajustes de configuração para deploy do monólito Core.
* **PR #26 / #27 / #28 / #29 — `feat-implement-get-accept-terms` (`e9c7dae`, `2d7a985`):** Endpoint `GET /accept-terms:singup` e integração da página de exibição de Termos de Uso no frontend.
* **PR #25 — `feat/auth/accept-terms` (`707e7ea`):** Obrigatoriedade de aceite dos Termos de Uso (`accept_terms: true`), criação das tabelas `journey.accept_terms` e `journey.users_accepted_terms` (com metadados JSON de Host e User-Agent para auditoria legal).

---

### 📅 Maio / 2026 — Migração Histórica do Frontend, Testes e Criação do Core
* **PR #21 / #22 / #23 — `feat/frontend-refactor` (`4d4d6ba`, `0342a35`, `992459f`):** **Migração do Frontend**: Substituição do bundler Next.js + Tailwind pelo **Vite 6** + **Material UI (MUI v6)**, adoção do padrão modular de 4 arquivos (`index.jsx`, `View.jsx`, `styles.js`, `api.js`) e rotas protegidas (`ProtectedRoute` / `PublicRoute`).
* **PR #19 / #20 — `Feat/core-service` & `Update/docs_build` (`89e70a7`, `c851830`):** Rename do namespace global da solução para `NievoEasyFin`, criação do projeto Monólito `NievoEasyFin.Core` e expansão da documentação MkDocs.
* **PR #16 / #17 / #18 — `Feat/users-service-tests` (`f90fa9a`, `1abd371`, `e44a638`):** Implementação da infraestrutura de testes unitários/integrados para `UsersService` e `AuthenticatorService`.

---

### 📅 Abril / 2026 — Autenticação JWT, SSO Google e Recuperação por E-mail
* **PR #13 — `license-add` (`479dc8d`):** Adição da Licença MIT ao repositório.
* **PR #12 — `Feat/healthCheck` (`856aea6`):** Endpoints administrativos de verificação de conectividade com Redis e servidor SMTP.
* **PR #11 — `Feat/reset-password` (`4bc78a3`, `8b409b5`, `8302605`):** Fluxo completo de redefinição de senha por PIN numérico de 6 dígitos. Integração com Redis (`redis_main`) e envio de e-mails via SMTP/MailKit (`SmtpProvider`).
* **PR #9 / #10 — `Feat/login` & `Feat/login-sso` (`786812e`, `b9c6df7`):** Implementação dos endpoints de login local e SSO, emissão e assinatura de tokens JWT (`HS256`), extensões de ClaimsIdentity e autorização Swagger.
* **PR #7 / #8 — `Feature-auth/create-user-endpoint` & `Fix/Google-sso-project-validate` (`dbfbc1a`, `8c5c87e`):** Cadastro via Google SSO (`POST /singup-sso`) e validação estrita do `client_id` (claim `aud`) no GCP.

---

### 📅 Março / 2026 — Hashing de Senhas (PBKDF2) e Estruturação das APIs
* **Cadastro e Segurança (`94801d1`, `fa94618`, `fd705e5`):** Implementação da criptografia de senhas por PBKDF2 (`CryptoPasswordService`) e primeiro endpoint de criação de conta (`POST /singup`).
* **Swagger e Template API (`8e9eb5d`, `474feb5`):** Padronização das respostas de API (`ResponseApiSucess` / `ResponseApiError`) e documentação Swagger.

---

### 📅 Fevereiro / 2026 — Contexto de Banco de Dados C# e PostgreSQL
* **PR #5 / #6 — `Create/infra-and-user-models` & `Create/csharp-context-auth-db` (`f3d4118`, `c43e932`):** Implementação da classe `EasyFinDbContext` no C# com suporte a PostgreSQL Npgsql, conectando aos schemas `user_details` e `journey`.

---

### 📅 Janeiro / 2026 — Criação do Repositório e Setup Inicial
* **PR #1 / #2 / #3 / #4 (`Basic/intro-doc`, `Update/docs-change-from-readme-to-mkdocs`):** Commit inicial (`77f985e`), documentação inicial do produto e migração da documentação para **MkDocs Material** via Docker.
