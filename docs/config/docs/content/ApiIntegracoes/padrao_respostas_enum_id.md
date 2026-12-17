# Envelopes de Resposta e Pipeline Global (`EnumErrosApi`)

## 1. Visão Geral

Todos os **52 endpoints** dos serviços **Auth** (`NievoEasyFin.Auth`), **Core** (`NievoEasyFin.Core`) e **Analytics** (`NievoEasyFin.Analytics`) — incluindo rotas públicas, privadas e administrativas (`HealthCheckController`) — bem como falhas globais de *model binding*, autenticação/autorização JWT e exceções não tratadas retornam envelopes JSON padronizados contendo um array não vazio `code` com identificadores numéricos estáveis definidos em `EnumErrosApi`.

Essa padronização garante rastreabilidade determinística de sucesso e falha para o frontend, integrações externas e observabilidade, sem quebrar os **326 códigos pré-existentes (`0..325`)**, preservados em suas posições originais, com **63 novos códigos (`326..388`)** adicionados exclusivamente ao final do enumerador.

---

## 2. Contratos de Envelope JSON

### 2.1 Sucesso (`ResponseApiSucess`)

Serializado a partir de `NievoEasyFin.Application.Interfaces.Response.ResponseApiSucess`:

```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
  },
  "code": [326]
}
```

| Campo JSON | Tipo C# | Descrição |
| :--- | :--- | :--- |
| `success` | `bool` | Sempre `true` em respostas de sucesso (`200 OK`, `201 Created`). |
| `data` | `object?` | Payload retornado pelo endpoint (objeto de resposta, mensagem descritiva ou `ResponsePaginationBase<T>`). |
| `code` | `List<int>` | Lista ordenada de identificadores numéricos de `EnumErrosApi` associados ao sucesso da operação. |

### 2.2 Erro (`ResponseApiError`)

Serializado a partir de `NievoEasyFin.Application.Interfaces.Response.ResponseApiError`:

```json
{
  "error": true,
  "messages": [
    "Email must not be empty",
    "Password must not be empty"
  ],
  "errors": 2,
  "code": [26, 27]
}
```

| Campo JSON | Tipo C# | Descrição |
| :--- | :--- | :--- |
| `error` | `bool` | Sempre `true` em respostas de erro (`400`, `401`, `403`, `404`, `500`). |
| `messages` | `List<string>` | Mensagens legíveis de erro, estritamente alinhadas na mesma ordem de `code`. |
| `errors` | `int` | Contagem total de erros (`Messages.Count`). |
| `code` | `List<int>` | Identificadores numéricos de `EnumErrosApi` alinhados 1:1 por índice com `messages`. |

Exemplo de resposta genérica **HTTP 500** emitida pelo `GlobalExceptionMiddleware` em exceções não tratadas:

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

### 2.3 Paginação (`ResponsePaginationBase<T>`)

Todas as listagens paginadas retornam `ResponsePaginationBase<T>` dentro da propriedade `data` de `ResponseApiSucess`, acompanhadas do respectivo código `*_200_SUCCESS` em `code`:

```json
{
  "success": true,
  "data": {
    "page": 1,
    "page_size": 10,
    "records": 42,
    "items": [
      { "id": 1, "name": "Itaú" },
      { "id": 2, "name": "Nubank" }
    ]
  },
  "code": [329]
}
```

---

## 3. Arquitetura de Classes dos Envelopes e Pipeline Global

```mermaid
classDiagram
    direction TB

    class ResponseApiSucess {
        <<dto>>
        +bool Success
        +object? Data
        +List~int~ Code
        +ResponseApiSucess()
        +ResponseApiSucess(data: object?)
        +ResponseApiSucess(data: object?, code: EnumErrosApi)
        +ResponseApiSucess(data: object?, codes: IEnumerable~EnumErrosApi~)
        +ResponseApiSucess(data: object?, codes: IEnumerable~int~)
    }

    class ResponseApiError {
        <<dto>>
        +bool Error
        +List~string~ Messages
        +int Errors
        +List~int~ Code
        +ResponseApiError()
        +ResponseApiError(errors: List~string~)
        +ResponseApiError(errors: List~string~, codes: List~int~)
        +ResponseApiError(errors: List~string~, code: EnumErrosApi)
        +ResponseApiError(enumError: EnumErrosApi)
        +ResponseApiError(enumErrors: IEnumerable~EnumErrosApi~)
        +ResponseApiError(validationFailures: IEnumerable~ValidationFailure~)
        -ResolveValidationErrorCode(errorCode: string?) int
    }

    class ResponsePaginationBase~T~ {
        <<dto>>
        +int Page
        +int PageSize
        +int Records
        +List~T~ Items
        +ResponsePaginationBase(page: int, pageSize: int, records: int, view: List~T~)
    }

    class GlobalExceptionMiddleware {
        <<middleware>>
        -RequestDelegate _next
        -ILogger~GlobalExceptionMiddleware~ _logger
        +GlobalExceptionMiddleware(next: RequestDelegate, logger: ILogger~GlobalExceptionMiddleware~)
        +InvokeAsync(context: HttpContext) Task
    }

    class ApiResponsePipelineExtensions {
        <<service>>
        +BuildInvalidModelStateResult(context: ActionContext) IActionResult
        +CreateStandardizedJwtBearerEvents() JwtBearerEvents
        +UseGlobalExceptionMiddleware(app: IApplicationBuilder) IApplicationBuilder
        +UseStandardizedApiExceptionHandler(app: IApplicationBuilder) IApplicationBuilder
        +WriteInternalServerErrorAsync(context: HttpContext) Task
    }

    class EnumErrosApi {
        <<enumeration>>
        +POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS = 326
        +POSTLOGINUSERSSOASYNC_AUTHSERVICE_200_SUCCESS = 327
        +GETACCEPTTERMSASYNC_AUTHSERVICE_200_SUCCESS = 328
        +GETBANKSASYNC_CORESERVICE_200_SUCCESS = 329
        +GETUSERDETAILSASYNC_CORESERVICE_200_SUCCESS = 337
        +GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_200_SUCCESS = 342
        +HEALTHCHECK_AUTHSERVICE_200_ALIVE = 343
        +HEALTHCHECK_CORESERVICE_200_ALIVE = 351
        +API_400_INVALID_REQUEST_MODEL = 356
        +API_400_VALIDATION_ERROR = 357
        +API_401_UNAUTHORIZED = 358
        +API_403_FORBIDDEN = 359
        +API_500_INTERNAL_SERVER_ERROR = 360
        +HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE = 361
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL = 362
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND = 371
        +GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS = 372
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL = 373
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND = 387
        +GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS = 388
    }

    class AuthStartup {
        <<configuration>>
        +ConfigureServices(services: IServiceCollection) void
        +Configure(app: WebApplication, env: IWebHostEnvironment) void
    }

    class CoreStartup {
        <<configuration>>
        +ConfigureServices(services: IServiceCollection) void
        +Configure(app: WebApplication, env: IWebHostEnvironment) void
    }

    class AnalyticsStartup {
        <<configuration>>
        +ConfigureServices(services: IServiceCollection) void
        +Configure(app: WebApplication, env: IWebHostEnvironment) void
    }

    class FluentValidationValidators {
        <<validator>>
        +ValidateAsync(request: object) Task~ValidationResult~
    }

    AuthStartup ..> ApiResponsePipelineExtensions : registers pipeline hooks
    CoreStartup ..> ApiResponsePipelineExtensions : registers pipeline hooks
    AnalyticsStartup ..> ApiResponsePipelineExtensions : registers pipeline hooks
    ApiResponsePipelineExtensions ..> GlobalExceptionMiddleware : registers via UseGlobalExceptionMiddleware
    GlobalExceptionMiddleware ..> ApiResponsePipelineExtensions : calls WriteInternalServerErrorAsync
    ApiResponsePipelineExtensions ..> ResponseApiError : constructs standardized error
    ApiResponsePipelineExtensions ..> EnumErrosApi : maps 356 358 359 360
    ResponseApiSucess ..> EnumErrosApi : stores numeric code list
    ResponseApiSucess o-- ResponsePaginationBase~T~ : wraps paginated data
    ResponseApiError ..> EnumErrosApi : resolves codes and fallback 357
    ResponseApiError ..> FluentValidationValidators : consumes ValidationFailure list
```

---

## 4. Fluxo de Sequência do Pipeline HTTP Global

O diagrama abaixo detalha o ciclo de vida completo de uma requisição HTTP nos microsserviços Auth, Core e Analytics, desde a entrada no middleware de exceções até o retorno final com `EnumErrosApi`:

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend / Integrador)
    box ASP.NET Core HTTP Pipeline
        participant ExMw as GlobalExceptionMiddleware
        participant JwtMw as JwtBearer Middleware
        participant ModelBind as InvalidModelStateResponseFactory
    end
    box Application Layer
        participant Controller as API Controller
        participant Service as Application Service
        participant Validator as FluentValidation Validator
    end

    Client ->>+ ExMw: HTTP Request (Headers + Query / Body)
    ExMw ->>+ JwtMw: next(context)

    alt Token Ausente, Expirado ou Inválido em Rota Protegida
        JwtMw -->> Client: 401 Unauthorized (ResponseApiError code [358])
    else Token Válido Sem Permissão (Forbid)
        JwtMw -->> Client: 403 Forbidden (ResponseApiError code [359])
    else Autorizado ou Rota AllowAnonymous
        JwtMw ->>+ ModelBind: Model Binding (JSON / Query / Route)

        alt Erro de ModelState ou Desserialização
            ModelBind -->> Client: 400 Bad Request (ResponseApiError code [356])
        else ModelState Válido
            ModelBind ->>+ Controller: Invoca Action
            Controller ->>+ Service: Executa operação de domínio
            Service ->>+ Validator: ValidateAsync(request)
            Validator -->>- Service: ValidationResult

            alt Falha de Validação FluentValidation
                Service ->> Service: new ResponseApiError(validationResult.Errors)
                Service -->> Controller: 400 Bad Request (codes alinhados ou fallback 357)
                Controller -->> Client: 400 Bad Request (ResponseApiError)
            else Regra de Negócio Rejeitada (400 / 404)
                Service ->> Service: new ResponseApiError(enumError ou enumErrors)
                Service -->> Controller: 400 / 404 (ResponseApiError com code)
                Controller -->> Client: 400 / 404 (ResponseApiError)
            else Exceção Não Tratada no Processamento
                Service -->> ExMw: Exception propagada
                alt Cancelamento pelo Cliente (RequestAborted)
                    ExMw ->> ExMw: LogInformation (sem resposta 500)
                else Response.HasStarted == true
                    ExMw ->> ExMw: LogError + LogWarning (não sobrescreve resposta)
                else Resposta Ainda Não Iniciada
                    ExMw ->> ExMw: LogError + Response.Clear()
                    ExMw -->> Client: 500 Internal Server Error (ResponseApiError code [360])
                end
            else Operação Concluída com Sucesso
                Service ->> Service: new ResponseApiSucess(data, enumSuccessCode)
                Service -->> Controller: 200 OK ou 201 Created
                Controller -->> Client: 200 / 201 (ResponseApiSucess com code)
            end
            deactivate Service
            deactivate Controller
        end
        deactivate ModelBind
    end
    deactivate JwtMw
    deactivate ExMw
```

---

## 5. Árvore de Decisão: Resolução de Envelope e `EnumErrosApi`

O fluxo de decisão a seguir ilustra todas as decisões determinísticas do pipeline HTTP e da resolução `ResponseApiError.ResolveValidationErrorCode(string? errorCode)`:

```mermaid
flowchart TD
    start_req(["Início: Requisição HTTP recebida (Auth, Core ou Analytics)"]) --> check_auth{"Rota exige autenticação e JWT falhou?"}

    check_auth -->|"Falha de autenticação (OnChallenge)"| end_401(["Fim: HTTP 401 - ResponseApiError code [358]"])
    check_auth -->|"Acesso negado (OnForbidden)"| end_403(["Fim: HTTP 403 - ResponseApiError code [359]"])
    check_auth -->|"Autorizado ou AllowAnonymous"| check_model{"ASP.NET Core ModelState válido?"}

    check_model -->|"Não"| check_ms_msgs{"ModelState possui mensagens não vazias?"}
    check_ms_msgs -->|"Sim"| build_ms_msgs["Associa código 356 para cada mensagem extraída"]
    check_ms_msgs -->|"Não"| build_ms_default["Usa descrição padrão de API_400_INVALID_REQUEST_MODEL (356)"]
    build_ms_msgs --> end_400_ms(["Fim: HTTP 400 - ResponseApiError code [356, ...]"])
    build_ms_default --> end_400_ms

    check_model -->|"Sim"| run_action["Executa Controller e Service"]
    run_action --> check_ex{"Ocorreu exceção não tratada?"}
    check_ex -->|"Sim"| check_abort{"OperationCanceledException e RequestAborted?"}
    check_abort -->|"Sim"| end_aborted(["Fim: LogInformation - requisição cancelada pelo cliente"])
    check_abort -->|"Não"| log_ex["GlobalExceptionMiddleware registra LogError server-side"]
    log_ex --> check_started{"Response.HasStarted == true?"}
    check_started -->|"Sim"| end_started(["Fim: LogWarning - resposta já iniciada, não sobrescreve"])
    check_started -->|"Não"| end_500(["Fim: Response.Clear() -> HTTP 500 - ResponseApiError code [360]"])

    check_ex -->|"Não"| run_val["Executa FluentValidation (42 validadores)"]
    run_val --> is_val_ok{"ValidationResult.IsValid == true?"}

    is_val_ok -->|"Não"| resolve_loop["Para cada ValidationFailure: ResolveValidationErrorCode(errorCode)"]
    resolve_loop --> is_empty_code{"errorCode é nulo ou vazio?"}
    is_empty_code -->|"Sim"| map_fallback["Resolve fallback API_400_VALIDATION_ERROR (357)"]
    is_empty_code -->|"Não"| is_numeric{"int.TryParse ok e Enum.IsDefined(EnumErrosApi)?"}
    is_numeric -->|"Sim"| map_numeric["Usa identificador numérico exato de EnumErrosApi"]
    is_numeric -->|"Não"| is_enum_name{"Enum.TryParse por nome exato de EnumErrosApi?"}
    is_enum_name -->|"Sim"| map_name["Converte membro nomeado para int"]
    is_enum_name -->|"Não"| map_fallback
    map_numeric --> end_400_val(["Fim: HTTP 400 - ResponseApiError (messages e code alinhados 1:1)"])
    map_name --> end_400_val
    map_fallback --> end_400_val

    is_val_ok -->|"Sim"| run_biz["Executa regras de negócio e persistência"]
    run_biz --> biz_outcome{"Resultado da regra de negócio"}
    biz_outcome -->|"Erro de domínio ou ausência (400 / 404)"| end_biz_err(["Fim: HTTP 400/404 - ResponseApiError com 1 ou N códigos de EnumErrosApi"])
    biz_outcome -->|"Sucesso (200 / 201)"| end_success(["Fim: HTTP 200/201 - ResponseApiSucess com data e code [enumId]"])
```

---

## 6. Catálogo dos Novos Códigos `EnumErrosApi` (`326..388`)

Os códigos pré-existentes (`0..325`) foram mantidos inalterados para preservar compatibilidade binária e contratual. Abaixo estão os **63 novos códigos** adicionados ao final de `EnumErrosApi`:

### 6.1 `#region EndpointSuccessCodes` (`326..342`)

| ID | Membro `EnumErrosApi` | Endpoint / Serviço |
| :---: | :--- | :--- |
| `326` | `POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS` | `POST /api/public/v1/Authenticator/singin` (Auth) |
| `327` | `POSTLOGINUSERSSOASYNC_AUTHSERVICE_200_SUCCESS` | `POST /api/public/v1/Authenticator/singin-sso` (Auth) |
| `328` | `GETACCEPTTERMSASYNC_AUTHSERVICE_200_SUCCESS` | `GET /api/public/v1/Authenticator/accept-terms:singup` (Auth) |
| `329` | `GETBANKSASYNC_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/Bank` (Core) |
| `330` | `GETBANKCARDASYNC_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/Bank/card` (Core) |
| `331` | `GETCARDTYPEASYNC_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/Card/type` (Core) |
| `332` | `GETCARDFLAGASYNC_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/Card/flag` (Core) |
| `333` | `GETUSERBANKSASYNC_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/User/banks` (Core) |
| `334` | `GETUSERCARDASYNC_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/User/bank-card` (Core) |
| `335` | `GETUSERGOALASYNC_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/User/goal` (Core) |
| `336` | `GETUSERCATEGORYASYNC_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/User/category` (Core) |
| `337` | `GETUSERDETAILSASYNC_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/User/details` (Core) |
| `338` | `GETPAYMENTTRANSACTIONSTATUS_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/Payment/status` (Core) |
| `339` | `GETPAYMENTTRANSACTIONTYPE_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/Payment/type` (Core) |
| `340` | `GETPAYMENTSCHEDULER_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/Payment/scheduler` (Core) |
| `341` | `GETPAYMENTTRANSACTION_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/Payment` (Core) |
| `342` | `GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_200_SUCCESS` | `GET /api/public/v1/Payment/situation` (Core) |

### 6.2 `#region HealthCheck` (`343..355`)

| ID | Membro `EnumErrosApi` | HTTP | Endpoint / Serviço |
| :---: | :--- | :---: | :--- |
| `343` | `HEALTHCHECK_AUTHSERVICE_200_ALIVE` | `200` | `GET /api/admin/v1/HealthCheck` (Auth) |
| `344` | `HEALTHCHECK_AUTHSERVICE_200_PGSQL_MAIN_NODE_OK` | `200` | `GET /api/admin/v1/HealthCheck/pgsql:main-node` (Auth) |
| `345` | `HEALTHCHECK_AUTHSERVICE_400_PGSQL_MAIN_NODE_UNAVAILABLE` | `400` | `GET /api/admin/v1/HealthCheck/pgsql:main-node` (Auth) |
| `346` | `HEALTHCHECK_AUTHSERVICE_200_PGSQL_REPLICA_NODE_OK` | `200` | `GET /api/admin/v1/HealthCheck/pgsql:replica-node` (Auth) |
| `347` | `HEALTHCHECK_AUTHSERVICE_400_PGSQL_REPLICA_NODE_UNAVAILABLE` | `400` | `GET /api/admin/v1/HealthCheck/pgsql:replica-node` (Auth) |
| `348` | `HEALTHCHECK_AUTHSERVICE_200_CACHE_MAIN_NODE_OK` | `200` | `GET /api/admin/v1/HealthCheck/cache:main-node` (Auth) |
| `349` | `HEALTHCHECK_AUTHSERVICE_400_CACHE_MAIN_NODE_UNAVAILABLE` | `400` | `GET /api/admin/v1/HealthCheck/cache:main-node` (Auth) |
| `350` | `HEALTHCHECK_AUTHSERVICE_200_SMTP_SENT` | `200` | `POST /api/admin/v1/HealthCheck/smtp` (Auth) |
| `351` | `HEALTHCHECK_CORESERVICE_200_ALIVE` | `200` | `GET /api/admin/v1/HealthCheck` (Core) |
| `352` | `HEALTHCHECK_CORESERVICE_200_PGSQL_MAIN_NODE_OK` | `200` | `GET /api/admin/v1/HealthCheck/pgsql:main-node` (Core) |
| `353` | `HEALTHCHECK_CORESERVICE_400_PGSQL_MAIN_NODE_UNAVAILABLE` | `400` | `GET /api/admin/v1/HealthCheck/pgsql:main-node` (Core) |
| `354` | `HEALTHCHECK_CORESERVICE_200_PGSQL_REPLICA_NODE_OK` | `200` | `GET /api/admin/v1/HealthCheck/pgsql:replica-node` (Core) |
| `355` | `HEALTHCHECK_CORESERVICE_400_PGSQL_REPLICA_NODE_UNAVAILABLE` | `400` | `GET /api/admin/v1/HealthCheck/pgsql:replica-node` (Core) |

### 6.3 `#region GlobalApiPipeline` (`356..360`)

| ID | Membro `EnumErrosApi` | HTTP | Origem no Pipeline |
| :---: | :--- | :---: | :--- |
| `356` | `API_400_INVALID_REQUEST_MODEL` | `400` | `ApiResponsePipelineExtensions.BuildInvalidModelStateResult` (`InvalidModelStateResponseFactory`) |
| `357` | `API_400_VALIDATION_ERROR` | `400` | Fallback seguro em `ResponseApiError.ResolveValidationErrorCode` quando a falha não possui código mapeado |
| `358` | `API_401_UNAUTHORIZED` | `401` | `ApiResponsePipelineExtensions.CreateStandardizedJwtBearerEvents` (`OnChallenge`) |
| `359` | `API_403_FORBIDDEN` | `403` | `ApiResponsePipelineExtensions.CreateStandardizedJwtBearerEvents` (`OnForbidden`) |
| `360` | `API_500_INTERNAL_SERVER_ERROR` | `500` | `GlobalExceptionMiddleware` (`ApiResponsePipelineExtensions.UseGlobalExceptionMiddleware` / `WriteInternalServerErrorAsync`) |

### 6.4 `#region AnalyticsHealthCheck` (`361`)

| ID | Membro `EnumErrosApi` | HTTP | Endpoint / Serviço |
| :---: | :--- | :---: | :--- |
| `361` | `HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE` | `200` | `GET /api/admin/v1/HealthCheck` (Analytics — `[Description("Analytics service is alive.")]`) |

### 6.5 `#region AnalyticsPaymentSummaryBalance` (`362..372`)

| ID | Membro `EnumErrosApi` | HTTP | Endpoint / Serviço |
| :---: | :--- | :---: | :--- |
| `362` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL` | `400` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"User email from token cannot be empty."`) |
| `363` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL` | `400` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"User email from token is invalid."`) |
| `364` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE` | `400` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"Page must be greater than 0."`) |
| `365` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE` | `400` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"Page size must be between 1 and 50."`) |
| `366` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_FROM_DATE` | `400` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"Start date (from_date) is required."`) |
| `367` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_TO_DATE` | `400` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"End date (to_date) is required."`) |
| `368` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_DATE_RANGE` | `400` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"Start date (from_date) cannot be greater than end date (to_date)."`) |
| `369` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_RANGE` | `400` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"Date range cannot exceed 1 year."`) |
| `370` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER` | `400` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"Only page, page_size, from_date, and to_date query parameters are allowed."`) |
| `371` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND` | `404` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"Active user not found for the provided token email."`) |
| `372` | `GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS` | `200` | `GET /api/public/v1/payment/summary-balance` (Analytics — `"Payment summary balance retrieved successfully."`) |

### 6.6 `#region AnalyticsPaymentSummaryGoals` (`373..388`)

| ID | Membro `EnumErrosApi` | HTTP | Endpoint / Serviço |
| :---: | :--- | :---: | :--- |
| `373` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"User email from token cannot be empty."`) |
| `374` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"User email from token is invalid."`) |
| `375` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Page must be greater than 0."`) |
| `376` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Page size must be between 1 and 50."`) |
| `377` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_STATUS_ID` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Transaction status identifier is invalid."`) |
| `378` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_SITUATION_ID` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Transaction situation identifier is invalid."`) |
| `379` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_START_PERIOD` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Start period (start_period) is required."`) |
| `380` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Start period (start_period) must be in YYYY-MM format."`) |
| `381` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_END_PERIOD` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"End period (end_period) is required."`) |
| `382` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_END_PERIOD_FORMAT` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"End period (end_period) must be in YYYY-MM format."`) |
| `383` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Only page, page_size, transaction_status_id, transaction_situation_id, start_period, and end_period query parameters are allowed."`) |
| `384` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PERIOD_RANGE` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Start period (start_period) cannot be greater than end period (end_period)."`) |
| `385` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_MONTHS` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Requested period cannot exceed 12 grouped months."`) |
| `386` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_LOOKBACK` | `400` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Start period (start_period) cannot be older than 2 years from the current month."`) |
| `387` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND` | `404` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Active user not found for the provided token email."`) |
| `388` | `GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS` | `200` | `GET /api/public/v1/payment/summary-goals` (Analytics — `"Payment summary goals retrieved successfully."`) |

---

## 7. Arquivos de Implementação Relacionados

- `backend/NievoEasyFin.Application/Middlewares/GlobalExceptionMiddleware.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/ResponseApiSucess.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/ResponseApiError.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/ResponsePaginationBase.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/GetAnalyticsHealthCheckResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/GetPaymentSummaryBalanceResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/PaymentSummaryBalanceDetailItemResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/GetPaymentSummaryGoalsResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/PaymentSummaryGoalsDetailItemResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/PaymentSummaryGoalsCategoryItemResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Request/GetPaymentSummaryBalanceRequest.cs`
- `backend/NievoEasyFin.Application/Interfaces/Request/GetPaymentSummaryGoalsRequest.cs`
- `backend/NievoEasyFin.Application/Interfaces/Validator/GetPaymentSummaryBalanceValidatorAsync.cs`
- `backend/NievoEasyFin.Application/Interfaces/Validator/GetPaymentSummaryGoalsValidatorAsync.cs`
- `backend/NievoEasyFin.Application/Interfaces/Services/IAnalyticsHealthCheckService.cs`
- `backend/NievoEasyFin.Application/Interfaces/Services/IAnalyticsPaymentService.cs`
- `backend/NievoEasyFin.Application/Services/Base/AnalyticsHealthCheckService.cs`
- `backend/NievoEasyFin.Application/Services/Base/AnalyticsPaymentService.cs`
- `backend/NievoEasyFin.Application/Models/AnalyticsUserModel.cs` e `backend/NievoEasyFin.Application/Models/AnalyticsTransactionModel.cs`
- `backend/NievoEasyFin.Application/Data/Views/PaymentSummaryBalancePeriodView.cs`, `backend/NievoEasyFin.Application/Data/Views/PaymentSummaryGoalsTransactionView.cs` e `backend/NievoEasyFin.Application/Data/Views/AnalyticsCategoryGoalHierarchyView.cs`
- `backend/NievoEasyFin.Application/Interfaces/Enum/EnumErrosApi.cs`
- `backend/NievoEasyFin.Application/Extensions/ApiResponsePipelineExtensions.cs`
- `backend/NievoEasyFin.Auth/Startup.cs`, `backend/NievoEasyFin.Core/Startup.cs` e `backend/NievoEasyFin.Analytics/Startup.cs`
- `backend/NievoEasyFin.Auth/Controllers/Admin/v1/HealthCheckController.cs`, `backend/NievoEasyFin.Core/Controllers/Admin/v1/HealthCheckController.cs`, `backend/NievoEasyFin.Analytics/Controllers/Admin/v1/HealthCheckController.cs` e `backend/NievoEasyFin.Analytics/Controllers/Public/v1/PaymentController.cs`
