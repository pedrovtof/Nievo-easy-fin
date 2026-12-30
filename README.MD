# Portugues - BR

# Introdução

O produto foi idealizado mediante um conflito pessoal de seu programador, onde existia a necessitava registrar seu fluxo de gastos diários para entender seu custo de vida e caixa.

O software foi desenvolvido para substituir uma planilha utilizada anteriormente pelo programador localizada no Google drive, que continha abas de gráficos dinâmicos e celulas para inserir valores. A Problematica da planilha são as funções que por muitas vezes podiam gerar erros por estarem fortemente ligadas aos gráficos e a necessidade constante de trocar de planilha a cada ano.

Podemos concluir que a planilha carecia de consistencia de dados e flexibilidade na manutenção.

## O porque das tecnologias?

Antes de verificamos as escolhas de Stack (estrutura e tecnologias de um produto), nos é exigido o entendimento do software para fins acadêmicos e sem investimento prévio, limitando as escolhas de tecnologias do seu desenvolvedor.

```mermaid
flowchart TD

 local["Maquina local"]

 subgraph Frontend["Frontend (Nginx 1.27 + window.__ENV__)"]
        vite["React 19 / Vite 7"]
        mui["MUI (Material UI)"]
        nginx["nievo-web (40-env-config.sh)"] --> vite
        nginx --> mui
  end
 subgraph Cicd["CI/CD (GitHub Actions)"]
        git["GitHub"]
        gitA["backend-tests.yml (.NET 11) / frontend-tests.yml (Node 24) / docker-build.yml (8 targets + K8s)"]
        git --> gitA
  end
 subgraph K8S["Kubernetes (namespace: nievo-easy-fin - 29 recursos)"]
        ingress["NGINX Ingress (*.nievo.br) / LoadBalancers"]
        kong["Kong Gateway 3.7 DB-less (36 rotas / 52 endpoints)"]
        rateLimit["Rate Limiting (Redis 8.2 DB 1) + CORS + Request Transformer"]
        dotnetPods["nievo-auth / nievo-core / nievo-analytics (.NET 11)"]
        alembicJobs["Jobs Alembic (Python 3.15 - upgrade e downgrade suspenso)"]
        ingress --> kong
        kong --> rateLimit
        kong --> dotnetPods
  end
 subgraph Backend["Backend & Empacotamento"]
        bake["Dockerfile Multi-Stage + docker-bake.hcl (8 targets)"] --> K8S
  end

 subgraph Database["Persistencia (Docker Compose / StatefulSets K8s)"]
    subgraph Cluster["Cluster PostgreSQL 16.9"]
        dbCore[("postgres-nodea (Master :5432)")]
        dbCoreRR[("postgres-nodeb (Replica :5433)")]
    end

  dbMemory[("redis-main (Redis 8.2 :6379)")]
  dbCore -.->|"Streaming Replication"| dbCoreRR
  alembicJobs --> dbCore
  dotnetPods --> Cluster
  dotnetPods --> dbMemory
 end

 local --> Backend
 local --> Frontend
 local --> Database

 Backend --> Cicd
 Frontend --> Cicd
 Database --> Cicd
```

As tecnologias escolhidas de programação

* C# (`.NET 11` / `net11.0`)
* Python `3.15` (migrações versionadas Alembic)
* JavaScript (`Node.js 24` / `React 19` / `Vite 7`)

### Infraestrutura

A aplicação opera de forma containerizada via **Docker Buildx Bake**, **Docker Compose** (`infraestrutura/docker/`) e **Kubernetes** (`infraestrutura/kubernets/`):

* **Build Multi-Stage (`Dockerfile`, `.dockerignore` e `docker-bake.hcl`):** Empacota **8 imagens** organizadas em `group "default"` (`nievo-analytics`, `nievo-auth`, `nievo-core` em `mcr.microsoft.com/dotnet/aspnet:11.0` e `nievo-web` em `nginx:1.27-alpine` com `infraestrutura/docker/web/40-env-config.sh` gerando `/usr/share/nginx/html/env-config.js` no startup) e `group "all"` (adicionando os 4 runners Alembic `runner-alembic-core-upgrade`, `runner-alembic-core-downgrade`, `runner-alembic-auth-upgrade` e `runner-alembic-auth-downgrade` em `python:3.15-slim-trixie` otimizado via `runner_alembic_base`).
* **Kong Gateway `3.7` DB-less (`infraestrutura/docker/tools/kong/kong.yml`):** Compartilhado integralmente entre Docker Compose (via aliases DNS-1035 na `tools_network`: `nievo-auth`, `nievo-core`, `nievo-analytics`, `redis-main`) e Kubernetes (`ConfigMap/kong-declarative-config`), mapeando **36 rotas explícitas cobrindo todos os 52 endpoints** (`/auth/api/...`, `/core/api/...`, `/analytics/api/...`), `request-transformer` (`$(uri_captures[1])`), CORS (`PATCH`, `OPTIONS`) e `rate-limiting` em Redis `8.2` (`config.redis.*`). O plugin JWT no Kong foi removido, delegando a validação integral aos serviços `.NET 11`. Os serviços legados **ClickHouse** e **Zookeeper** foram removidos da infraestrutura.
* **Stack Kubernetes (`infraestrutura/kubernets/manifest.yaml` e `kustomization.yaml`):** Provisiona **29 recursos** no namespace `nievo-easy-fin` via `kubectl kustomize --load-restrictor=LoadRestrictionsNone infraestrutura/kubernets/ | kubectl apply -f -` — incluindo `Secret/nievo-env-secret`, `ConfigMap/kong-declarative-config`, `ConfigMap/postgres-config`, StatefulSets + PVCs (`postgres-nodea` 5Gi, `postgres-nodeb` 5Gi, `redis-main` 2Gi), Jobs Alembic de upgrade automático e downgrade suspenso (`suspend: true`), Deployments `.NET 11` / `nievo-web` / `kong`, Services (`ClusterIP`, `Headless`, `LoadBalancer`) e `Ingress/nievo-ingress` (`*.nievo.br`), além dos atalhos locais `make k8s-tunnel`, `make k8s-forward-web`, `make k8s-forward-kong` e `make k8s-forward-all`. Consulte o guia completo em [Deploy em Kubernetes (K8s)](docs/config/docs/content/ProcedimentosOperacionais/deploy_kubernetes.md).
* **Pipelines de CI/CD (`.github/workflows/`):**
  * `backend-tests.yml`: `.NET 11.0.x`, restore, build e `dotnet test` (`482/482` testes passando, 0 warnings), acionado em `pull_request` e `workflow_dispatch`.
  * `frontend-tests.yml`: Node.js `24.x`, `npm ci`, `npm run lint`, `npm test` (`87/87` testes passando) e `npm run build`.
  * `docker-build.yml` (`Docker Build & Infra Validation`): valida `40-env-config.sh`, compila os 8 targets via `docker/bake-action@v6` (`targets: all`, `push: false`, caches GHA isolados) e valida `docker compose config`, `kong config parse` e `kubectl kustomize --load-restrictor=LoadRestrictionsNone` + auditoria PyYAML dos 29 recursos Kubernetes.
  * `gemini-pr-review.yml` (`Gemini PR Review`): revisão automatizada de Pull Requests com `gemini-2.5-flash` verificando princípios SOLID/DI, segurança, performance, boas práticas, tratamento de exceções e otimização de consultas.
* **Governança Multi-IA (`Nievo-AI`):** Submódulo `Nievo-AI` na branch `develop` (`192e77b`) provendo 6 agentes especializados (incluindo `devops-admin`), 56 skills linkadas em `.agents/skills/` (incluindo 25 skills DevOps e `locust`, além da skill local `fluentassertions`) e 8 arquivos de diretrizes Multi-IA sincronizados (`AGENTS.md`, `CLAUDE.md`, `DEEPSEEK.md`, `GEMINI.md`, `.github/copilot-instructions.md`, `.cursor/rules/nievo-rules.mdc`, `.windsurf/rules/nievo-rules.md` e `.clinerules/nievo-rules.md`).

### Front-end

Desenvolvido em **React 19 com Vite 7**, utilizando **MUI (Material UI)** como biblioteca de componentes e estilização sob o Design System **"The Silent Navigator"** (temas duais Stitch **Ethos Clarity** Light e **Nocturnal Calm** Dark organizados em `src/core/theme/` — `globals.css`, `lightTheme.js`, `darkTheme.js` com tokens semânticos `palette.analytics` e `index.jsx` — com sincronização global de `data-theme` entre `ThemeContext.jsx` e `--app-background-default` em `index.css` para eliminar vazamento claro no `body` em Dark Mode) e internacionalização bilíngue reativa em `src/core/global/` (**`pt-br`** padrão e **`en-us`**, 107 chaves com paridade 1:1 via `LanguageProvider` / `useLanguage` em `main.jsx`, preservando compatibilidade com `useText()`). A configuração de URLs e flags de ambiente adota precedência **runtime-first** via `window.__ENV__` (`src/config/env.js`, `public/env-config.js` e script de entrada Nginx `infraestrutura/docker/web/40-env-config.sh`), permitindo apontar a mesma imagem `nievo-web:latest` para diferentes ambientes/gateways (`http://localhost:8000/{auth,core,analytics}` ou `http://api.nievo.br/{auth,core,analytics}`) sem rebuild, com rotas de cadastro e recuperação de senha alinhadas ao padrão singular `/api/public/v1/User/...`. A rota raiz **`Dashboard` (`/`)** é composta por 7 seções modulares (`DashboardHeaderBar`, `BalanceFiltersBar`, `BalanceKpiSection`, `BalanceEvolutionChart`, `CategoryAllocationChart`, `DailyBalanceSection` e `GoalsSummarySection`) apoiadas por 3 templates reutilizáveis (`src/core/templates/`: `MetricSummaryGridTemplate`, `AnalyticsPanelTemplate` e `PaginationBarTemplate`) seguindo as telas Stitch *`Financial Control Dashboard`* e *`Goals & Budget Planning`*, integrando-se em modo somente-leitura à API `NievoEasyFin.Analytics` via cliente `analyticsApi` nos endpoints `GET /api/public/v1/payment/summary-balance` e `GET /api/public/v1/payment/summary-goals`. Conta ainda com navegação dedicada na Sidebar, cabeçalho superior modular **`Header`** com superfície *frosted glass* adaptativa ao tema e contraste WCAG 2.1 AA+ (`resolveHeaderThemeStyles` / `hexToRgba`), componente reutilizável de notificação no topo da tela (`NotificationPopup` com timeout padrão de `3500` ms / 3.5 segundos), modais reutilizáveis **`EntityEditModal`** (baseado no Stitch `Entity Edit Modal Template`, com `EntitySwitcherTrack`, `EntityEditToggleCard` e sem botão de exclusão) e **`EntityDeleteModal`** (com explicação das consequências de cascata acima dos botões `CANCEL` e `CONFIRM`), otimização de performance e isolamento de renderização nas 5 telas Core (*scrim* translúcido rápido sem `backdropFilter` em tela cheia, `contain: 'layout paint style'`, `disableScrollLock`, transição `120ms/90ms`, desmontagem antecipada, `useText()` estável e `*MainContent` em `React.memo` + `useCallback`), página de perfil e configurações (`Settings` consumindo `GET /api/public/v1/User/details` e `PATCH /api/public/v1/User`), padronização monetária em Real Brasileiro (`BRL` / `R$`), integração completa de CRUD (`GET`/`POST`/`PUT`/`PATCH`/`DELETE`) com as APIs do Core (`Transactions / Payment`, `Banks`, `Cards`, `Goals & Budget` e `Categories`) e suporte integral a dados simulados (`mockData.js`, incluindo simulação das cascatas `DELETE` e dos endpoints analíticos `summary-balance` e `summary-goals`). Dispõe de suíte híbrida de testes automatizados (`npm test`: `node --test "src/**/*.test.js" && vitest run` — **87 testes em 14 arquivos**: 77 testes unitários/contrato via `node --test`, incluindo `src/config/env.test.js`, + 10 testes UI via Vitest 5, React Testing Library e `jsdom`, executável localmente via `make web-test`) e pipeline de CI no GitHub Actions (`.github/workflows/frontend-tests.yml`, rodando `npm ci`, `npm run lint`, `npm test` e `npm run build` em Node.js `24.x` a cada Pull Request e via `workflow_dispatch`, em paralelo a `.github/workflows/backend-tests.yml` e `.github/workflows/docker-build.yml`). Servido em produção via container `nginx:1.27-alpine` (`nievo-web:latest`).

### Back-end

Estrutura composta por (todos os 5 projetos `.csproj` atualizados para **`.NET 11` / `net11.0`**, com pacotes NuGet `11.x`, `Microsoft.Bcl.Cryptography 11.0.1` mitigando `GHSA-jhxf-6qff-p2jg` e **482/482 testes xUnit passando com 0 warnings**):

* Monólito em C# / `.NET 11` (`NievoEasyFin.Core`, container `:8080` / dev `:5203`, Kong `/core`): gerencia criação, consulta, atualização sem inativação (`PUT`/`PATCH` preservando `active = true`) e remoção lógica/cancelamento (`DELETE`) de contas bancárias (`POST`/`PUT`/`DELETE /api/public/v1/User/banks`, com inativação determinística de conta única em `accounts.user_bank`, preservação de cartões compartilhados quando outra conta ativa usa o mesmo `bank_id` e cancelamento de transações associadas sem alterar `accounts.bank`/`accounts.bank_card`), cartões de usuário (`POST`/`PUT`/`DELETE /api/public/v1/User/bank-card`, com validação de unicidade `card_id + user_id` na criação, lookup estrito pela PK `accounts.user_bank_card.id` na edição/remoção e cancelamento de transações vinculadas na remoção), metas financeiras (`POST`/`PATCH`/`DELETE /api/public/v1/User/goal`, com teto percentual `<= 100` e remoção em cascata via BFS de categorias e subcategorias vinculadas preservando transações), categorias (`POST`/`PATCH`/`DELETE /api/public/v1/User/category`, com exclusividade XOR, proteção contra ciclos e remoção recursiva em lote de subcategorias filhas preservando transações) e transações de pagamento (`GET`/`POST`/`PATCH`/`DELETE /api/public/v1/Payment`, com valores em `Decimal`/`DECIMAL`, lookup estrito de cartão por PK `accounts.user_bank_card.id` e validação de pertencimento cartão ↔ conta bancária em `POST`/`PATCH`, limpeza/omissão opcional de cartão `card: 0` e recorrência `EnumSchedulerType.DEFAULT = 0`, normalização automática de sinal `Entrada`/`Saida` via `payment.transaction_situation` e cancelamento via `EnumTransactionStatus.CANCELADO = 5` mantendo histórico visível no `GET`), utilizando enumeradores tipados de domínio (`EnumBankType`, `EnumBankCardType`, `EnumBankCardFlag`, `EnumSchedulerType`, `EnumTransactionStatus`, `EnumTransactionType`, `EnumTransactionSituation`, `EnumSsoProvider`) alinhados a seeds Alembic determinísticos com IDs explícitos.
* Microsserviços e Runners dedicados:
    * C# / `.NET 11`, serviço de autenticação (`NievoEasyFin.Auth`, container `:8080` / dev `:5090`, Kong `/auth`)
    * C# / `.NET 11`, serviço analítico (`NievoEasyFin.Analytics`, container `:8080` / dev `5204` / HTTPS `7282` via `make dotnet-run-analytics`, Kong `/analytics`, alinhado a `DOCKER_NAME_ANALYTICS=analytics`, operando em arquitetura **somente-réplica** exclusivamente sobre `AuthReplica` e `CoreReplica`, expondo `GET /api/admin/v1/HealthCheck`, `GET /api/public/v1/payment/summary-balance` com agregação diária `YYYY-MM-DD` paginada e `GET /api/public/v1/payment/summary-goals` com agregação mensal `YYYY-MM` paginada por metas ativas e categorias com resolução de hierarquia de subcategorias em memória via Dapper SQL parametrizado)
    * Python `3.15`, runners containerizados de migrações **Alembic** (`runner-alembic-auth-upgrade`, `runner-alembic-auth-downgrade`, `runner-alembic-core-upgrade`, `runner-alembic-core-downgrade`) executados no Docker Compose e em Kubernetes `Jobs`
* Padronização de envelopes e códigos `EnumErrosApi` (`0..388`) em todos os 52 endpoints de Auth, Core e Analytics (incluindo `HealthCheckController`, `GET /api/public/v1/payment/summary-balance` e `GET /api/public/v1/payment/summary-goals`): todas as respostas retornam `ResponseApiSucess` (`{ "success": true, "data": ..., "code": [<enumId>] }`) ou `ResponseApiError` (`{ "error": true, "messages": [...], "errors": N, "code": [<enumId>, ...] }`, com `messages` e `code` alinhados 1:1 via FluentValidation com fallback `API_400_VALIDATION_ERROR = 357`), preservando integralmente os códigos `0..325`, adicionando `326..388` (`EndpointSuccessCodes`, `HealthCheck`, `GlobalApiPipeline`, `AnalyticsHealthCheck` com `HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE = 361`, `AnalyticsPaymentSummaryBalance` `362..372` e `AnalyticsPaymentSummaryGoals` `373..388`) e interceptando falhas globais no pipeline ASP.NET Core de `NievoEasyFin.Auth`, `NievoEasyFin.Core` e `NievoEasyFin.Analytics` via `GlobalExceptionMiddleware` e `ApiResponsePipelineExtensions` (`InvalidModelStateResponseFactory = 356`, `JwtBearerEvents` `401 = 358` / `403 = 359` e `UseGlobalExceptionMiddleware` / `API_500_INTERNAL_SERVER_ERROR = 360` com mensagem genérica `"Ops, our system could may be with problems, try again later."` sem exposição de detalhes internos).

Os serviços não devem ter comunicação aberta totalmente, é possível comunicação interna entre os serviços com endpoints privados, esse isolamento é parte da arquitetura de microserviços, o unico meio externo de comunicação entre eles deverá ser as chamadas do front-end para KongAPI com uso dos endpoints publicos.

Por possuir microserviços e monolito, a arquitetura é híbrida.

Para evitar ataques o serviço conta com rate-limiting distribuído no Kong Gateway `3.7` apoiado em Redis `8.2` e validação JWT nativa nos serviços `.NET 11`.

### Banco de dados

* **PostgreSQL `16.9-bullseye`:** banco relacional em topologia Master-Replica (`postgres-nodea` / `postgres-nodeb`), atendendo operações transacionais no primário e consultas de leitura/analytics na réplica.
* **Redis `8.2-m01-bookworm`:** banco em memória (`redis-main`) para cache de entidades, PINs temporários e rate-limiting do Kong (DB 1).
* *(Nota: o antigo cluster **ClickHouse** + **Zookeeper** foi removido da infraestrutura em favor do microsserviço `NievoEasyFin.Analytics` operando sobre as réplicas PostgreSQL.)*

### Considerações

* Com essa arquitetura é possível isolar problemas pontuais em serviços distintos, priorizando o serviço Core.
* O serviço Core é orientado a objetos (POO) com princípios SOLID.
* O Kong Gateway pode ser integrado com Grafana/Prometheus e opera em modo DB-less compartilhado entre Docker Compose e Kubernetes.
* O Python `3.15` é utilizado nos runners Alembic containerizados para garantir versionamento determinístico e reversível dos schemas PostgreSQL.
* O C# / `.NET 11` sustenta os serviços Auth, Core e Analytics pela consistência, tipagem forte, desempenho e pipeline padronizado.
* O JavaScript (React 19 / Vite 7 / MUI) para Front-end entrega alta produtividade, suporte a temas duais, i18n bilíngue e injeção de variáveis em runtime (`window.__ENV__`).
* O PostgreSQL, por sua segmentação em schemas (`user_details`, `journey`, `accounts`, `goals`, `payment`) e replicação streaming, atende com consistência tanto cargas transacionais quanto consultas analíticas somente-réplica.
* O Redis `8.2` é padrão de mercado e possui alta compatibilidade com o Kong `3.7`, entregando baixa latência para cache e rate-limiting.

### Tabela matrix de comparação programação

| Categoria     | Python| C#    | JavaScript |
|---------------|-------|-------|-------|
| Facilidade    | 10    | 6     | 8     |
| Velocidade    | 10    | 4     | 6     |
| Desempenho    | 7     | 9     | 6     |
| Comunidade    | 10    | 7     | 10    |
| Documentação  | 10    | 10    | 8     |

### Tabela matrix de comparação SGBD

| Categoria     | Redis | Postgres  |
|---------------|-------|-------|
| Facilidade    | 6     | 8     |
| Velocidade    | 10    | 6     |
| Desempenho    | 10    | 6     |
| Escalabilidade| 5     | 8     |
| Comunidade    | 6     | 10    |
| Custo         | 0     | 0     |

# English - EUA

# Introduction

The product was conceived through a personal conflict of its developer, who needed to record his daily expenditure flow to understand his cost of living and cash flow.

The software was developed to replace a spreadsheet previously used by the programmer located on Google Drive, which contained dynamic chart tabs and cells for entering values. The problem with the spreadsheet was the functions, which could often generate errors because they were strongly linked to the charts, and the constant need to change spreadsheets every year.

We can conclude that the spreadsheet lacked data consistency and maintenance flexibility.

## Why the technologies?

Before checking the Stack choices (structure and technologies of a product), we are required to understand the software for academic purposes and without prior investment, limiting the developer's technology choices.

```mermaid
flowchart TD

 local["Local Machine"]

 subgraph Frontend["Frontend (Nginx 1.27 + window.__ENV__)"]
        vite["React 19 / Vite 7"]
        mui["MUI (Material UI)"]
        nginx["nievo-web (40-env-config.sh)"] --> vite
        nginx --> mui
  end
 subgraph Cicd["CI/CD (GitHub Actions)"]
        git["GitHub"]
        gitA["backend-tests.yml (.NET 11) / frontend-tests.yml (Node 24) / docker-build.yml (8 targets + K8s)"]
        git --> gitA
  end
 subgraph K8S["Kubernetes (namespace: nievo-easy-fin - 29 resources)"]
        ingress["NGINX Ingress (*.nievo.br) / LoadBalancers"]
        kong["Kong Gateway 3.7 DB-less (36 routes / 52 endpoints)"]
        rateLimit["Rate Limiting (Redis 8.2 DB 1) + CORS + Request Transformer"]
        dotnetPods["nievo-auth / nievo-core / nievo-analytics (.NET 11)"]
        alembicJobs["Alembic Jobs (Python 3.15 - upgrade & suspended downgrade)"]
        ingress --> kong
        kong --> rateLimit
        kong --> dotnetPods
  end
 subgraph Backend["Backend & Packaging"]
        bake["Multi-Stage Dockerfile + docker-bake.hcl (8 targets)"] --> K8S
  end

 subgraph Database["Persistence (Docker Compose / K8s StatefulSets)"]
    subgraph Cluster["PostgreSQL 16.9 Cluster"]
        dbCore[("postgres-nodea (Master :5432)")]
        dbCoreRR[("postgres-nodeb (Replica :5433)")]
    end

  dbMemory[("redis-main (Redis 8.2 :6379)")]
  dbCore -.->|"Streaming Replication"| dbCoreRR
  alembicJobs --> dbCore
  dotnetPods --> Cluster
  dotnetPods --> dbMemory
 end

 local --> Backend
 local --> Frontend
 local --> Database

 Backend --> Cicd
 Frontend --> Cicd
 Database --> Cicd
```

Chosen programming technologies:

* C# (`.NET 11` / `net11.0`)
* Python `3.15` (versioned Alembic migrations)
* JavaScript (`Node.js 24` / `React 19` / `Vite 7`)

### Infrastructure

The application runs fully containerized across **Docker Buildx Bake**, **Docker Compose** (`infraestrutura/docker/`), and **Kubernetes** (`infraestrutura/kubernets/`):

* **Multi-Stage Build (`Dockerfile`, `.dockerignore`, and `docker-bake.hcl`):** Builds **8 runner images** organized into `group "default"` (`nievo-analytics`, `nievo-auth`, `nievo-core` on `mcr.microsoft.com/dotnet/aspnet:11.0`, plus `nievo-web` on `nginx:1.27-alpine` running `infraestrutura/docker/web/40-env-config.sh` to generate `/usr/share/nginx/html/env-config.js` at container startup) and `group "all"` (adding the 4 Alembic migration runners `runner-alembic-core-upgrade`, `runner-alembic-core-downgrade`, `runner-alembic-auth-upgrade`, and `runner-alembic-auth-downgrade` built on optimized `python:3.15-slim-trixie` via shared `runner_alembic_base`).
* **Kong Gateway `3.7` DB-less (`infraestrutura/docker/tools/kong/kong.yml`):** Shared verbatim between Docker Compose (using DNS-1035 aliases on `tools_network`: `nievo-auth`, `nievo-core`, `nievo-analytics`, `redis-main`) and Kubernetes (`ConfigMap/kong-declarative-config`), exposing **36 explicit routes covering all 52 endpoints** (`/auth/api/...`, `/core/api/...`, `/analytics/api/...`), service-level `request-transformer` (`$(uri_captures[1])`), CORS (`PATCH`, `OPTIONS`), and Redis `8.2` `rate-limiting` (`config.redis.*`). The Kong JWT plugin was removed so JWT validation is owned directly by the `.NET 11` services. Legacy **ClickHouse** and **Zookeeper** services were removed from the infrastructure.
* **Kubernetes Stack (`infraestrutura/kubernets/manifest.yaml` & `kustomization.yaml`):** Provisions **29 Kubernetes resources** in namespace `nievo-easy-fin` via `kubectl kustomize --load-restrictor=LoadRestrictionsNone infraestrutura/kubernets/ | kubectl apply -f -` — including `Secret/nievo-env-secret`, `ConfigMap/kong-declarative-config`, `ConfigMap/postgres-config`, StatefulSets + PVCs (`postgres-nodea` 5Gi, `postgres-nodeb` 5Gi, `redis-main` 2Gi), automatic Alembic upgrade Jobs and suspended downgrade rollback Jobs (`suspend: true`), `.NET 11` / `nievo-web` / `kong` Deployments, Services (`ClusterIP`, `Headless`, `LoadBalancer`), and `Ingress/nievo-ingress` (`*.nievo.br`), plus local exposure shortcuts `make k8s-tunnel`, `make k8s-forward-web`, `make k8s-forward-kong`, and `make k8s-forward-all`. See the complete deployment guide at [Kubernetes Deployment Guide](docs/config/docs/content/ProcedimentosOperacionais/deploy_kubernetes.md).
* **CI/CD Pipelines (`.github/workflows/`):**
  * `backend-tests.yml`: `.NET 11.0.x`, restore, build, and `dotnet test` (`482/482` tests passing, 0 warnings), triggered on `pull_request` and `workflow_dispatch`.
  * `frontend-tests.yml`: Node.js `24.x`, `npm ci`, `npm run lint`, `npm test` (`87/87` tests passing), and `npm run build`.
  * `docker-build.yml` (`Docker Build & Infra Validation`): validates `40-env-config.sh`, builds all 8 targets via `docker/bake-action@v6` (`targets: all`, `push: false`, isolated per-target GHA caches), and validates `docker compose config`, `kong config parse`, and `kubectl kustomize --load-restrictor=LoadRestrictionsNone` + PyYAML integrity across all 29 Kubernetes resources.
  * `gemini-pr-review.yml` (`Gemini PR Review`): automated Pull Request code review powered by `gemini-2.5-flash` checking SOLID/DI, security issues, performance optimizations, best practices, exception handling, and query optimization.
* **Multi-AI Governance (`Nievo-AI`):** Submodule `Nievo-AI` on branch `develop` (`192e77b`) providing 6 specialized agents (including `devops-admin`), 56 linked skills under `.agents/skills/` (including 25 DevOps skills and `locust`, alongside local `fluentassertions`), and 8 synchronized Multi-AI directive files (`AGENTS.md`, `CLAUDE.md`, `DEEPSEEK.md`, `GEMINI.md`, `.github/copilot-instructions.md`, `.cursor/rules/nievo-rules.mdc`, `.windsurf/rules/nievo-rules.md`, and `.clinerules/nievo-rules.md`).

### Front-end

Developed in **React 19 with Vite 7**, using **MUI (Material UI)** as the component and styling library under **"The Silent Navigator"** Design System (dual Stitch **Ethos Clarity** Light and **Nocturnal Calm** Dark themes modularized under `src/core/theme/` — `globals.css`, `lightTheme.js`, `darkTheme.js` with semantic `palette.analytics` tokens, and `index.jsx` — synchronizing `data-theme` between `ThemeContext.jsx` and `--app-background-default` in `index.css` to prevent white body bleed-through in Dark Mode) alongside reactive bilingual `i18n` under `src/core/global/` (**`pt-br`** default and **`en-us`**, 107 keys with 1:1 parity managed via `LanguageProvider` / `useLanguage` in `main.jsx` while preserving `useText()` compatibility). Environment configuration follows **runtime-first** precedence via `window.__ENV__` (`src/config/env.js`, `public/env-config.js`, and Nginx entrypoint `infraestrutura/docker/web/40-env-config.sh`), allowing the same `nievo-web:latest` image to switch between gateways (`http://localhost:8000/{auth,core,analytics}` or `http://api.nievo.br/{auth,core,analytics}`) without rebuilding, with Auth signup and password-reset endpoints aligned to singular `/api/public/v1/User/...`. The root **`Dashboard` (`/`)** screen assembles 7 modular sections (`DashboardHeaderBar`, `BalanceFiltersBar`, `BalanceKpiSection`, `BalanceEvolutionChart`, `CategoryAllocationChart`, `DailyBalanceSection`, and `GoalsSummarySection`) backed by 3 reusable templates (`src/core/templates/`: `MetricSummaryGridTemplate`, `AnalyticsPanelTemplate`, and `PaginationBarTemplate`) modeled after the Stitch *`Financial Control Dashboard`* and *`Goals & Budget Planning`* screens, integrating read-only with `NievoEasyFin.Analytics` via the `analyticsApi` client on `GET /api/public/v1/payment/summary-balance` and `GET /api/public/v1/payment/summary-goals`. It also features dedicated Sidebar navigation, a theme-aware frosted glass **`Header`** component with WCAG 2.1 AA+ contrast (`resolveHeaderThemeStyles` / `hexToRgba`), a reusable top-screen notification popup (`NotificationPopup` with a `3500` ms default auto-hide timeout), reusable MVC **`EntityEditModal`** (Stitch `Entity Edit Modal Template`, `EntitySwitcherTrack`, `EntityEditToggleCard`, intentionally omitting Delete) and **`EntityDeleteModal`** (entity-specific cascade consequences above `CANCEL` and `CONFIRM`), modal rendering performance and background-list isolation across all 5 Core CRUD pages (fast translucent scrim without fullscreen `backdropFilter` blur, `contain: 'layout paint style'`, `disableScrollLock`, `120ms/90ms` transitions, early unmount when closed, referentially stable `useText()`, and `React.memo` `*MainContent` isolation paired with `useCallback`), a streamlined `Settings` page consuming `GET /api/public/v1/User/details` and `PATCH /api/public/v1/User`, standardized Brazilian Real (`BRL` / `R$`) currency formatting, full CRUD (`GET`/`POST`/`PUT`/`PATCH`/`DELETE`) integration with Core APIs (`Transactions / Payment`, `Banks`, `Cards`, `Goals & Budget`, and `Categories`), and comprehensive in-memory mock support (`mockData.js`, including cascade simulation for all 5 `DELETE` endpoints as well as `summary-balance` and `summary-goals`). It ships with a hybrid automated test suite (`npm test`: `node --test "src/**/*.test.js" && vitest run` — **87 tests across 14 files**: 77 native Node unit/contract tests including `src/config/env.test.js` + 10 Vitest 5 / React Testing Library / `jsdom` UI tests, runnable locally via `make web-test`) and a GitHub Actions CI pipeline (`.github/workflows/frontend-tests.yml`, executing `npm ci`, `npm run lint`, `npm test`, and `npm run build` on Node.js `24.x` for every Pull Request and manual `workflow_dispatch`, alongside `.github/workflows/backend-tests.yml` and `.github/workflows/docker-build.yml`). Served in production via `nginx:1.27-alpine` (`nievo-web:latest`).

### Back-end

Structure composed of (all 5 `.csproj` projects upgraded to **`.NET 11` / `net11.0`**, with NuGet `11.x` packages, `Microsoft.Bcl.Cryptography 11.0.1` resolving `GHSA-jhxf-6qff-p2jg`, and **482/482 xUnit tests passing with 0 warnings**):

* C# / `.NET 11` Monolith (`NievoEasyFin.Core`, container `:8080` / dev `:5203`, Kong `/core`): manages creation, querying, non-inactivating updates (`PUT`/`PATCH` preserving `active = true`), and soft removal/cancellation (`DELETE`) of bank accounts (`POST`/`PUT`/`DELETE /api/public/v1/User/banks`, deterministically inactivating a single `accounts.user_bank` record, preserving shared user cards when another active account still references the same `bank_id`, and cancelling related transactions without altering `accounts.bank`/`accounts.bank_card`), user bank cards (`POST`/`PUT`/`DELETE /api/public/v1/User/bank-card`, with `card_id + user_id` uniqueness validation on creation, strict PK `accounts.user_bank_card.id` lookup on update/removal, and transaction cancellation on removal), financial goals (`POST`/`PATCH`/`DELETE /api/public/v1/User/goal`, with percentage cap `<= 100` and batch BFS inactivation of linked categories and subcategories while preserving transactions), categories (`POST`/`PATCH`/`DELETE /api/public/v1/User/category`, with XOR exclusivity, ancestry cycle protection, and recursive batch inactivation of child subcategories while preserving transactions), and payment transactions (`GET`/`POST`/`PATCH`/`DELETE /api/public/v1/Payment`, with `Decimal`/`DECIMAL` currency amounts, strict PK `accounts.user_bank_card.id` lookup and card ↔ bank account ownership validation on `POST`/`PATCH`, optional `card: 0` / `scheduler: 0` (`EnumSchedulerType.DEFAULT`) clearing/omission, automatic cash-flow sign normalization for `Entrada`/`Saida` via `payment.transaction_situation`, and status-based cancellation via `EnumTransactionStatus.CANCELADO = 5` keeping cancelled transactions visible in `GET`), backed by typed domain enums (`EnumBankType`, `EnumBankCardType`, `EnumBankCardFlag`, `EnumSchedulerType`, `EnumTransactionStatus`, `EnumTransactionType`, `EnumTransactionSituation`, `EnumSsoProvider`) aligned to deterministic explicit-ID Alembic seeds.
* Dedicated microservices and migration runners:
    * C# / `.NET 11`, authentication service (`NievoEasyFin.Auth`, container `:8080` / dev `:5090`, Kong `/auth`)
    * C# / `.NET 11`, analytics service (`NievoEasyFin.Analytics`, container `:8080` / dev `5204` / HTTPS `7282` via `make dotnet-run-analytics`, Kong `/analytics`, aligned with `DOCKER_NAME_ANALYTICS=analytics`, operating under a strict **read-replica-only** architecture exclusively over `AuthReplica` and `CoreReplica`, exposing `GET /api/admin/v1/HealthCheck`, `GET /api/public/v1/payment/summary-balance` with paginated daily `YYYY-MM-DD` aggregation, and `GET /api/public/v1/payment/summary-goals` with paginated monthly `YYYY-MM` aggregation by active goals and categories with on-demand in-memory subcategory hierarchy resolution via parameterized Dapper SQL)
    * Python `3.15`, containerized **Alembic** migration runners (`runner-alembic-auth-upgrade`, `runner-alembic-auth-downgrade`, `runner-alembic-core-upgrade`, `runner-alembic-core-downgrade`) running in Docker Compose and Kubernetes `Jobs`
* Standardized response envelopes and `EnumErrosApi` (`0..388`) codes across all 52 Auth, Core, and Analytics endpoints (including Admin `HealthCheckController`s, `GET /api/public/v1/payment/summary-balance`, and `GET /api/public/v1/payment/summary-goals`): every endpoint returns `ResponseApiSucess` (`{ "success": true, "data": ..., "code": [<enumId>] }`) or `ResponseApiError` (`{ "error": true, "messages": [...], "errors": N, "code": [<enumId>, ...] }`, keeping `messages` and `code` strictly aligned via FluentValidation with safe fallback `API_400_VALIDATION_ERROR = 357`), preserving all pre-existing codes (`0..325`), appending `326..388` (`EndpointSuccessCodes`, `HealthCheck`, `GlobalApiPipeline`, `AnalyticsHealthCheck` with `HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE = 361`, `AnalyticsPaymentSummaryBalance` `362..372`, and `AnalyticsPaymentSummaryGoals` `373..388`), and intercepting global ASP.NET Core pipeline errors in `NievoEasyFin.Auth`, `NievoEasyFin.Core`, and `NievoEasyFin.Analytics` via `GlobalExceptionMiddleware` and `ApiResponsePipelineExtensions` (`InvalidModelStateResponseFactory = 356`, `JwtBearerEvents` `401 = 358` / `403 = 359`, and `UseGlobalExceptionMiddleware` / `API_500_INTERNAL_SERVER_ERROR = 360` with generic message `"Ops, our system could may be with problems, try again later."` without exposing internal details).

Services should not have fully open communication; internal communication between services is possible with private endpoints. This isolation is part of the microservices architecture. The only external means of communication between them should be frontend calls to KongAPI using public endpoints.

Since it has microservices and a monolith, the architecture is hybrid.

To prevent attacks, the service relies on distributed Kong `3.7` rate limiting backed by Redis `8.2` alongside native JWT validation inside the `.NET 11` services.

### Database

* **PostgreSQL `16.9-bullseye`:** relational database in Master-Replica topology (`postgres-nodea` / `postgres-nodeb`), serving transactional writes on primary and read/analytics workloads on the streaming replica.
* **Redis `8.2-m01-bookworm`:** in-memory store (`redis-main`) for entity caching, temporary PINs, and Kong rate limiting (DB 1).
* *(Note: legacy **ClickHouse** and **Zookeeper** services were removed from the infrastructure in favor of `NievoEasyFin.Analytics` running read-only against PostgreSQL replicas.)*

### Considerations

* With this architecture, it is possible to isolate specific issues in distinct services while prioritizing the Core service.
* The Core service follows Object-Oriented Programming (OOP) and SOLID principles.
* Kong Gateway can be integrated with Grafana/Prometheus and runs in DB-less mode shared across Docker Compose and Kubernetes.
* Python `3.15` powers the containerized Alembic runners for deterministic, reversible PostgreSQL schema migrations.
* C# / `.NET 11` powers Auth, Core, and Analytics for consistency, strong typing, performance, and standardized HTTP pipelines.
* JavaScript (React 19 / Vite 7 / MUI) for Front-end delivers high productivity, dual themes, bilingual i18n, and runtime environment injection (`window.__ENV__`).
* PostgreSQL, with schema isolation (`user_details`, `journey`, `accounts`, `goals`, `payment`) and streaming replication, serves both transactional and read-replica analytical workloads consistently.
* Redis `8.2` is a market standard with high compatibility with Kong `3.7` and low-latency responses for caching and rate limiting.

### Programming Comparison Matrix

| Category      | Python| C#    | JavaScript |
|---------------|-------|-------|-------|
| Ease          | 10    | 6     | 8     |
| Speed         | 10    | 4     | 6     |
| Performance   | 7     | 9     | 6     |
| Community     | 10    | 7     | 10    |
| Documentation | 10    | 10    | 8     |

### Database Comparison Matrix

| Category      | Redis | Postgres  |
|---------------|-------|-------|
| Ease          | 6     | 8     |
| Speed         | 10    | 6     |
| Performance   | 10    | 6     |
| Scalability   | 5     | 8     |
| Community     | 6     | 10    |
| Cost          | 0     | 0     |
