# Endpoints de Saúde e Analytics (Analytics Service)

O microsserviço `NievoEasyFin.Analytics` (`.NET 11` Web API, porta container `8080` / portas locais dev `http://localhost:5204` e `https://localhost:7282` em `Properties/launchSettings.json`, prefixo de entrada Kong `/analytics`, executado via `make dotnet-run-analytics` e alinhado a `DOCKER_NAME_ANALYTICS=analytics`) constitui o serviço backend `.NET` dedicado às operações analíticas somente-leitura e ao monitoramento operacional do **Nievo EasyFin**.

Em conformidade com os princípios **SOLID** (*SRP* e *DIP*), a arquitetura **somente-réplica** (*read-replica only*) e o padrão arquitetural da solução (`backend/NievoEasyFin.slnx`), o projeto referencia `NievoEasyFin.Application` (`application.csproj`), registra exclusivamente os contextos `AuthReplica` e `CoreReplica` (nunca `AuthOrigin` nem `CoreOrigin`) e organiza seus controladores por visibilidade e versão:
- **`HealthCheckController`** (`/api/admin/v1/HealthCheck`): Consome `IAnalyticsHealthCheckService` (implementado por `AnalyticsHealthCheckService`) para verificação administrativa de disponibilidade (*liveness*) do microsserviço Analytics.
- **`PaymentController`** (`/api/public/v1/payment`): Controlador público autenticado por JWT (`[Authorize]`) que consome `IAnalyticsPaymentService` (implementado por `AnalyticsPaymentService`) exclusivamente sobre `AuthReplica` (`AnalyticsUserModel`) e `CoreReplica` (`AnalyticsTransactionModel`), expondo:
  - `GET /api/public/v1/payment/summary-balance`: resumo analítico diário (`YYYY-MM-DD`) paginado de entradas, saídas e saldo líquido do usuário autenticado.
  - `GET /api/public/v1/payment/summary-goals`: resumo analítico mensal (`YYYY-MM`) paginado por metas financeiras ativas e categorias (com resolução em memória de hierarquia de subcategorias sob demanda e filtros opcionais de status e situação).

> **Padronização de Envelopes e `EnumErrosApi`:** Todos os endpoints deste serviço retornam `ResponseApiSucess` (`{ "success": true, "data": ..., "code": [<enumId>] }`) ou `ResponseApiError` (`{ "error": true, "messages": [...], "errors": N, "code": [<enumId>, ...] }`). Em `NievoEasyFin.Analytics/Startup.cs`, o pipeline HTTP global registra FluentValidation (`CascadeMode.Stop`), CORS, Swagger v1 (`"NievoEasyFin Analytics API"` com documentação XML e definição de segurança `Bearer` JWT), `InvalidModelStateResponseFactory = ApiResponsePipelineExtensions.BuildInvalidModelStateResult` (`356`), autenticação JWT Bearer com `ApiResponsePipelineExtensions.CreateStandardizedJwtBearerEvents()` (`358`/`359`) e `app.UseGlobalExceptionMiddleware()` (`360`) (detalhes completos em [Envelopes de Resposta e Pipeline Global](padrao_respostas_enum_id.md)).

---

## 🏗️ 1. Arquitetura de Classes (`NievoEasyFin.Analytics`)

O diagrama abaixo representa a estrutura estática de inicialização (`Startup`), injeção de dependências somente-réplica (`AuthReplica` e `CoreReplica`), controladores administrativo e público (`HealthCheckController` e `PaymentController`), serviços, validador FluentValidation, modelos de leitura, contratos de requisição/resposta e integração com o pipeline global de envelopes:

```mermaid
classDiagram
    direction TB

    class Startup {
        <<configuration>>
        +IConfiguration Configuration
        +Startup(configuration: IConfiguration)
        ~Startup(configuration: IConfiguration, configureGlobalValidatorOptions: bool)
        +ConfigureServices(services: IServiceCollection) void
        +Configure(app: WebApplication, env: IWebHostEnvironment) void
        +ConfigureSwagger(services: IServiceCollection) void
    }

    class HealthCheckController {
        <<controller>>
        -IAnalyticsHealthCheckService _analyticsHealthCheckService
        +HealthCheckController(analyticsHealthCheckService: IAnalyticsHealthCheckService)
        +HealthCheckAsync() Task~IActionResult~
    }

    class IAnalyticsHealthCheckService {
        <<interface>>
        +HealthCheckAsync() Task~IActionResult~
    }

    class AnalyticsHealthCheckService {
        <<service>>
        +HealthCheckAsync() Task~IActionResult~
    }

    class GetAnalyticsHealthCheckResponse {
        <<dto>>
        +string Message
        +GetAnalyticsHealthCheckResponse()
        +GetAnalyticsHealthCheckResponse(message: string)
    }

    class PaymentController {
        <<controller>>
        -IAnalyticsPaymentService _analyticsPaymentService
        -JsonWebTokenService _jsonWebTokenService
        +PaymentController(analyticsPaymentService: IAnalyticsPaymentService, jsonWebTokenService: JsonWebTokenService)
        +GetPaymentSummaryBalanceAsync(authorization: string, request: GetPaymentSummaryBalanceRequest) Task~IActionResult~
        +GetPaymentSummaryGoalsAsync(authorization: string, request: GetPaymentSummaryGoalsRequest) Task~IActionResult~
    }

    class IAnalyticsPaymentService {
        <<interface>>
        +GetPaymentSummaryBalanceAsync(request: GetPaymentSummaryBalanceRequest) Task~IActionResult~
        +GetPaymentSummaryGoalsAsync(request: GetPaymentSummaryGoalsRequest) Task~IActionResult~
    }

    class AnalyticsPaymentService {
        <<service>>
        -int MaxGroupedMonths
        -int MaxLookbackYears
        -AnalyticsUserModel _analyticsUserModel
        -AnalyticsTransactionModel _analyticsTransactionModel
        -Func~DateTime~ _utcNowProvider
        +AnalyticsPaymentService(analyticsUserModel: AnalyticsUserModel, analyticsTransactionModel: AnalyticsTransactionModel)
        ~AnalyticsPaymentService(analyticsUserModel: AnalyticsUserModel, analyticsTransactionModel: AnalyticsTransactionModel, utcNowProvider: Func~DateTime~)
        +GetPaymentSummaryBalanceAsync(request: GetPaymentSummaryBalanceRequest) Task~IActionResult~
        +GetPaymentSummaryGoalsAsync(request: GetPaymentSummaryGoalsRequest) Task~IActionResult~
        -ResolveActiveGoal(row: PaymentSummaryGoalsTransactionView, categoryHierarchyById: CategoryHierarchyMap?) ResolvedGoalInfo?
    }

    class PaginationRequestBase {
        <<dto>>
        +int Page
        +int PageSize
    }

    class PaginationClaimRequestBase {
        <<dto>>
        -string Email
        +GetEmail() string
        +SetEmail(email: string) void
    }

    class GetPaymentSummaryBalanceRequest {
        <<dto>>
        -HashSet~string~ AllowedQueryParameters
        -List~string~ UnexpectedQueryParameters
        +DateTime? FromDate
        +DateTime? ToDate
        +GetUnexpectedQueryParameters() IReadOnlyList~string~
        +SetUnexpectedQueryParameters(queryKeys: IEnumerable~string~) void
    }

    class GetPaymentSummaryBalanceValidatorAsync {
        <<validator>>
        +GetPaymentSummaryBalanceValidatorAsync()
        +ValidateAsync(request: GetPaymentSummaryBalanceRequest) Task~ValidationResult~
    }

    class UserEntity {
        <<entity>>
        +int Id
        +string Email
        +int StatusId
    }

    class TransactionEntity {
        <<entity>>
        +Guid Id
        +int UserId
        +decimal Amount
        +DateTime PayDate
        +int TransactionSituationId
        +int TransactionStatusId
    }

    class AnalyticsUserModel {
        <<repository>>
        -AuthReplica _authReplicaNodeDatabase
        +AnalyticsUserModel(authReplicaNodeDatabase: AuthReplica)
        +GetActiveUserByEmailAsync(email: string, statusId: int) Task~UserEntity~
    }

    class AnalyticsTransactionModel {
        <<repository>>
        -CoreReplica _coreReplicaNodeDatabase
        +AnalyticsTransactionModel(coreReplicaNodeDatabase: CoreReplica)
        +GetPaymentSummaryBalanceByPeriodAsync(page: int, pageSize: int, userId: int, fromDate: DateTime, toDateExclusive: DateTime) Task~Tuple~
        +GetPaymentSummaryGoalsTransactionsAsync(userId: int, startDate: DateTime, endDateExclusive: DateTime, transactionStatusId: EnumTransactionStatus?, transactionSituationId: EnumTransactionSituation?) Task~List~PaymentSummaryGoalsTransactionView~~
        +GetUserCategoryGoalHierarchyAsync(userId: int) Task~List~AnalyticsCategoryGoalHierarchyView~~
    }

    class AuthReplica {
        <<context>>
        +DbSet~UserEntity~ Users
    }

    class CoreReplica {
        <<context>>
        +DatabaseFacade Database
    }

    class PaymentSummaryBalancePeriodView {
        <<dto>>
        +string Period
        +decimal Income
        +decimal Outcome
        +int Records
        +PaymentSummaryBalancePeriodView()
        +PaymentSummaryBalancePeriodView(period: string, income: decimal, outcome: decimal, records: int)
    }

    class GetPaymentSummaryBalanceResponse {
        <<dto>>
        +string FromPeriod
        +string ToPeriod
        +decimal TotalIncome
        +decimal TotalOutcome
        +decimal Total
        +List~PeriodDetailMap~ Details
        +GetPaymentSummaryBalanceResponse()
        +GetPaymentSummaryBalanceResponse(fromDate: DateTime, toDate: DateTime, periods: IEnumerable~PaymentSummaryBalancePeriodView~)
    }

    class PaymentSummaryBalanceDetailItemResponse {
        <<dto>>
        +decimal Income
        +decimal Outcome
        +decimal Total
        +PaymentSummaryBalanceDetailItemResponse()
        +PaymentSummaryBalanceDetailItemResponse(view: PaymentSummaryBalancePeriodView)
    }

    class ResponsePaginationBase~T~ {
        <<dto>>
        +int Page
        +int PageSize
        +int Records
        +List~T~ Items
    }

    class ResponseApiSucess {
        <<dto>>
        +bool Success
        +object? Data
        +List~int~ Code
        +ResponseApiSucess(data: object?, code: EnumErrosApi)
    }

    class ResponseApiError {
        <<dto>>
        +bool Error
        +List~string~ Messages
        +int Errors
        +List~int~ Code
    }

    class ApiResponsePipelineExtensions {
        <<service>>
        +BuildInvalidModelStateResult(context: ActionContext) IActionResult
        +CreateStandardizedJwtBearerEvents() JwtBearerEvents
        +UseGlobalExceptionMiddleware(app: IApplicationBuilder) IApplicationBuilder
    }

    class GlobalExceptionMiddleware {
        <<middleware>>
        +InvokeAsync(context: HttpContext) Task
    }

    class JsonWebTokenConfiguration {
        <<configuration>>
        +string PrivateKey
        +string Issuer
        +string Audience
    }

    class JsonWebTokenService {
        <<service>>
        +GetClaimValue(token: string, claimName: string) Task~string~
    }

    class EnumErrosApi {
        <<enumeration>>
        +API_400_INVALID_REQUEST_MODEL = 356
        +API_400_VALIDATION_ERROR = 357
        +API_401_UNAUTHORIZED = 358
        +API_403_FORBIDDEN = 359
        +API_500_INTERNAL_SERVER_ERROR = 360
        +HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE = 361
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL = 362
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL = 363
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE = 364
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE = 365
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_FROM_DATE = 366
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_TO_DATE = 367
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_DATE_RANGE = 368
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_RANGE = 369
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER = 370
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND = 371
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS = 372
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL = 373
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER = 383
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_LOOKBACK = 386
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND = 387
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS = 388
    }

    PaginationRequestBase <|-- PaginationClaimRequestBase
    PaginationClaimRequestBase <|-- GetPaymentSummaryBalanceRequest
    UserEntity <|-- AnalyticsUserModel
    TransactionEntity <|-- AnalyticsTransactionModel

    IAnalyticsHealthCheckService <|.. AnalyticsHealthCheckService : implements
    HealthCheckController --> IAnalyticsHealthCheckService : injects
    AnalyticsHealthCheckService ..> GetAnalyticsHealthCheckResponse : creates
    AnalyticsHealthCheckService ..> ResponseApiSucess : wraps
    AnalyticsHealthCheckService ..> EnumErrosApi : returns 361

    IAnalyticsPaymentService <|.. AnalyticsPaymentService : implements
    PaymentController --> IAnalyticsPaymentService : injects
    PaymentController --> JsonWebTokenService : extracts email claim
    PaymentController ..> GetPaymentSummaryBalanceRequest : receives
    AnalyticsPaymentService ..> GetPaymentSummaryBalanceValidatorAsync : validates
    AnalyticsPaymentService --> AnalyticsUserModel : verifies active user
    AnalyticsPaymentService --> AnalyticsTransactionModel : queries balance and goals
    AnalyticsUserModel --> AuthReplica : EF Core AsNoTracking
    AnalyticsTransactionModel --> CoreReplica : Dapper parameterized SQL
    AnalyticsTransactionModel ..> PaymentSummaryBalancePeriodView : materializes
    AnalyticsPaymentService ..> GetPaymentSummaryBalanceResponse : aggregates totals
    GetPaymentSummaryBalanceResponse "1" *-- "0..*" PaymentSummaryBalanceDetailItemResponse : details
    GetPaymentSummaryBalanceResponse ..> PaymentSummaryBalancePeriodView : maps YYYY-MM-DD
    AnalyticsPaymentService ..> ResponsePaginationBase~T~ : paginates
    AnalyticsPaymentService ..> ResponseApiSucess : returns 372 or 388
    AnalyticsPaymentService ..> ResponseApiError : returns 362..371 or 373..387
    AnalyticsPaymentService ..> EnumErrosApi : maps 362..388

    Startup ..> AuthReplica : registers DbContext
    Startup ..> CoreReplica : registers DbContext
    Startup ..> AnalyticsUserModel : registers Scoped
    Startup ..> AnalyticsTransactionModel : registers Scoped
    Startup ..> IAnalyticsHealthCheckService : registers Scoped
    Startup ..> AnalyticsHealthCheckService : binds implementation
    Startup ..> IAnalyticsPaymentService : registers Scoped
    Startup ..> AnalyticsPaymentService : binds implementation
    Startup ..> JsonWebTokenConfiguration : registers Singleton
    Startup ..> JsonWebTokenService : registers Scoped
    Startup ..> ApiResponsePipelineExtensions : configures pipeline
    ApiResponsePipelineExtensions ..> GlobalExceptionMiddleware : registers
    ApiResponsePipelineExtensions ..> ResponseApiError : constructs errors
    ApiResponsePipelineExtensions ..> EnumErrosApi : maps 356 358 359 360
```

---

## 🎯 2. Casos de Uso (`NievoEasyFin.Analytics`)

O diagrama abaixo representa as capacidades de negócio e monitoramento operacional expostas pelo microsserviço `NievoEasyFin.Analytics`:

```mermaid
flowchart LR
    actor_ops["👤 Operador / Monitoramento"]
    actor_user["👤 Usuário Autenticado"]
    actor_auth_replica["🗄️ Réplica de Identidade (AuthReplica)"]
    actor_core_replica["🗄️ Réplica Financeira (CoreReplica)"]

    subgraph AnalyticsSystem ["Sistema: NievoEasyFin Analytics"]
        uc_health(["Verificar Disponibilidade do Serviço"])
        uc_auth(["Validar Identidade Ativa via JWT"])
        uc_summary(["Consultar Resumo Analítico de Saldo por Período"])
        uc_paginate(["Paginar Evolução Diária de Receitas e Despesas"])
        uc_summary_goals(["Consultar Resumo Mensal de Pagamentos por Metas"])
        uc_paginate_goals(["Paginar Metas Ativas e Agrupar Categorias por Mês"])
        uc_filter_goals(["Filtrar Metas por Status e Situação de Transação"])
        uc_empty(["Visualizar Período Sem Movimentações"])

        uc_summary -.->|"<<include>>"| uc_auth
        uc_summary -.->|"<<include>>"| uc_paginate
        uc_summary_goals -.->|"<<include>>"| uc_auth
        uc_summary_goals -.->|"<<include>>"| uc_paginate_goals
        uc_filter_goals -.->|"<<extend>>"| uc_summary_goals
        uc_empty -.->|"<<extend>>"| uc_summary
        uc_empty -.->|"<<extend>>"| uc_summary_goals
    end

    actor_ops --- uc_health
    actor_user --- uc_summary
    actor_user --- uc_summary_goals
    uc_auth --> actor_auth_replica
    uc_paginate --> actor_core_replica
    uc_paginate_goals --> actor_core_replica
```

---

## 🛠️ 3. Endpoints Administrativos (`/api/admin/v1/HealthCheck`)

### 1. `GET /api/admin/v1/HealthCheck`
Verifica a saúde básica (*liveness*) do microsserviço `NievoEasyFin.Analytics`.

- **Base URL Local (Desenvolvimento):** `http://localhost:5204` (HTTPS: `https://localhost:7282`; Swagger UI em `http://localhost:5204/swagger`).
- **Autorização:** Livre (`[AllowAnonymous]`).
- **Headers Recomendados:**
  - `Accept: application/json`
- **Respostas:**
  - `200 OK`: Serviço operacional (`361` — `HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE`, descrição `"Analytics service is alive."`). Retorna `ResponseApiSucess` encapsulando `GetAnalyticsHealthCheckResponse`:
    ```json
    {
      "success": true,
      "data": {
        "message": "Alive"
      },
      "code": [361]
    }
    ```
  - `500 Internal Server Error`: Exceção não tratada interceptada por `GlobalExceptionMiddleware` (`360` — `API_500_INTERNAL_SERVER_ERROR`), retornando `ResponseApiError` com mensagem genérica sem exposição de detalhes internos:
    ```json
    {
      "error": true,
      "messages": [
        "Ops, our system could may be with problems, try again later."
      ],
      "errors": 1,
      "code": [360]
    }
    ```
  - **Contratos Globais do Pipeline (Aplicáveis a Rotas com Payload / `[Authorize]` do Serviço):**
    - `400 Bad Request` (`356` — `API_400_INVALID_REQUEST_MODEL`): Falha de *model binding* via `ApiResponsePipelineExtensions.BuildInvalidModelStateResult`.
    - `401 Unauthorized` (`358` — `API_401_UNAUTHORIZED`): Token JWT ausente, inválido ou expirado via `JwtBearerEvents.OnChallenge`.
    - `403 Forbidden` (`359` — `API_403_FORBIDDEN`): Chamador autenticado sem permissão via `JwtBearerEvents.OnForbidden`.

- **Exemplo `cURL` (Ambiente Local):**
  ```bash
  curl --location --request GET 'http://localhost:5204/api/admin/v1/HealthCheck' \
    --header 'Accept: application/json'
  ```

### Fluxo de Sequência (`GET /api/admin/v1/HealthCheck`)

```mermaid
sequenceDiagram
    autonumber
    actor Ops as Operador / Monitoramento
    box ASP.NET Core Pipeline (Analytics)
        participant ExMw as GlobalExceptionMiddleware
        participant AuthMw as CORS / Authentication / Authorization
    end
    box Application Layer (Analytics)
        participant Controller as HealthCheckController
        participant Service as IAnalyticsHealthCheckService
    end

    Ops ->>+ ExMw: GET /api/admin/v1/HealthCheck (Accept: application/json)
    ExMw ->>+ AuthMw: next(context)
    Note over AuthMw: Rota anotada com [AllowAnonymous] (ignora desafio JWT 401/403)
    AuthMw ->>+ Controller: Invoca HealthCheckAsync()
    Controller ->>+ Service: HealthCheckAsync()

    alt Exceção Não Tratada no Processamento
        Service -->> ExMw: Exception propagada
        alt Requisição Cancelada pelo Cliente (RequestAborted)
            ExMw ->> ExMw: LogInformation (sem resposta 500)
        else Response.HasStarted == true
            ExMw ->> ExMw: LogError + LogWarning (não sobrescreve resposta)
        else Resposta Ainda Não Iniciada
            ExMw ->> ExMw: LogError + Response.Clear()
            ExMw -->> Ops: 500 Internal Server Error (ResponseApiError code [360])
        end
    else Serviço Operacional (Happy Path)
        Service ->> Service: new GetAnalyticsHealthCheckResponse("Alive")
        Service ->> Service: new ResponseApiSucess(response, HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE)
        Service -->> Controller: 200 OK (ResponseApiSucess code [361])
        Controller -->> AuthMw: IActionResult (200 OK)
        AuthMw -->> ExMw: Resposta HTTP 200 OK
        ExMw -->> Ops: 200 OK { success: true, data: { message: "Alive" }, code: [361] }
    end

    deactivate Service
    deactivate Controller
    deactivate AuthMw
    deactivate ExMw
```

---

## 📊 4. Endpoints Públicos de Pagamento (`/api/public/v1/payment`)

### 1. `GET /api/public/v1/payment/summary-balance`
Retorna o resumo analítico paginado de entradas (`income`), saídas (`outcome`) e saldo líquido (`total`) agrupados por dia (`YYYY-MM-DD`) para o usuário autenticado dentro de uma janela de datas de até 1 ano, operando **estritamente contra as réplicas de leitura** (`AuthReplica` e `CoreReplica`).

- **Base URL Local (Desenvolvimento):** `http://localhost:5204` (HTTPS: `https://localhost:7282`).
- **Controller / Action:** `NievoEasyFin.Analytics.Controllers.Public.PaymentController.GetPaymentSummaryBalanceAsync` (`backend/NievoEasyFin.Analytics/Controllers/Public/v1/PaymentController.cs`).
- **Autorização:** Rota pública autenticada (`[Authorize]`). Requer cabeçalho `Authorization: Bearer <token_jwt>`, do qual a claim `"email"` é extraída via `JsonWebTokenService.GetClaimValue(authorization, "email")`.
- **Headers Obrigatórios / Recomendados:**
  - `Authorization: Bearer <token_jwt>` *(obrigatório)*
  - `Accept: application/json` *(recomendado)*

#### Query Parameters Permitidos (Exclusivos, Case-Insensitive)

Qualquer parâmetro de query adicional além dos 4 parâmetros abaixo é rejeitado imediatamente com `400 Bad Request` (`370` — `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER`).

| Parâmetro | Tipo | Obrigatório | Regras de Validação |
| :--- | :--- | :---: | :--- |
| `page` | `int` | Sim | Número da página (1-based). Deve ser estritamente maior que `0` (`> 0`). |
| `page_size` | `int` | Sim | Quantidade máxima de dias distintos (`YYYY-MM-DD`) por página. Deve estar entre `1` e `50` (`1..50`). |
| `from_date` | `DateTime` (`YYYY-MM-DD`) | Sim | Data inicial inclusiva (normalizada para `00:00:00`). Deve ser `<= to_date`. |
| `to_date` | `DateTime` (`YYYY-MM-DD`) | Sim | Data final inclusiva (aplicada em SQL via limite exclusivo `< to_date.Date.AddDays(1)`). O intervalo máximo permitido é de **1 ano** (`to_date <= from_date.AddYears(1)`). |

#### Regras de Negócio e Estratégia Somente-Réplica

1. **Validação Plana Antes de I/O (`GetPaymentSummaryBalanceValidatorAsync` + `AnalyticsPaymentService`):**
   - Valida claim `email` não vazia (`362`) e formato de e-mail válido (`363`), `page > 0` (`364`), `1 <= page_size <= 50` (`365`), `from_date` obrigatório (`366`) e `to_date` obrigatório (`367`).
   - Rejeita qualquer parâmetro extra de query string (`370`), valida `from_date <= to_date` (`368`) e garante janela máxima de 1 ano (`toDate <= fromDate.AddYears(1)`, `369`).
2. **Verificação de Usuário Ativo em `AuthReplica` (`AnalyticsUserModel.GetActiveUserByEmailAsync`):**
   - Consulta somente-leitura via EF Core `.AsNoTracking()` em `AuthReplica.Users` filtrando `Email == email && StatusId == (int)EnumUserStatus.ACTIVE (1)`.
   - Quando o usuário não existe ou não está ativo, retorna `404 Not Found` (`371`) **sem realizar nenhuma consulta em `CoreReplica`**.
3. **Agregação Diária Parametrizada em `CoreReplica` (`AnalyticsTransactionModel.GetPaymentSummaryBalanceByPeriodAsync`):**
   - Executa SQL parametrizado via Dapper sobre `payment."transaction"` usando a conexão de `CoreReplica`:
     - Filtra `t.user_id = @userId`, `t.pay_date >= @fromDate AND t.pay_date < @toDateExclusive`.
     - Exclui transações com `t.transaction_status_id` em `EnumTransactionStatus.CANCELADO (5)` ou `EnumTransactionStatus.ESTORNADO (6)`.
     - Agrupa por `TO_CHAR(t.pay_date, 'YYYY-MM-DD') AS Period`.
     - Soma `ABS(t.amount)` para `income` (`EnumTransactionSituation.ENTRADA = 1`) e `outcome` (`EnumTransactionSituation.SAIDA = 2`).
     - Calcula `COUNT(*) OVER() AS Records` (total de dias distintos elegíveis na janela), ordena por `Period DESC` (dia mais recente primeiro) e aplica `LIMIT @limit OFFSET @offset`.
4. **Totalização na Camada de Aplicação (`AnalyticsPaymentService` + `GetPaymentSummaryBalanceResponse`):**
   - Quando não existem transações válidas no intervalo (ou página sem resultados), retorna `200 OK` com `records: 0`, `items: []` e `code: [372]`.
   - Quando existem períodos diários, calcula com precisão `decimal`:
     - Em cada dia (`PaymentSummaryBalanceDetailItemResponse`): `total = income - outcome`.
     - Monta `details` como `List<Dictionary<string, PaymentSummaryBalanceDetailItemResponse>>` (`list[dict]`) preservando a ordem decrescente dos períodos diários `YYYY-MM-DD`.
     - Calcula `from_period` (`from_date` formatado com `"yyyy-MM-dd"` via `CultureInfo.InvariantCulture`), `to_period` (`to_date` formatado com `"yyyy-MM-dd"` via `CultureInfo.InvariantCulture`), `total_income = SUM(income)`, `total_outcome = SUM(outcome)` e `total = total_income - total_outcome`.

#### Catálogo de Códigos `EnumErrosApi` do Endpoint (`362..372` + Pipeline Global)

| ID | Membro `EnumErrosApi` | HTTP | Descrição (`[Description]`) |
| :---: | :--- | :---: | :--- |
| `356` | `API_400_INVALID_REQUEST_MODEL` | `400` | Falha de *model binding* de query params (ex.: data ou inteiro malformado). |
| `358` | `API_401_UNAUTHORIZED` | `401` | Token Bearer JWT ausente, inválido ou expirado. |
| `359` | `API_403_FORBIDDEN` | `403` | Chamador autenticado sem permissão para acessar o recurso. |
| `360` | `API_500_INTERNAL_SERVER_ERROR` | `500` | Erro interno não tratado interceptado por `GlobalExceptionMiddleware`. |
| `362` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL` | `400` | `"User email from token cannot be empty."` |
| `363` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL` | `400` | `"User email from token is invalid."` |
| `364` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE` | `400` | `"Page must be greater than 0."` |
| `365` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE` | `400` | `"Page size must be between 1 and 50."` |
| `366` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_FROM_DATE` | `400` | `"Start date (from_date) is required."` |
| `367` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_TO_DATE` | `400` | `"End date (to_date) is required."` |
| `368` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_DATE_RANGE` | `400` | `"Start date (from_date) cannot be greater than end date (to_date)."` |
| `369` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_RANGE` | `400` | `"Date range cannot exceed 1 year."` |
| `370` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER` | `400` | `"Only page, page_size, from_date, and to_date query parameters are allowed."` |
| `371` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND` | `404` | `"Active user not found for the provided token email."` |
| `372` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS` | `200` | `"Payment summary balance retrieved successfully."` |

#### Exemplos de Resposta

- **`200 OK` (Com Movimentações no Período — `code: [372]`):**
  ```json
  {
    "success": true,
    "data": {
      "page": 1,
      "page_size": 10,
      "records": 3,
      "items": [
        {
          "from_period": "2025-05-01",
          "to_period": "2025-06-30",
          "total_income": 200.75,
          "total_outcome": 300.25,
          "total": -99.50,
          "details": [
            {
              "2025-06-30": {
                "income": 100.75,
                "outcome": 50.15,
                "total": 50.60
              }
            },
            {
              "2025-06-12": {
                "income": 0,
                "outcome": 150.1,
                "total": -150.1
              }
            },
            {
              "2025-05-01": {
                "income": 100,
                "outcome": 100,
                "total": 0
              }
            }
          ]
        }
      ]
    },
    "code": [372]
  }
  ```

- **`200 OK` (Período Sem Transações Elegíveis — `code: [372]`):**
  ```json
  {
    "success": true,
    "data": {
      "page": 1,
      "page_size": 10,
      "records": 0,
      "items": []
    },
    "code": [372]
  }
  ```

- **`400 Bad Request` (Exemplo: Parâmetro de Query Extra — `code: [370]`):**
  ```json
  {
    "error": true,
    "messages": [
      "Only page, page_size, from_date, and to_date query parameters are allowed."
    ],
    "errors": 1,
    "code": [370]
  }
  ```

- **`400 Bad Request` (Exemplo: Intervalo Maior que 1 Ano — `code: [369]`):**
  ```json
  {
    "error": true,
    "messages": [
      "Date range cannot exceed 1 year."
    ],
    "errors": 1,
    "code": [369]
  }
  ```

- **`404 Not Found` (Usuário Ausente ou Inativo em `AuthReplica` — `code: [371]`):**
  ```json
  {
    "error": true,
    "messages": [
      "Active user not found for the provided token email."
    ],
    "errors": 1,
    "code": [371]
  }
  ```

- **`401 Unauthorized` (Token JWT Ausente ou Inválido — `code: [358]`):**
  ```json
  {
    "error": true,
    "messages": [
      "Authentication is required or the provided token is invalid."
    ],
    "errors": 1,
    "code": [358]
  }
  ```

- **Exemplo `cURL` (Ambiente Local):**
  ```bash
  curl --location --request GET 'http://localhost:5204/api/public/v1/payment/summary-balance?page=1&page_size=10&from_date=2025-05-01&to_date=2025-06-30' \
    --header 'Accept: application/json' \
    --header 'Authorization: Bearer <SEU_TOKEN_JWT>'
  ```

### Fluxo de Sequência (`GET /api/public/v1/payment/summary-balance`)

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente / Dashboard
    box ASP.NET Core Pipeline (Analytics)
        participant ExMw as GlobalExceptionMiddleware
        participant JwtMw as JwtBearer Middleware
        participant ModelBind as InvalidModelStateResponseFactory
    end
    box Application Layer (Analytics)
        participant Controller as PaymentController
        participant JwtSvc as JsonWebTokenService
        participant Service as AnalyticsPaymentService
        participant Validator as GetPaymentSummaryBalanceValidatorAsync
    end
    box Read-Replica Data Layer
        participant UserModel as AnalyticsUserModel
        participant AuthDb as AuthReplica (PostgreSQL)
        participant TxModel as AnalyticsTransactionModel
        participant CoreDb as CoreReplica (PostgreSQL)
    end

    Client ->>+ ExMw: GET /api/public/v1/payment/summary-balance (Bearer JWT + Query)
    ExMw ->>+ JwtMw: next(context)

    alt Token Ausente, Inválido ou Expirado
        JwtMw -->> Client: 401 Unauthorized (ResponseApiError code [358])
    else Token Válido Sem Permissão
        JwtMw -->> Client: 403 Forbidden (ResponseApiError code [359])
    else JWT Autorizado
        JwtMw ->>+ ModelBind: Model Binding (page, page_size, from_date, to_date)
        alt Falha de Model Binding
            ModelBind -->> Client: 400 Bad Request (ResponseApiError code [356])
        else ModelState Válido
            ModelBind ->>+ Controller: GetPaymentSummaryBalanceAsync(authorization, request)
            Controller ->>+ JwtSvc: GetClaimValue(authorization, "email")
            JwtSvc -->>- Controller: email
            Controller ->> Controller: request.SetEmail(email) e SetUnexpectedQueryParameters(Request.Query.Keys)
            Controller ->>+ Service: GetPaymentSummaryBalanceAsync(request)
            Service ->>+ Validator: ValidateAsync(request)
            Validator -->>- Service: ValidationResult

            alt Falha FluentValidation (email, page, page_size, from_date, to_date)
                Service -->> Controller: 400 Bad Request (codes 362..367)
                Controller -->> Client: 400 Bad Request (ResponseApiError)
            else Query Parameter Extra Detectado
                Service -->> Controller: 400 Bad Request (code [370])
                Controller -->> Client: 400 Bad Request (ResponseApiError)
            else from_date Maior que to_date
                Service -->> Controller: 400 Bad Request (code [368])
                Controller -->> Client: 400 Bad Request (ResponseApiError)
            else Intervalo Maior que 1 Ano
                Service -->> Controller: 400 Bad Request (code [369])
                Controller -->> Client: 400 Bad Request (ResponseApiError)
            else Filtros e Limites Válidos
                Service ->>+ UserModel: GetActiveUserByEmailAsync(email, ACTIVE)
                UserModel ->>+ AuthDb: SELECT user WHERE email = @email AND status_id = 1 (AsNoTracking)
                AuthDb -->>- UserModel: UserEntity ou null
                UserModel -->>- Service: user

                alt Usuário Não Encontrado ou Inativo
                    Note over Service,CoreDb: CoreReplica não é consultado quando usuário é ausente/inativo
                    Service -->> Controller: 404 Not Found (code [371])
                    Controller -->> Client: 404 Not Found (ResponseApiError)
                else Usuário Ativo Confirmado
                    Service ->>+ TxModel: GetPaymentSummaryBalanceByPeriodAsync(page, pageSize, user.Id, fromDate, toDateExclusive)
                    TxModel ->>+ CoreDb: Dapper SQL GROUP BY TO_CHAR(t.pay_date, 'YYYY-MM-DD') (exclui CANCELADO=5 e ESTORNADO=6, COUNT(*) OVER(), ORDER BY Period DESC)
                    alt Exceção Não Tratada de Banco ou Infra
                        CoreDb -->> ExMw: Exception propagada
                        ExMw ->> ExMw: LogError + Response.Clear()
                        ExMw -->> Client: 500 Internal Server Error (ResponseApiError code [360])
                    else Consulta Concluída
                        CoreDb -->> TxModel: Rows (Period YYYY-MM-DD, Income, Outcome, Records)
                        TxModel -->> Service: (periods, records)
                        alt Nenhum Período Diário Retornado
                            Service -->> Controller: 200 OK (records: 0, items: [], code [372])
                            Controller -->> Client: 200 OK (ResponseApiSucess)
                        else Períodos Diários Encontrados (Happy Path)
                            Service ->> Service: new GetPaymentSummaryBalanceResponse(fromDate, toDate, periods)
                            Service ->> Service: Formata from_period/to_period (yyyy-MM-dd), soma total_income, total_outcome, total e details por YYYY-MM-DD (decimal)
                            Service -->> Controller: 200 OK (ResponsePaginationBase + code [372])
                            Controller -->> Client: 200 OK (ResponseApiSucess)
                        end
                    end
                    deactivate CoreDb
                    deactivate TxModel
                end
            end
            deactivate Service
            deactivate Controller
        end
        deactivate ModelBind
    end
    deactivate JwtMw
    deactivate ExMw
```

### Fluxo de Decisão e Policy Gates (`GET /api/public/v1/payment/summary-balance`)

```mermaid
flowchart TD
    start_node(["Início: GET /api/public/v1/payment/summary-balance"]) --> auth_gate{"JWT Bearer válido?"}
    auth_gate -->|"Não (ausente ou inválido)"| end_401(["Fim: 401 Unauthorized - code [358]"])
    auth_gate -->|"Sem permissão"| end_403(["Fim: 403 Forbidden - code [359]"])
    auth_gate -->|"Sim"| model_gate{"ModelState válido?"}

    model_gate -->|"Não"| end_356(["Fim: 400 Bad Request - code [356]"])
    model_gate -->|"Sim"| extract_ctx["Extrai claim email do JWT e captura query keys extras"]
    extract_ctx --> val_gate{"FluentValidation válido? (email, page > 0, 1 <= page_size <= 50, from_date, to_date)"}

    val_gate -->|"Não"| end_val(["Fim: 400 Bad Request - codes [362..367]"])
    val_gate -->|"Sim"| extra_gate{"Existem query params fora de page, page_size, from_date, to_date?"}

    extra_gate -->|"Sim"| end_370(["Fim: 400 Bad Request - code [370]"])
    extra_gate -->|"Não"| range_gate{"from_date <= to_date?"}

    range_gate -->|"Não"| end_368(["Fim: 400 Bad Request - code [368]"])
    range_gate -->|"Sim"| max_year_gate{"to_date <= from_date + 1 ano?"}

    max_year_gate -->|"Não"| end_369(["Fim: 400 Bad Request - code [369]"])
    max_year_gate -->|"Sim"| auth_db[("Consulta AuthReplica: usuário ativo (StatusId = 1)")]
    auth_db --> user_gate{"Usuário ativo encontrado?"}

    user_gate -->|"Não"| end_371(["Fim: 404 Not Found - code [371] (sem consultar CoreReplica)"])
    user_gate -->|"Sim"| core_db[("Consulta CoreReplica (Dapper): payment.transaction excluindo CANCELADO (5) e ESTORNADO (6), GROUP BY TO_CHAR(t.pay_date, 'YYYY-MM-DD'), ORDER BY Period DESC")]
    core_db --> rows_gate{"Consulta retornou dias distintos?"}

    rows_gate -->|"Não"| end_empty(["Fim: 200 OK - records: 0, items: [], code [372]"])
    rows_gate -->|"Sim"| calc_app["Calcula na aplicação (decimal): from_period/to_period (yyyy-MM-dd), total diário, details (list[dict] por YYYY-MM-DD), total_income, total_outcome e total geral"]
    calc_app --> end_ok(["Fim: 200 OK - ResponsePaginationBase + code [372]"])
```

---

### 2. `GET /api/public/v1/payment/summary-goals`
Retorna o resumo analítico mensal (`YYYY-MM`) de pagamentos do usuário autenticado agrupado por **metas financeiras ativas** e suas respectivas **categorias** (preservando o sinal original das transações e resolvendo hierarquias de subcategorias em memória sob demanda), operando **estritamente contra as réplicas de leitura** (`AuthReplica` e `CoreReplica`).

- **Base URL Local (Desenvolvimento):** `http://localhost:5204` (HTTPS: `https://localhost:7282`).
- **Controller / Action:** `NievoEasyFin.Analytics.Controllers.Public.PaymentController.GetPaymentSummaryGoalsAsync` (`backend/NievoEasyFin.Analytics/Controllers/Public/v1/PaymentController.cs`).
- **Autorização:** Rota pública autenticada (`[Authorize]`). Requer cabeçalho `Authorization: Bearer <token_jwt>`, do qual a claim `"email"` é extraída via `JsonWebTokenService.GetClaimValue(authorization, "email")`.
- **Headers Obrigatórios / Recomendados:**
  - `Authorization: Bearer <token_jwt>` *(obrigatório)*
  - `Accept: application/json` *(recomendado)*

#### Query Parameters Permitidos (Exclusivos, Case-Insensitive)

Qualquer parâmetro de query adicional além dos **6 parâmetros** abaixo é rejeitado imediatamente com `400 Bad Request` (`383` — `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER`).

| Parâmetro | Tipo | Obrigatório | Regras de Validação |
| :--- | :--- | :---: | :--- |
| `page` | `int` | Sim | Número da página (1-based) sobre metas ativas distintas. Deve ser estritamente maior que `0` (`> 0`). |
| `page_size` | `int` | Sim | Quantidade máxima de metas ativas distintas por página. Deve estar entre `1` e `50` (`1..50`). |
| `transaction_status_id` | `EnumTransactionStatus?` (`int`) | Não | Filtro opcional de status único (`1 = EFETIVADO`, `2 = PENDENTE`, `3 = AGENDADO`, `4 = ATRASADO`, `5 = CANCELADO`, `6 = ESTORNADO`). Quando omitido, exclui automaticamente `CANCELADO (5)` e `ESTORNADO (6)`. |
| `transaction_situation_id` | `EnumTransactionSituation?` (`int`) | Não | Filtro opcional de situação de caixa única (`1 = ENTRADA`, `2 = SAIDA`). Quando omitido, inclui todas as situações. |
| `start_period` | `string` (`YYYY-MM`) | Sim | Mês inicial inclusivo no formato estrito `YYYY-MM` (`^\d{4}-(0[1-9]|1[0-2])$`). Não pode ser anterior a **2 anos** do mês atual UTC (`earliestAllowedMonth = new DateTime(utcNow.Year, utcNow.Month, 1).AddYears(-2)`). |
| `end_period` | `string` (`YYYY-MM`) | Sim | Mês final inclusivo no formato estrito `YYYY-MM` (`^\d{4}-(0[1-9]|1[0-2])$`). Deve satisfazer `start_period <= end_period` e no máximo **12 meses agrupados inclusivos** (`((endMonth.Year - startMonth.Year) * 12) + (endMonth.Month - startMonth.Month) + 1 <= 12`). |

#### Regras de Negócio e Estratégia Somente-Réplica

1. **Validação Plana Antes de I/O (`GetPaymentSummaryGoalsValidatorAsync` + `AnalyticsPaymentService`):**
   - Valida claim `email` não vazia (`373`) e e-mail válido (`374`), `page > 0` (`375`), `1 <= page_size <= 50` (`376`), enum `transaction_status_id` válido quando informado (`377`), enum `transaction_situation_id` válido quando informado (`378`), `start_period` obrigatório (`379`) no padrão estrito `YYYY-MM` (`380`) e `end_period` obrigatório (`381`) no padrão estrito `YYYY-MM` (`382`).
   - Rejeita qualquer parâmetro extra de query string (`383`), valida `start_period <= end_period` (`384`), impõe o limite máximo de 12 meses agrupados inclusivos (`385`) e bloqueia janelas com `start_period` anterior a 2 anos do mês atual UTC (`386`).
2. **Verificação de Usuário Ativo em `AuthReplica` (`AnalyticsUserModel.GetActiveUserByEmailAsync`):**
   - Consulta somente-leitura via EF Core `.AsNoTracking()` em `AuthReplica.Users` filtrando `Email == email && StatusId == (int)EnumUserStatus.ACTIVE (1)`.
   - Quando o usuário não existe ou está inativo, retorna `404 Not Found` (`387`) **sem realizar nenhuma consulta em `CoreReplica`**.
3. **Consulta 1 — Agregação Mensal Parametrizada em `CoreReplica` (`AnalyticsTransactionModel.GetPaymentSummaryGoalsTransactionsAsync`):**
   - Executa SQL parametrizado via Dapper sobre `payment."transaction" pt` com `INNER JOIN goals.category gc ON pt.categorie_id = gc.id` e `LEFT JOIN goals.goals gg ON gc.goal_id = gg.id AND gg.active = true AND gg.user_id = @userId`.
   - Filtra `pt.user_id = @userId`, `gc.user_id = @userId`, `pt.pay_date >= @startDate` (1º dia de `start_period`) e `pt.pay_date < @endDateExclusive` (1º dia do mês seguinte ao `end_period`).
   - Aplica filtro exato de `transaction_status_id` quando informado ou exclui `CANCELADO (5)` e `ESTORNADO (6)` por padrão; aplica filtro exato de `transaction_situation_id` quando informado.
   - Agrupa por `TO_CHAR(pt.pay_date, 'YYYY-MM')` e `gc.id`, mantendo `SUM(pt.amount)` com **sinal original** (`TransactionAmountSum`).
4. **Consulta 2 (Sob Demanda) e Resolução em Memória da Hierarquia de Categorias (`GetUserCategoryGoalHierarchyAsync` + `AnalyticsPaymentService.ResolveActiveGoal`):**
   - Executada **somente** quando a Consulta 1 retorna ao menos uma linha com `GoalId == null && ParentCategory != null` (subcategorias sem vínculo direto de meta).
   - Busca todas as categorias do usuário com `LEFT JOIN goals.goals gg ON gc.goal_id = gg.id AND gg.active = true AND gg.user_id = @userId`, evitando CTE recursiva no PostgreSQL.
   - `ResolveActiveGoal` percorre a cadeia `parent_category -> categoria raiz -> meta ativa` em memória utilizando `Dictionary<int, AnalyticsCategoryGoalHierarchyView>` e `HashSet<int>` (`visitedCategoryIds`) para proteção contra ciclos infinitos. Transações ligadas a metas inativas ou ciclos sem meta ativa são descartadas.
5. **Ordenação, Paginação por Metas Ativas e Serialização Dinâmica (`GetPaymentSummaryGoalsResponse` + `[JsonExtensionData]`):**
   - Agrupa entradas resolvidas por `GoalId`, ordena metas de forma determinística por `GoalName` (case-insensitive ASC) e `GoalId` ASC, e pagina com `Skip((page - 1) * pageSize).Take(pageSize)` reportando `records = totalGoals`.
   - Dentro de cada meta (`PaymentSummaryGoalsDetailItemResponse`), serializa `goal_name`, `is_percent`, `goal_amount` e chaves dinâmicas `YYYY-MM` no mesmo nível JSON via `[JsonExtensionData] Periods`, ordenadas de forma decrescente (`YYYY-MM` DESC), contendo listas de `PaymentSummaryGoalsCategoryItemResponse` (`transaction_amount_sum`, `category_name`) ordenadas por `CategoryName` (case-insensitive ASC) e `CategoryId` ASC.
   - Quando não há transações ou metas ativas elegíveis, retorna `200 OK` com `records: 0, items: []` (`code: [388]`); quando `page` ultrapassa a última página, retorna `200 OK` com `records: totalGoals, items: []` (`code: [388]`).

#### Catálogo de Códigos `EnumErrosApi` do Endpoint (`373..388` + Pipeline Global)

| ID | Membro `EnumErrosApi` | HTTP | Descrição (`[Description]`) |
| :---: | :--- | :---: | :--- |
| `356` | `API_400_INVALID_REQUEST_MODEL` | `400` | Falha de *model binding* de query params (ex.: inteiro ou enum não numérico inválido). |
| `358` | `API_401_UNAUTHORIZED` | `401` | Token Bearer JWT ausente, inválido ou expirado. |
| `359` | `API_403_FORBIDDEN` | `403` | Chamador autenticado sem permissão para acessar o recurso. |
| `360` | `API_500_INTERNAL_SERVER_ERROR` | `500` | Erro interno não tratado interceptado por `GlobalExceptionMiddleware`. |
| `373` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL` | `400` | `"User email from token cannot be empty."` |
| `374` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL` | `400` | `"User email from token is invalid."` |
| `375` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE` | `400` | `"Page must be greater than 0."` |
| `376` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE` | `400` | `"Page size must be between 1 and 50."` |
| `377` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_STATUS_ID` | `400` | `"Transaction status identifier is invalid."` |
| `378` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_SITUATION_ID` | `400` | `"Transaction situation identifier is invalid."` |
| `379` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_START_PERIOD` | `400` | `"Start period (start_period) is required."` |
| `380` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT` | `400` | `"Start period (start_period) must be in YYYY-MM format."` |
| `381` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_END_PERIOD` | `400` | `"End period (end_period) is required."` |
| `382` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_END_PERIOD_FORMAT` | `400` | `"End period (end_period) must be in YYYY-MM format."` |
| `383` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER` | `400` | `"Only page, page_size, transaction_status_id, transaction_situation_id, start_period, and end_period query parameters are allowed."` |
| `384` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PERIOD_RANGE` | `400` | `"Start period (start_period) cannot be greater than end period (end_period)."` |
| `385` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_MONTHS` | `400` | `"Requested period cannot exceed 12 grouped months."` |
| `386` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_LOOKBACK` | `400` | `"Start period (start_period) cannot be older than 2 years from the current month."` |
| `387` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND` | `404` | `"Active user not found for the provided token email."` |
| `388` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS` | `200` | `"Payment summary goals retrieved successfully."` |

#### Exemplos de Resposta

- **`200 OK` (Com Metas Ativas e Chaves Mensais Dinâmicas `YYYY-MM` — `code: [388]`):**
  ```json
  {
    "success": true,
    "data": {
      "page": 1,
      "page_size": 10,
      "records": 2,
      "items": [
        {
          "from_period": "2026-05",
          "to_period": "2026-06",
          "details": [
            {
              "goal_name": "Custos Fixos",
              "is_percent": true,
              "goal_amount": 30,
              "2026-06": [
                {
                  "transaction_amount_sum": -1250.50,
                  "category_name": "Aluguel"
                },
                {
                  "transaction_amount_sum": -210.00,
                  "category_name": "Energia"
                }
              ],
              "2026-05": [
                {
                  "transaction_amount_sum": -1250.50,
                  "category_name": "Aluguel"
                }
              ]
            },
            {
              "goal_name": "Lazer",
              "is_percent": false,
              "goal_amount": 800,
              "2026-06": [
                {
                  "transaction_amount_sum": -185.75,
                  "category_name": "Restaurantes"
                }
              ]
            }
          ]
        }
      ]
    },
    "code": [388]
  }
  ```

- **`200 OK` (Sem Transações ou Metas Ativas Elegíveis — `code: [388]`):**
  ```json
  {
    "success": true,
    "data": {
      "page": 1,
      "page_size": 10,
      "records": 0,
      "items": []
    },
    "code": [388]
  }
  ```

- **`200 OK` (Página Além da Última Disponível — `code: [388]`):**
  ```json
  {
    "success": true,
    "data": {
      "page": 5,
      "page_size": 10,
      "records": 2,
      "items": []
    },
    "code": [388]
  }
  ```

- **`400 Bad Request` (Exemplo: Parâmetro de Query Extra — `code: [383]`):**
  ```json
  {
    "error": true,
    "messages": [
      "Only page, page_size, transaction_status_id, transaction_situation_id, start_period, and end_period query parameters are allowed."
    ],
    "errors": 1,
    "code": [383]
  }
  ```

- **`400 Bad Request` (Exemplo: Período Maior que 12 Meses Agrupados — `code: [385]`):**
  ```json
  {
    "error": true,
    "messages": [
      "Requested period cannot exceed 12 grouped months."
    ],
    "errors": 1,
    "code": [385]
  }
  ```

- **`400 Bad Request` (Exemplo: `start_period` Anterior a 2 Anos — `code: [386]`):**
  ```json
  {
    "error": true,
    "messages": [
      "Start period (start_period) cannot be older than 2 years from the current month."
    ],
    "errors": 1,
    "code": [386]
  }
  ```

- **`404 Not Found` (Usuário Ausente ou Inativo em `AuthReplica` — `code: [387]`):**
  ```json
  {
    "error": true,
    "messages": [
      "Active user not found for the provided token email."
    ],
    "errors": 1,
    "code": [387]
  }
  ```

- **`401 Unauthorized` (Token JWT Ausente ou Inválido — `code: [358]`):**
  ```json
  {
    "error": true,
    "messages": [
      "Authentication is required or the provided token is invalid."
    ],
    "errors": 1,
    "code": [358]
  }
  ```

- **Exemplos `cURL` (Ambiente Local):**
  ```bash
  # Consulta padrão (exclui CANCELADO=5 e ESTORNADO=6, inclui todas as situações)
  curl --location --request GET 'http://localhost:5204/api/public/v1/payment/summary-goals?page=1&page_size=10&start_period=2026-05&end_period=2026-06' \
    --header 'Accept: application/json' \
    --header 'Authorization: Bearer <SEU_TOKEN_JWT>'

  # Consulta filtrando status EFETIVADO (1) e situação SAIDA (2)
  curl --location --request GET 'http://localhost:5204/api/public/v1/payment/summary-goals?page=1&page_size=10&transaction_status_id=1&transaction_situation_id=2&start_period=2026-05&end_period=2026-06' \
    --header 'Accept: application/json' \
    --header 'Authorization: Bearer <SEU_TOKEN_JWT>'
  ```

#### Diagrama de Classes — Contexto Delimitado (`GET /api/public/v1/payment/summary-goals`)

```mermaid
classDiagram
    direction TB

    class PaginationClaimRequestBase {
        <<dto>>
        +int Page
        +int PageSize
        -string Email
        +GetEmail() string
        +SetEmail(email: string) void
    }

    class GetPaymentSummaryGoalsRequest {
        <<dto>>
        -HashSet~string~ AllowedQueryParameters
        -List~string~ UnexpectedQueryParameters
        +EnumTransactionStatus? TransactionStatusId
        +EnumTransactionSituation? TransactionSituationId
        +string? StartPeriod
        +string? EndPeriod
        +GetUnexpectedQueryParameters() IReadOnlyList~string~
        +SetUnexpectedQueryParameters(queryKeys: IEnumerable~string~) void
    }

    class GetPaymentSummaryGoalsValidatorAsync {
        <<validator>>
        -string YearMonthPattern
        +GetPaymentSummaryGoalsValidatorAsync()
        +ValidateAsync(request: GetPaymentSummaryGoalsRequest) Task~ValidationResult~
    }

    class EnumTransactionStatus {
        <<enumeration>>
        +EFETIVADO = 1
        +PENDENTE = 2
        +AGENDADO = 3
        +ATRASADO = 4
        +CANCELADO = 5
        +ESTORNADO = 6
    }

    class EnumTransactionSituation {
        <<enumeration>>
        +ENTRADA = 1
        +SAIDA = 2
    }

    class PaymentController {
        <<controller>>
        -IAnalyticsPaymentService _analyticsPaymentService
        -JsonWebTokenService _jsonWebTokenService
        +GetPaymentSummaryGoalsAsync(authorization: string, request: GetPaymentSummaryGoalsRequest) Task~IActionResult~
    }

    class IAnalyticsPaymentService {
        <<interface>>
        +GetPaymentSummaryGoalsAsync(request: GetPaymentSummaryGoalsRequest) Task~IActionResult~
    }

    class AnalyticsPaymentService {
        <<service>>
        -int MaxGroupedMonths
        -int MaxLookbackYears
        -AnalyticsUserModel _analyticsUserModel
        -AnalyticsTransactionModel _analyticsTransactionModel
        -Func~DateTime~ _utcNowProvider
        +GetPaymentSummaryGoalsAsync(request: GetPaymentSummaryGoalsRequest) Task~IActionResult~
        -ResolveActiveGoal(row: PaymentSummaryGoalsTransactionView, categoryHierarchyById: CategoryHierarchyMap?) ResolvedGoalInfo?
    }

    class AnalyticsTransactionModel {
        <<repository>>
        -CoreReplica _coreReplicaNodeDatabase
        +GetPaymentSummaryGoalsTransactionsAsync(userId: int, startDate: DateTime, endDateExclusive: DateTime, transactionStatusId: EnumTransactionStatus?, transactionSituationId: EnumTransactionSituation?) Task~List~PaymentSummaryGoalsTransactionView~~
        +GetUserCategoryGoalHierarchyAsync(userId: int) Task~List~AnalyticsCategoryGoalHierarchyView~~
    }

    class PaymentSummaryGoalsTransactionView {
        <<dto>>
        +string Period
        +decimal TransactionAmountSum
        +int CategoryId
        +string CategoryName
        +int? ParentCategory
        +int? GoalId
        +string? GoalName
        +int? GoalAmount
        +bool? IsPercent
        +int Records
    }

    class AnalyticsCategoryGoalHierarchyView {
        <<dto>>
        +int CategoryId
        +string CategoryName
        +int? ParentCategory
        +int? GoalId
        +int? ActiveGoalId
        +string? GoalName
        +int? GoalAmount
        +bool? IsPercent
        +int Records
        +AnalyticsCategoryGoalHierarchyView(category: CategoryEntity, activeGoal: GoalEntity?)
    }

    class GetPaymentSummaryGoalsResponse {
        <<dto>>
        +string FromPeriod
        +string ToPeriod
        +List~PaymentSummaryGoalsDetailItemResponse~ Details
        +GetPaymentSummaryGoalsResponse(fromMonth: DateTime, toMonth: DateTime, details: List~PaymentSummaryGoalsDetailItemResponse~)
    }

    class PaymentSummaryGoalsDetailItemResponse {
        <<dto>>
        +string GoalName
        +bool IsPercent
        +int GoalAmount
        +PeriodsMap Periods
        +PaymentSummaryGoalsDetailItemResponse(goalName: string, isPercent: bool, goalAmount: int, periods: PeriodsMap)
    }

    class PaymentSummaryGoalsCategoryItemResponse {
        <<dto>>
        +decimal TransactionAmountSum
        +string CategoryName
        +PaymentSummaryGoalsCategoryItemResponse(view: PaymentSummaryGoalsTransactionView)
    }

    class EnumErrosApi {
        <<enumeration>>
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL = 373
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL = 374
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE = 375
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE = 376
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_STATUS_ID = 377
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_SITUATION_ID = 378
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_START_PERIOD = 379
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT = 380
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_END_PERIOD = 381
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_END_PERIOD_FORMAT = 382
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER = 383
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PERIOD_RANGE = 384
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_MONTHS = 385
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_LOOKBACK = 386
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND = 387
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS = 388
    }

    PaginationClaimRequestBase <|-- GetPaymentSummaryGoalsRequest
    GetPaymentSummaryGoalsRequest ..> EnumTransactionStatus : optional filter
    GetPaymentSummaryGoalsRequest ..> EnumTransactionSituation : optional filter
    IAnalyticsPaymentService <|.. AnalyticsPaymentService : implements
    PaymentController --> IAnalyticsPaymentService : injects
    PaymentController ..> GetPaymentSummaryGoalsRequest : receives
    AnalyticsPaymentService ..> GetPaymentSummaryGoalsValidatorAsync : validates
    AnalyticsPaymentService --> AnalyticsTransactionModel : queries replica
    AnalyticsTransactionModel ..> PaymentSummaryGoalsTransactionView : Query 1 monthly rows
    AnalyticsTransactionModel ..> AnalyticsCategoryGoalHierarchyView : Query 2 on-demand hierarchy
    AnalyticsPaymentService ..> GetPaymentSummaryGoalsResponse : builds paginated summary
    GetPaymentSummaryGoalsResponse "1" *-- "0..*" PaymentSummaryGoalsDetailItemResponse : details
    PaymentSummaryGoalsDetailItemResponse "1" *-- "0..*" PaymentSummaryGoalsCategoryItemResponse : dynamic YYYY-MM buckets
    PaymentSummaryGoalsCategoryItemResponse ..> PaymentSummaryGoalsTransactionView : maps signed sum
    AnalyticsPaymentService ..> EnumErrosApi : maps 373..388
```

### Fluxo de Sequência (`GET /api/public/v1/payment/summary-goals`)

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente / Dashboard
    box ASP.NET Core Pipeline (Analytics)
        participant ExMw as GlobalExceptionMiddleware
        participant JwtMw as JwtBearer Middleware
        participant ModelBind as InvalidModelStateResponseFactory
    end
    box Application Layer (Analytics)
        participant Controller as PaymentController
        participant JwtSvc as JsonWebTokenService
        participant Service as AnalyticsPaymentService
        participant Validator as GetPaymentSummaryGoalsValidatorAsync
    end
    box Read-Replica Data Layer
        participant UserModel as AnalyticsUserModel
        participant AuthDb as AuthReplica (PostgreSQL)
        participant TxModel as AnalyticsTransactionModel
        participant CoreDb as CoreReplica (PostgreSQL)
    end

    Client ->>+ ExMw: GET /api/public/v1/payment/summary-goals (Bearer JWT + Query)
    ExMw ->>+ JwtMw: next(context)

    alt Token Ausente, Inválido ou Expirado
        JwtMw -->> Client: 401 Unauthorized (ResponseApiError code [358])
    else Token Válido Sem Permissão
        JwtMw -->> Client: 403 Forbidden (ResponseApiError code [359])
    else JWT Autorizado
        JwtMw ->>+ ModelBind: Model Binding (page, page_size, status, situation, start_period, end_period)
        alt Falha de Model Binding
            ModelBind -->> Client: 400 Bad Request (ResponseApiError code [356])
        else ModelState Válido
            ModelBind ->>+ Controller: GetPaymentSummaryGoalsAsync(authorization, request)
            Controller ->>+ JwtSvc: GetClaimValue(authorization, "email")
            JwtSvc -->>- Controller: email
            Controller ->> Controller: request.SetEmail(email) e SetUnexpectedQueryParameters(Request.Query.Keys)
            Controller ->>+ Service: GetPaymentSummaryGoalsAsync(request)
            Service ->>+ Validator: ValidateAsync(request)
            Validator -->>- Service: ValidationResult

            alt Falha FluentValidation (email, page, page_size, enums, start_period, end_period)
                Service -->> Controller: 400 Bad Request (codes 373..382)
                Controller -->> Client: 400 Bad Request (ResponseApiError)
            else Query Parameter Extra Detectado
                Service -->> Controller: 400 Bad Request (code [383])
                Controller -->> Client: 400 Bad Request (ResponseApiError)
            else start_period Maior que end_period
                Service -->> Controller: 400 Bad Request (code [384])
                Controller -->> Client: 400 Bad Request (ResponseApiError)
            else Janela Maior que 12 Meses Agrupados
                Service -->> Controller: 400 Bad Request (code [385])
                Controller -->> Client: 400 Bad Request (ResponseApiError)
            else start_period Anterior a 2 Anos do Mês Atual UTC
                Service -->> Controller: 400 Bad Request (code [386])
                Controller -->> Client: 400 Bad Request (ResponseApiError)
            else Filtros e Limites Válidos
                Service ->>+ UserModel: GetActiveUserByEmailAsync(email, ACTIVE)
                UserModel ->>+ AuthDb: SELECT user WHERE email = @email AND status_id = 1 (AsNoTracking)
                AuthDb -->>- UserModel: UserEntity ou null
                UserModel -->>- Service: user

                alt Usuário Não Encontrado ou Inativo
                    Note over Service,CoreDb: CoreReplica não é consultado quando usuário é ausente/inativo
                    Service -->> Controller: 404 Not Found (code [387])
                    Controller -->> Client: 404 Not Found (ResponseApiError)
                else Usuário Ativo Confirmado
                    Service ->>+ TxModel: GetPaymentSummaryGoalsTransactionsAsync(user.Id, startMonth, endDateExclusive, statusId, situationId)
                    TxModel ->>+ CoreDb: Query 1 Dapper SQL (payment.transaction INNER JOIN goals.category LEFT JOIN goals.goals active GROUP BY YYYY-MM, category)
                    alt Exceção Não Tratada de Banco ou Infra
                        CoreDb -->> ExMw: Exception propagada
                        ExMw ->> ExMw: LogError + Response.Clear()
                        ExMw -->> Client: 500 Internal Server Error (ResponseApiError code [360])
                    else Query 1 Concluída
                        CoreDb -->> TxModel: List PaymentSummaryGoalsTransactionView
                        TxModel -->> Service: transactionRows
                        alt Nenhuma Transação Retornada
                            Service -->> Controller: 200 OK (records: 0, items: [], code [388])
                            Controller -->> Client: 200 OK (ResponseApiSucess)
                        else Transações Encontradas
                            opt Existe Linha com GoalId == null e ParentCategory != null
                                Service ->>+ TxModel: GetUserCategoryGoalHierarchyAsync(user.Id)
                                TxModel ->>+ CoreDb: Query 2 Dapper SQL (goals.category LEFT JOIN goals.goals active WHERE gc.user_id = @userId)
                                CoreDb -->>- TxModel: List AnalyticsCategoryGoalHierarchyView
                                TxModel -->>- Service: hierarchyNodes (Dictionary em memória)
                            end
                            Service ->> Service: ResolveActiveGoal com proteção contra ciclos (HashSet) e descarte de metas inativas
                            alt Nenhuma Meta Ativa Elegível
                                Service -->> Controller: 200 OK (records: 0, items: [], code [388])
                                Controller -->> Client: 200 OK (ResponseApiSucess)
                            else Página Além da Última Disponível
                                Service -->> Controller: 200 OK (records: totalGoals, items: [], code [388])
                                Controller -->> Client: 200 OK (ResponseApiSucess)
                            else Metas Paginadas Encontradas (Happy Path)
                                Service ->> Service: Agrupa por GoalName ASC, ordena YYYY-MM DESC (JsonExtensionData) e categorias ASC
                                Service -->> Controller: 200 OK (ResponsePaginationBase + code [388])
                                Controller -->> Client: 200 OK (ResponseApiSucess)
                            end
                        end
                    end
                    deactivate CoreDb
                    deactivate TxModel
                end
            end
            deactivate Service
            deactivate Controller
        end
        deactivate ModelBind
    end
    deactivate JwtMw
    deactivate ExMw
```

### Fluxo de Decisão e Policy Gates (`GET /api/public/v1/payment/summary-goals`)

```mermaid
flowchart TD
    start_node(["Início: GET /api/public/v1/payment/summary-goals"]) --> auth_gate{"JWT Bearer válido?"}
    auth_gate -->|"Não (ausente ou inválido)"| end_401(["Fim: 401 Unauthorized - code [358]"])
    auth_gate -->|"Sem permissão"| end_403(["Fim: 403 Forbidden - code [359]"])
    auth_gate -->|"Sim"| model_gate{"ModelState válido?"}

    model_gate -->|"Não"| end_356(["Fim: 400 Bad Request - code [356]"])
    model_gate -->|"Sim"| extract_ctx["Extrai claim email do JWT e captura query keys extras"]
    extract_ctx --> val_gate{"FluentValidation válido? (email, page > 0, 1 <= page_size <= 50, enums, YYYY-MM)"}

    val_gate -->|"Não"| end_val(["Fim: 400 Bad Request - codes [373..382]"])
    val_gate -->|"Sim"| extra_gate{"Existem query params fora dos 6 permitidos?"}

    extra_gate -->|"Sim"| end_383(["Fim: 400 Bad Request - code [383]"])
    extra_gate -->|"Não"| range_gate{"start_period <= end_period?"}

    range_gate -->|"Não"| end_384(["Fim: 400 Bad Request - code [384]"])
    range_gate -->|"Sim"| max_months_gate{"Meses agrupados inclusivos <= 12?"}

    max_months_gate -->|"Não"| end_385(["Fim: 400 Bad Request - code [385]"])
    max_months_gate -->|"Sim"| lookback_gate{"start_period >= mês atual UTC - 2 anos?"}

    lookback_gate -->|"Não"| end_386(["Fim: 400 Bad Request - code [386]"])
    lookback_gate -->|"Sim"| auth_db[("Consulta AuthReplica: usuário ativo (StatusId = 1)")]
    auth_db --> user_gate{"Usuário ativo encontrado?"}

    user_gate -->|"Não"| end_387(["Fim: 404 Not Found - code [387] (sem consultar CoreReplica)"])
    user_gate -->|"Sim"| core_q1[("Query 1 CoreReplica (Dapper): SUM(pt.amount) com sinal original por YYYY-MM e categoria")]
    core_q1 --> q1_rows_gate{"Query 1 retornou linhas?"}

    q1_rows_gate -->|"Não"| end_empty_q1(["Fim: 200 OK - records: 0, items: [], code [388]"])
    q1_rows_gate -->|"Sim"| subcat_gate{"Existe linha com GoalId == null e ParentCategory != null?"}

    subcat_gate -->|"Sim"| core_q2[("Query 2 CoreReplica (Sob Demanda): carrega hierarquia de categorias do usuário em Dictionary")]
    subcat_gate -->|"Não"| resolve_goals["ResolveActiveGoal em memória (HashSet contra ciclos, descarta metas inativas)"]
    core_q2 --> resolve_goals

    resolve_goals --> active_goals_gate{"Ao menos 1 meta ativa resolvida?"}
    active_goals_gate -->|"Não"| end_empty_goals(["Fim: 200 OK - records: 0, items: [], code [388]"])
    active_goals_gate -->|"Sim"| paginate_goals["Agrupa por GoalId, ordena GoalName ASC / GoalId ASC e aplica Skip/Take"]
    paginate_goals --> page_gate{"Página solicitada possui metas?"}

    page_gate -->|"Não (página além da última)"| end_oob(["Fim: 200 OK - records: totalGoals, items: [], code [388]"])
    page_gate -->|"Sim"| build_resp["Monta GetPaymentSummaryGoalsResponse com chaves dinâmicas YYYY-MM DESC (JsonExtensionData) e categorias ASC"]
    build_resp --> end_ok(["Fim: 200 OK - ResponsePaginationBase + code [388]"])
```

---

## ⚙️ 5. Configuração de Inicialização e Pipeline (`Startup.cs`)

| Etapa | Registro / Middleware | Finalidade |
| :--- | :--- | :--- |
| **Validação Global** | `ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop` | Interrompe a cascata de validações por propriedade no primeiro erro do FluentValidation. |
| **CORS** | `services.AddCors(...)` + `app.UseCors()` | Política padrão permitindo origens, cabeçalhos e métodos HTTP em ambiente local. |
| **Controllers e ModelState** | `InvalidModelStateResponseFactory = ApiResponsePipelineExtensions.BuildInvalidModelStateResult` | Padroniza falhas de *model binding* em `ResponseApiError` com código `356`. |
| **Swagger / OpenAPI v1** | `ConfigureSwagger(services)` + `UseSwagger()` / `UseSwaggerUI()` em `Development` | Publica a especificação `"NievoEasyFin Analytics API"` (`v1`), XML docs e autenticação `Bearer` JWT. |
| **Autenticação JWT** | `AddJwtBearer(...)` + `CreateStandardizedJwtBearerEvents()` | Valida emissor, audiência, assinatura e tempo de vida (skew de 5 minutos), padronizando `401` (`358`) e `403` (`359`). |
| **Bancos Somente-Réplica** | `services.AddDbContext<AuthReplica>()` e `services.AddDbContext<CoreReplica>()` | Garante isolamento estrito de leitura nas réplicas PostgreSQL (nunca registra `AuthOrigin` nem `CoreOrigin`). |
| **Injeção de Dependências** | `Singleton`: `JsonWebTokenConfiguration`; `Scoped`: `JsonWebTokenService`, `AnalyticsUserModel`, `AnalyticsTransactionModel`, `IAnalyticsHealthCheckService -> AnalyticsHealthCheckService`, `IAnalyticsPaymentService -> AnalyticsPaymentService` | Compartilha configuração JWT em `Singleton` e mantém modelos de réplica e serviços isolados por requisição (`Scoped`) com baixo acoplamento via interface. |
| **Exceções Globais** | `app.UseGlobalExceptionMiddleware()` | Captura exceções não tratadas e retorna `500 Internal Server Error` com `ResponseApiError` (`360`). |

---

## 🧪 6. Testes Automatizados e Arquivos Relacionados

### Arquivos de Implementação
- `backend/NievoEasyFin.Analytics/analytics.csproj`
- `backend/NievoEasyFin.Analytics/Program.cs`
- `backend/NievoEasyFin.Analytics/Startup.cs`
- `backend/NievoEasyFin.Analytics/Controllers/Admin/v1/HealthCheckController.cs`
- `backend/NievoEasyFin.Analytics/Controllers/Public/v1/PaymentController.cs`
- `backend/NievoEasyFin.Analytics/Properties/launchSettings.json`
- `backend/NievoEasyFin.Analytics/analytics.http`
- `backend/NievoEasyFin.Application/Data/Views/PaymentSummaryBalancePeriodView.cs`
- `backend/NievoEasyFin.Application/Data/Views/PaymentSummaryGoalsTransactionView.cs`
- `backend/NievoEasyFin.Application/Data/Views/AnalyticsCategoryGoalHierarchyView.cs`
- `backend/NievoEasyFin.Application/Models/AnalyticsUserModel.cs`
- `backend/NievoEasyFin.Application/Models/AnalyticsTransactionModel.cs`
- `backend/NievoEasyFin.Application/Interfaces/Request/GetPaymentSummaryBalanceRequest.cs`
- `backend/NievoEasyFin.Application/Interfaces/Request/GetPaymentSummaryGoalsRequest.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/GetAnalyticsHealthCheckResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/PaymentSummaryBalanceDetailItemResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/GetPaymentSummaryBalanceResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/PaymentSummaryGoalsCategoryItemResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/PaymentSummaryGoalsDetailItemResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/GetPaymentSummaryGoalsResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Services/IAnalyticsHealthCheckService.cs`
- `backend/NievoEasyFin.Application/Interfaces/Services/IAnalyticsPaymentService.cs`
- `backend/NievoEasyFin.Application/Interfaces/Validator/GetPaymentSummaryBalanceValidatorAsync.cs`
- `backend/NievoEasyFin.Application/Interfaces/Validator/GetPaymentSummaryGoalsValidatorAsync.cs`
- `backend/NievoEasyFin.Application/Services/Base/AnalyticsHealthCheckService.cs`
- `backend/NievoEasyFin.Application/Services/Base/AnalyticsPaymentService.cs`
- `backend/NievoEasyFin.Application/Interfaces/Enum/EnumErrosApi.cs` (`#region AnalyticsHealthCheck` — `361`; `#region AnalyticsPaymentSummaryBalance` — `362..372`; `#region AnalyticsPaymentSummaryGoals` — `373..388`)

### Suíte de Testes (`NievoEasyFin.Tests` — 482/482 testes passando, 65 testes Analytics)
- `backend/NievoEasyFin.Tests/API/Analytics/Admin/HealthCheckControllerAnalyticsTest.cs`: 5 testes xUnit validando delegação do controller, metadados de rota/`[AllowAnonymous]`/`[HttpGet]`/`[ProducesResponseType]`, contrato `ResponseApiSucess` + `GetAnalyticsHealthCheckResponse` (`code: [361]`), descrição do enum e registro de DI em `Startup.ConfigureServices`.
- `backend/NievoEasyFin.Tests/API/Analytics/Public/AnalyticsServiceTestBase.cs`: Base de testes com fixtures em memória/réplica para `AnalyticsPaymentService` (incluindo suporte a metas, categorias hierárquicas e função auxiliar SQLite `TO_CHAR` para `YYYY-MM-DD` e `YYYY-MM`).
- `backend/NievoEasyFin.Tests/API/Analytics/Public/PaymentControllerPublicTest.cs`: 11 testes xUnit validando metadados de rota (`api/public/v1/payment` + `summary-balance` e `summary-goals`), `[Authorize]`, extração da claim `email`, allowlist case-insensitive e captura de query parameters extras, delegação para `IAnalyticsPaymentService` e registro somente-réplica (`AuthReplica` e `CoreReplica`, sem `AuthOrigin`/`CoreOrigin`) no `Startup`.
- `backend/NievoEasyFin.Tests/API/Analytics/Public/GetPaymentSummaryBalanceAsyncTest.cs`: 20 testes xUnit (`10 BadRequest`, `3 NotFound`, `7 Success`) cobrindo todos os cenários de erro (`362..371`), sucesso vazio (`records: 0`, `items: []`, `code: [372]`), agregação diária (`YYYY-MM-DD`), múltiplos lançamentos no mesmo dia, dias distintos no mesmo mês em ordem decrescente (`Period DESC`), precisão `decimal`, exclusão de `CANCELADO`/`ESTORNADO`, janela exata de 1 ano/ano bissexto e paginação sobre dias distintos.
- `backend/NievoEasyFin.Tests/API/Analytics/Public/GetPaymentSummaryGoalsAsyncTest.cs`: 26 testes xUnit (`15 BadRequest`, `2 NotFound`, `9 Success`) cobrindo todos os cenários de erro (`373..387`), sucesso vazio, categorias raiz com soma assinada sem disparar Query 2, subcategorias de 1 e múltiplos níveis resolvidas em memória via Query 2 sem transações na categoria raiz, proteção contra ciclos em `parent_category`, exclusão de metas inativas, serialização dinâmica `[JsonExtensionData]` em `YYYY-MM` DESC com múltiplas categorias ordenadas, filtros padrão e explícitos de `transaction_status_id`/`transaction_situation_id`, fronteiras exatas de 12 meses e 2 anos de lookback, e paginação determinística por metas ativas (incluindo página além da última).
- `backend/NievoEasyFin.Tests/Build/Request/GetPaymentSummaryBalanceRequestBuilder.cs` e `backend/NievoEasyFin.Tests/Build/Request/GetPaymentSummaryGoalsRequestBuilder.cs`: Builders de requisições de teste para os endpoints de pagamento do Analytics.
- `backend/NievoEasyFin.Tests/API/ResponseEnvelopeAndPipelineTest.cs`: Valida estabilidade numérica de `EnumErrosApi` (`0..372`) e adição dos códigos `373..388` (`#region AnalyticsPaymentSummaryGoals`).
- `backend/NievoEasyFin.Tests/API/AllEndpointsEnumCodeContractTest.cs`: Valida o contrato exato de código de sucesso e erros em todos os 52 endpoints (incluindo os 3 testes contratuais de Analytics: `Analytics_HealthCheck` `361`, `Analytics_GetPaymentSummaryBalanceAsync` `372` e `Analytics_GetPaymentSummaryGoalsAsync` `388`).
