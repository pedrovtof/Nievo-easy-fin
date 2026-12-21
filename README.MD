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

 subgraph Frontend["Frontend"]
        vite["React / Vite"]
        mui["MUI (Material UI)"]
        vmF["Servidor dedicado"] --> vite
        vmF --> mui
  end
 subgraph Cicd["CD-CI"]
        git["Github"]
        gitA["Github Actions"]
        git --> gitA
  end
 subgraph K8S["K8S"]
        pods
        pods --> py["Python / flask"]
        pods --> kong["Kong API Gateway"]
        kong --> rateLimit["Rate limit acess"]
        kong --> auth["Auth"]
  end
 subgraph Backend["Backend"]
        vmB["Servidor dedicado"] --> Dotnet["Dotnet"]
        cluster["Cluster dedicado"] --> K8S
  end

 subgraph Database["Database"]
    subgraph Cluster["Cluster"]
        dbCore[("Postgres-A")]
        dbCoreRR[("Postgres-B")]
    end

  dbData[(ClickHouse)]
  dbMemory[(Redis)]

  docker["Docker compose"] --> Cluster
  docker --> dbData
  docker --> dbMemory

  vmC["Servidor dedicado"] --> docker
  
 end

local --> Backend
local --> Frontend
local --> Database

Backend --> Cicd
Frontend --> Cicd
Database --> Cicd
```

As tecnologias escolhidas de programação

* C#
* Python
    flask
* JavaScript
    Node
    React

### Infraestrutura

As aplicação utiliza cluster de banco de dados e kubernetes, ambos executados em containers Docker em rede interna

As imagens do container serão as da comunidade, como no caso do Redish ou Clickhouse, algumas exceções poderam utilizar imagens padrões como ubuntu, em ambos os casos os S.O constará

* Ubuntu Server
* Debian Bookworm
* CentOS

### Front-end

Desenvolvido em **React 19 com Vite 7**, utilizando **MUI (Material UI)** como biblioteca de componentes e estilização sob o Design System **"The Silent Navigator"** (temas duais Stitch **Ethos Clarity** Light e **Nocturnal Calm** Dark organizados em `src/core/theme/` — `globals.css`, `lightTheme.js`, `darkTheme.js` com tokens semânticos `palette.analytics` e `index.jsx` — com sincronização global de `data-theme` entre `ThemeContext.jsx` e `--app-background-default` em `index.css` para eliminar vazamento claro no `body` em Dark Mode) e internacionalização bilíngue reativa em `src/core/global/` (**`pt-br`** padrão e **`en-us`**, 107 chaves com paridade 1:1 via `LanguageProvider` / `useLanguage` em `main.jsx`, preservando compatibilidade com `useText()`). A rota raiz **`Dashboard` (`/`)** é composta por 7 seções modulares (`DashboardHeaderBar`, `BalanceFiltersBar`, `BalanceKpiSection`, `BalanceEvolutionChart`, `CategoryAllocationChart`, `DailyBalanceSection` e `GoalsSummarySection`) apoiadas por 3 templates reutilizáveis (`src/core/templates/`: `MetricSummaryGridTemplate`, `AnalyticsPanelTemplate` e `PaginationBarTemplate`) seguindo as telas Stitch *`Financial Control Dashboard`* e *`Goals & Budget Planning`*, integrando-se em modo somente-leitura à API `NievoEasyFin.Analytics` via cliente `analyticsApi` (`VITE_BASE_ANALYTICS_URL="http://localhost:5204"` em `frontend/web/.env-example`) nos endpoints `GET /api/public/v1/payment/summary-balance` e `GET /api/public/v1/payment/summary-goals`. Conta ainda com navegação dedicada na Sidebar, cabeçalho superior modular **`Header`** com superfície *frosted glass* adaptativa ao tema e contraste WCAG 2.1 AA+ (`resolveHeaderThemeStyles` / `hexToRgba`), componente reutilizável de notificação no topo da tela (`NotificationPopup` com timeout padrão de `3500` ms / 3.5 segundos), modais reutilizáveis **`EntityEditModal`** (baseado no Stitch `Entity Edit Modal Template`, com `EntitySwitcherTrack`, `EntityEditToggleCard` e sem botão de exclusão) e **`EntityDeleteModal`** (com explicação das consequências de cascata acima dos botões `CANCEL` e `CONFIRM`), otimização de performance e isolamento de renderização nas 5 telas Core (*scrim* translúcido rápido sem `backdropFilter` em tela cheia, `contain: 'layout paint style'`, `disableScrollLock`, transição `120ms/90ms`, desmontagem antecipada, `useText()` estável e `*MainContent` em `React.memo` + `useCallback`), página de perfil e configurações (`Settings` consumindo `GET /api/public/v1/User/details` e `PATCH /api/public/v1/User`), padronização monetária em Real Brasileiro (`BRL` / `R$`), integração completa de CRUD (`GET`/`POST`/`PUT`/`PATCH`/`DELETE`) com as APIs do Core (`Transactions / Payment`, `Banks`, `Cards`, `Goals & Budget` e `Categories`) e suporte integral a dados simulados (`mockData.js`, incluindo simulação das cascatas `DELETE` e dos endpoints analíticos `summary-balance` e `summary-goals`). Dispõe de suíte híbrida de testes automatizados (`npm test`: `node --test "src/**/*.test.js" && vitest run` — **83 testes em 13 arquivos**: 73 testes unitários/contrato via `node --test` + 10 testes UI via Vitest 5, React Testing Library e `jsdom`, executável localmente via `make web-test`) e pipeline de CI no GitHub Actions (`.github/workflows/frontend-tests.yml`, rodando `npm ci`, `npm run lint`, `npm test` e `npm run build` em Node.js `24.x` a cada Pull Request e via `workflow_dispatch`, em paralelo a `.github/workflows/backend-tests.yml`). Provisionado em máquina virtual Debian Bookworm.

### Back-end

Estrutura composta por

* Monólito em C# (core): gerencia criação, consulta, atualização sem inativação (`PUT`/`PATCH` preservando `active = true`) e remoção lógica/cancelamento (`DELETE`) de contas bancárias (`POST`/`PUT`/`DELETE /api/public/v1/User/banks`, com inativação determinística de conta única em `accounts.user_bank`, preservação de cartões compartilhados quando outra conta ativa usa o mesmo `bank_id` e cancelamento de transações associadas sem alterar `accounts.bank`/`accounts.bank_card`), cartões de usuário (`POST`/`PUT`/`DELETE /api/public/v1/User/bank-card`, com validação de unicidade `card_id + user_id` na criação, lookup estrito pela PK `accounts.user_bank_card.id` na edição/remoção e cancelamento de transações vinculadas na remoção), metas financeiras (`POST`/`PATCH`/`DELETE /api/public/v1/User/goal`, com teto percentual `<= 100` e remoção em cascata via BFS de categorias e subcategorias vinculadas preservando transações), categorias (`POST`/`PATCH`/`DELETE /api/public/v1/User/category`, com exclusividade XOR, proteção contra ciclos e remoção recursiva em lote de subcategorias filhas preservando transações) e transações de pagamento (`GET`/`POST`/`PATCH`/`DELETE /api/public/v1/Payment`, com valores em `Decimal`/`DECIMAL`, lookup estrito de cartão por PK `accounts.user_bank_card.id` e validação de pertencimento cartão ↔ conta bancária em `POST`/`PATCH`, limpeza/omissão opcional de cartão `card: 0` e recorrência `EnumSchedulerType.DEFAULT = 0`, normalização automática de sinal `Entrada`/`Saida` via `payment.transaction_situation` e cancelamento via `EnumTransactionStatus.CANCELADO = 5` mantendo histórico visível no `GET`), utilizando enumeradores tipados de domínio (`EnumBankType`, `EnumBankCardType`, `EnumBankCardFlag`, `EnumSchedulerType`, `EnumTransactionStatus`, `EnumTransactionType`, `EnumTransactionSituation`, `EnumSsoProvider`) alinhados a seeds Alembic determinísticos com IDs explícitos.
* Três microserviços
    Python, como serviço de dados
    C#, como serviço de login (`NievoEasyFin.Auth`)
    C#, como serviço analítico (`NievoEasyFin.Analytics`, `.NET 10` na porta local `5204` / HTTPS `7282` via `make dotnet-run-analytics`, alinhado a `DOCKER_NAME_ANALYTICS=analytics`, operando em arquitetura **somente-réplica** exclusivamente sobre `AuthReplica` e `CoreReplica`, expondo `GET /api/admin/v1/HealthCheck`, `GET /api/public/v1/payment/summary-balance` com agregação diária `YYYY-MM-DD` paginada e `GET /api/public/v1/payment/summary-goals` com agregação mensal `YYYY-MM` paginada por metas ativas e categorias com resolução de hierarquia de subcategorias em memória via Dapper SQL parametrizado)
* Padronização de envelopes e códigos `EnumErrosApi` (`0..388`) em todos os 52 endpoints de Auth, Core e Analytics (incluindo `HealthCheckController`, `GET /api/public/v1/payment/summary-balance` e `GET /api/public/v1/payment/summary-goals`): todas as respostas retornam `ResponseApiSucess` (`{ "success": true, "data": ..., "code": [<enumId>] }`) ou `ResponseApiError` (`{ "error": true, "messages": [...], "errors": N, "code": [<enumId>, ...] }`, com `messages` e `code` alinhados 1:1 via FluentValidation com fallback `API_400_VALIDATION_ERROR = 357`), preservando integralmente os códigos `0..325`, adicionando `326..388` (`EndpointSuccessCodes`, `HealthCheck`, `GlobalApiPipeline`, `AnalyticsHealthCheck` com `HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE = 361`, `AnalyticsPaymentSummaryBalance` `362..372` e `AnalyticsPaymentSummaryGoals` `373..388`) e interceptando falhas globais no pipeline ASP.NET Core de `NievoEasyFin.Auth`, `NievoEasyFin.Core` e `NievoEasyFin.Analytics` via `GlobalExceptionMiddleware` e `ApiResponsePipelineExtensions` (`InvalidModelStateResponseFactory = 356`, `JwtBearerEvents` `401 = 358` / `403 = 359` e `UseGlobalExceptionMiddleware` / `API_500_INTERNAL_SERVER_ERROR = 360` com mensagem genérica `"Ops, our system could may be with problems, try again later."` sem exposição de detalhes internos).

Os serviços não devem ter comunicação aberta totalmente, é possível comunicação interna entre os serviços com endpoints privados, esse isolamento é parte da arquitetura de microserviços, o unico meio externo de comunicação entre eles deverá ser as chamadas do front-end para KongAPI com uso dos endpoints publicos.

Por possuir microserviços e monolito, a arquitetura é híbrida

Para evitar ataques o serviço conta com um rateLimit do kong.

### Banco de dados

* ClickHouse, banco analítico
* Redis, banco em cache
* Postgres, banco relacional com replica

### Consideraçoes

* Com essa arquitetura é possivel ter problemas pontuais em serviços distintos, priorizando o serviço Core.
* O serviço Core é um POO.
* O KongAPI poderá ser integrado com Grafana/Prometheus
* O serviço é local, por isso não é provisionado uma rede adequada.
* O Python foi escolhido para lidar com operações matemáticas e analíticas, devido ao seu desempenho excepcional e sólido. Sua principal desvantagem é o alto custo computacional e a dificuldade em lidar com muitas requisições simultâneas.
* O C# para ser o Core da aplicação por sua consistencia e resiliencia, sua principal desvantagem é a curva de aprendizado e verbosidade.
* O JavaScript para Front-end é padrão de mercado e baixa curva de aprendizado, suas desvantagem é o tempo médio de resposta inferior a tecnologias concorrentes como PHP, No front-end pode sobrecarregar client-side se for mal otimizado.
* O Postgres por sua estrutura e comportamentos com relação a segmentação das bases e possuir uma arquitetura que reforça o uso de schemas, é ótimo para altas requisições porem não lida muito bem com grandes volumes de dados e procedures internas.
* Redis é padrão de mercado é possui alta compatibilidade com Kong, possui tempo de resposta extremamente agíl, sua desvantagem é a falta de atualização pois nas versões mais novas é pago
* ClickHouse é um banco colunar com um dos maiores desempenhos atuais, é pessímo para transações de alterações de dados porem lida extremamente bem com alto carga de dados em suas tabelas.

### Tabela matrix de comparação programação

| Categoria     | Python| C#    | JavaScript |
|---------------|-------|-------|-------|
| Facilidade    | 10    | 6     | 8     |
| Velocidade    | 10    | 4     | 6     |
| Desempenho    | 7     | 9     | 6     |
| Comunidade    | 10    | 7     | 10    |
| Documentação  | 10    | 10    | 8     |

### Tabela matrix de comparação SGBD

| Categoria     | Redis | Postgres  | ClickHouse    |
|---------------|-------|-------|-------|
| Facilidade    | 6     | 8     | 6     |
| Velocidade    | 10    | 6     | 9     |
| Desempenho    | 10    | 6     | 9     |
| Escalabilidade| 5     | 8     | 8     |
| Comunidade    | 6     | 10    | 4     |
| Custo         | 0     | 0     | 0     |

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

 subgraph Frontend["Frontend"]
        vite["React / Vite"]
        mui["MUI (Material UI)"]
        vmF["Dedicated Server"] --> vite
        vmF --> mui
  end
 subgraph Cicd["CD-CI"]
        git["Github"]
        gitA["Github Actions"]
        git --> gitA
  end
 subgraph K8S["K8S"]
        pods
        pods --> py["Python / Flask"]
        pods --> kong["Kong API Gateway"]
        kong --> rateLimit["Rate limit access"]
        kong --> auth["Auth"]
  end
 subgraph Backend["Backend"]
        vmB["Dedicated Server"] --> Dotnet["Dotnet"]
        cluster["Dedicated Cluster"] --> K8S
  end

 subgraph Database["Database"]
    subgraph Cluster["Cluster"]
        dbCore[("Postgres-A")]
        dbCoreRR[("Postgres-B")]
    end

  dbData[(ClickHouse)]
  dbMemory[(Redis)]

  docker["Docker Compose"] --> Cluster
  docker --> dbData
  docker --> dbMemory

  vmC["Dedicated Server"] --> docker
  
 end

local --> Backend
local --> Frontend
local --> Database

Backend --> Cicd
Frontend --> Cicd
Database --> Cicd
```

Chosen programming technologies:

* C#
* Python
    Flask
* JavaScript
    Node
    React

### Infrastructure

The application uses database clusters and Kubernetes, both running in Docker containers on an internal network.

The container images will be from the community, as in the case of Redis or Clickhouse; some exceptions may use standard images such as Ubuntu. In both cases, the OS will consist of:

* Ubuntu Server
* Debian Bookworm
* CentOS

### Front-end

Developed in **React 19 with Vite 7**, using **MUI (Material UI)** as the component and styling library under **"The Silent Navigator"** Design System (dual Stitch **Ethos Clarity** Light and **Nocturnal Calm** Dark themes modularized under `src/core/theme/` — `globals.css`, `lightTheme.js`, `darkTheme.js` with semantic `palette.analytics` tokens, and `index.jsx` — synchronizing `data-theme` between `ThemeContext.jsx` and `--app-background-default` in `index.css` to prevent white body bleed-through in Dark Mode) alongside reactive bilingual `i18n` under `src/core/global/` (**`pt-br`** default and **`en-us`**, 107 keys with 1:1 parity managed via `LanguageProvider` / `useLanguage` in `main.jsx` while preserving `useText()` compatibility). The root **`Dashboard` (`/`)** screen assembles 7 modular sections (`DashboardHeaderBar`, `BalanceFiltersBar`, `BalanceKpiSection`, `BalanceEvolutionChart`, `CategoryAllocationChart`, `DailyBalanceSection`, and `GoalsSummarySection`) backed by 3 reusable templates (`src/core/templates/`: `MetricSummaryGridTemplate`, `AnalyticsPanelTemplate`, and `PaginationBarTemplate`) modeled after the Stitch *`Financial Control Dashboard`* and *`Goals & Budget Planning`* screens, integrating read-only with `NievoEasyFin.Analytics` via the `analyticsApi` client (`VITE_BASE_ANALYTICS_URL="http://localhost:5204"` in `frontend/web/.env-example`) on `GET /api/public/v1/payment/summary-balance` and `GET /api/public/v1/payment/summary-goals`. It also features dedicated Sidebar navigation, a theme-aware frosted glass **`Header`** component with WCAG 2.1 AA+ contrast (`resolveHeaderThemeStyles` / `hexToRgba`), a reusable top-screen notification popup (`NotificationPopup` with a `3500` ms default auto-hide timeout), reusable MVC **`EntityEditModal`** (Stitch `Entity Edit Modal Template`, `EntitySwitcherTrack`, `EntityEditToggleCard`, intentionally omitting Delete) and **`EntityDeleteModal`** (entity-specific cascade consequences above `CANCEL` and `CONFIRM`), modal rendering performance and background-list isolation across all 5 Core CRUD pages (fast translucent scrim without fullscreen `backdropFilter` blur, `contain: 'layout paint style'`, `disableScrollLock`, `120ms/90ms` transitions, early unmount when closed, referentially stable `useText()`, and `React.memo` `*MainContent` isolation paired with `useCallback`), a streamlined `Settings` page consuming `GET /api/public/v1/User/details` and `PATCH /api/public/v1/User`, standardized Brazilian Real (`BRL` / `R$`) currency formatting, full CRUD (`GET`/`POST`/`PUT`/`PATCH`/`DELETE`) integration with Core APIs (`Transactions / Payment`, `Banks`, `Cards`, `Goals & Budget`, and `Categories`), and comprehensive in-memory mock support (`mockData.js`, including cascade simulation for all 5 `DELETE` endpoints as well as `summary-balance` and `summary-goals`). It ships with a hybrid automated test suite (`npm test`: `node --test "src/**/*.test.js" && vitest run` — **83 tests across 13 files**: 73 native Node unit/contract tests + 10 Vitest 5 / React Testing Library / `jsdom` UI tests, runnable locally via `make web-test`) and a GitHub Actions CI pipeline (`.github/workflows/frontend-tests.yml`, executing `npm ci`, `npm run lint`, `npm test`, and `npm run build` on Node.js `24.x` for every Pull Request and manual `workflow_dispatch`, alongside `.github/workflows/backend-tests.yml`). Provisioned on a Debian Bookworm virtual machine.

### Back-end

Structure composed of:

* C# Monolith (core): manages creation, querying, non-inactivating updates (`PUT`/`PATCH` preserving `active = true`), and soft removal/cancellation (`DELETE`) of bank accounts (`POST`/`PUT`/`DELETE /api/public/v1/User/banks`, deterministically inactivating a single `accounts.user_bank` record, preserving shared user cards when another active account still references the same `bank_id`, and cancelling related transactions without altering `accounts.bank`/`accounts.bank_card`), user bank cards (`POST`/`PUT`/`DELETE /api/public/v1/User/bank-card`, with `card_id + user_id` uniqueness validation on creation, strict PK `accounts.user_bank_card.id` lookup on update/removal, and transaction cancellation on removal), financial goals (`POST`/`PATCH`/`DELETE /api/public/v1/User/goal`, with percentage cap `<= 100` and batch BFS inactivation of linked categories and subcategories while preserving transactions), categories (`POST`/`PATCH`/`DELETE /api/public/v1/User/category`, with XOR exclusivity, ancestry cycle protection, and recursive batch inactivation of child subcategories while preserving transactions), and payment transactions (`GET`/`POST`/`PATCH`/`DELETE /api/public/v1/Payment`, with `Decimal`/`DECIMAL` currency amounts, strict PK `accounts.user_bank_card.id` lookup and card ↔ bank account ownership validation on `POST`/`PATCH`, optional `card: 0` / `scheduler: 0` (`EnumSchedulerType.DEFAULT`) clearing/omission, automatic cash-flow sign normalization for `Entrada`/`Saida` via `payment.transaction_situation`, and status-based cancellation via `EnumTransactionStatus.CANCELADO = 5` keeping cancelled transactions visible in `GET`), backed by typed domain enums (`EnumBankType`, `EnumBankCardType`, `EnumBankCardFlag`, `EnumSchedulerType`, `EnumTransactionStatus`, `EnumTransactionType`, `EnumTransactionSituation`, `EnumSsoProvider`) aligned to deterministic explicit-ID Alembic seeds.
* Three microservices:
    Python, as a data service
    C#, as a login service (`NievoEasyFin.Auth`)
    C#, as an analytics service (`NievoEasyFin.Analytics`, `.NET 10` on local port `5204` / HTTPS `7282` via `make dotnet-run-analytics`, aligned with `DOCKER_NAME_ANALYTICS=analytics`, operating under a strict **read-replica-only** architecture exclusively over `AuthReplica` and `CoreReplica`, exposing `GET /api/admin/v1/HealthCheck`, `GET /api/public/v1/payment/summary-balance` with paginated daily `YYYY-MM-DD` aggregation, and `GET /api/public/v1/payment/summary-goals` with paginated monthly `YYYY-MM` aggregation by active goals and categories with on-demand in-memory subcategory hierarchy resolution via parameterized Dapper SQL)
* Standardized response envelopes and `EnumErrosApi` (`0..388`) codes across all 52 Auth, Core, and Analytics endpoints (including Admin `HealthCheckController`s, `GET /api/public/v1/payment/summary-balance`, and `GET /api/public/v1/payment/summary-goals`): every endpoint returns `ResponseApiSucess` (`{ "success": true, "data": ..., "code": [<enumId>] }`) or `ResponseApiError` (`{ "error": true, "messages": [...], "errors": N, "code": [<enumId>, ...] }`, keeping `messages` and `code` strictly aligned via FluentValidation with safe fallback `API_400_VALIDATION_ERROR = 357`), preserving all pre-existing codes (`0..325`), appending `326..388` (`EndpointSuccessCodes`, `HealthCheck`, `GlobalApiPipeline`, `AnalyticsHealthCheck` with `HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE = 361`, `AnalyticsPaymentSummaryBalance` `362..372`, and `AnalyticsPaymentSummaryGoals` `373..388`), and intercepting global ASP.NET Core pipeline errors in `NievoEasyFin.Auth`, `NievoEasyFin.Core`, and `NievoEasyFin.Analytics` via `GlobalExceptionMiddleware` and `ApiResponsePipelineExtensions` (`InvalidModelStateResponseFactory = 356`, `JwtBearerEvents` `401 = 358` / `403 = 359`, and `UseGlobalExceptionMiddleware` / `API_500_INTERNAL_SERVER_ERROR = 360` with generic message `"Ops, our system could may be with problems, try again later."` without exposing internal details).

Services should not have fully open communication; internal communication between services is possible with private endpoints. This isolation is part of the microservices architecture. The only external means of communication between them should be frontend calls to KongAPI using public endpoints.

Since it has microservices and a monolith, the architecture is hybrid.

To prevent attacks, the service relies on Kong's rateLimit.

### Database

* ClickHouse, analytical database
* Redis, cache database
* Postgres, relational database with replica

### Considerations

* With this architecture, it is possible to have specific problems in different services, prioritizing the Core service.
* The Core service is OOP (Object-Oriented Programming).
* KongAPI can be integrated with Grafana/Prometheus.
* The service is local, so an adequate network is not provisioned.
* Python was chosen to handle mathematical and analytical operations due to its exceptional and solid performance. Its main disadvantage is high computational cost and difficulty in handling many simultaneous requests.
* C# was chosen as the Core of the application for its consistency and resilience. Its main disadvantage is the learning curve and verbosity.
* JavaScript for the Front-end is a market standard with a low learning curve. Its disadvantage is the average response time being lower than competing technologies like PHP. On the front-end, it can overload the client-side if poorly optimized.
* Postgres, due to its structure and behavior regarding database segmentation and having an architecture that reinforces the use of schemas, is great for high requests but does not handle large volumes of data and internal procedures very well.
* Redis is a market standard and has high compatibility with Kong, with extremely agile response time. Its disadvantage is the lack of updates since the newer versions are paid.
* ClickHouse is a columnar database with one of the best current performances. It is poor for data alteration transactions but handles high data loads in its tables extremely well.

### Programming Comparison Matrix

| Category      | Python| C#    | JavaScript |
|---------------|-------|-------|-------|
| Ease          | 10    | 6     | 8     |
| Speed         | 10    | 4     | 6     |
| Performance   | 7     | 9     | 6     |
| Community     | 10    | 7     | 10    |
| Documentation | 10    | 10    | 8     |

### Database Comparison Matrix

| Category      | Redis | Postgres  | ClickHouse    |
|---------------|-------|-------|-------|
| Ease          | 6     | 8     | 6     |
| Speed         | 10    | 6     | 9     |
| Performance   | 10    | 6     | 9     |
| Scalability   | 5     | 8     | 8     |
| Community     | 6     | 10    | 4     |
| Cost          | 0     | 0     | 0     |
