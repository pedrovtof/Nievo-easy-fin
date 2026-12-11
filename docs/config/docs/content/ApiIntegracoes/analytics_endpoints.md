# Endpoints de Saúde e Analytics (Analytics Service)

O microsserviço `NievoEasyFin.Analytics` (`.NET 10` Web API, portas locais `http://localhost:5204` e `https://localhost:7282` em `Properties/launchSettings.json`, executado via `make dotnet-run-analytics` e alinhado a `DOCKER_NAME_ANALYTICS=analytics`) constitui o serviço backend `.NET` dedicado às operações analíticas e de monitoramento operacional do **Nievo EasyFin**.

Em conformidade com os princípios **SOLID** (*SRP* e *DIP*) e o padrão arquitetural da solução (`backend/NievoEasyFin.slnx`), o projeto referencia `NievoEasyFin.Application` (`application.csproj`) e organiza seus controladores por visibilidade e versão:
- **`HealthCheckController`** (`/api/admin/v1/HealthCheck`): Consome `IAnalyticsHealthCheckService` (implementado por `AnalyticsHealthCheckService`) para verificação administrativa de disponibilidade (*liveness*) do microsserviço Analytics.

> **Padronização de Envelopes e `EnumErrosApi`:** Todos os endpoints deste serviço retornam `ResponseApiSucess` (`{ "success": true, "data": ..., "code": [<enumId>] }`) ou `ResponseApiError` (`{ "error": true, "messages": [...], "errors": N, "code": [<enumId>, ...] }`). Em `NievoEasyFin.Analytics/Startup.cs`, o pipeline HTTP global registra FluentValidation (`CascadeMode.Stop`), CORS, Swagger v1 (`"NievoEasyFin Analytics API"` com documentação XML e definição de segurança `Bearer` JWT), `InvalidModelStateResponseFactory = ApiResponsePipelineExtensions.BuildInvalidModelStateResult` (`356`), autenticação JWT Bearer com `ApiResponsePipelineExtensions.CreateStandardizedJwtBearerEvents()` (`358`/`359`) e `app.UseGlobalExceptionMiddleware()` (`360`) (detalhes completos em [Envelopes de Resposta e Pipeline Global](padrao_respostas_enum_id.md)).

---

## 🏗️ 1. Arquitetura de Classes (`NievoEasyFin.Analytics`)

O diagrama abaixo representa a estrutura estática de inicialização (`Startup`), injeção de dependências, controlador administrativo, serviço de verificação de saúde, contrato de resposta e integração com o pipeline global de envelopes:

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
        +GetClaimValue(authorization: string, claimType: string) string?
    }

    class EnumErrosApi {
        <<enumeration>>
        +API_400_INVALID_REQUEST_MODEL = 356
        +API_400_VALIDATION_ERROR = 357
        +API_401_UNAUTHORIZED = 358
        +API_403_FORBIDDEN = 359
        +API_500_INTERNAL_SERVER_ERROR = 360
        +HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE = 361
    }

    IAnalyticsHealthCheckService <|.. AnalyticsHealthCheckService : implements
    HealthCheckController --> IAnalyticsHealthCheckService : injects
    AnalyticsHealthCheckService ..> GetAnalyticsHealthCheckResponse : creates
    AnalyticsHealthCheckService ..> ResponseApiSucess : wraps
    AnalyticsHealthCheckService ..> EnumErrosApi : returns 361
    Startup ..> IAnalyticsHealthCheckService : registers Scoped
    Startup ..> AnalyticsHealthCheckService : binds implementation
    Startup ..> JsonWebTokenConfiguration : registers Singleton
    Startup ..> JsonWebTokenService : registers Scoped
    Startup ..> ApiResponsePipelineExtensions : configures pipeline
    ApiResponsePipelineExtensions ..> GlobalExceptionMiddleware : registers
    ApiResponsePipelineExtensions ..> ResponseApiError : constructs errors
    ApiResponsePipelineExtensions ..> EnumErrosApi : maps 356 358 359 360
```

---

## 🛠️ 2. Endpoints Administrativos (`/api/admin/v1/HealthCheck`)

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

## ⚙️ 3. Configuração de Inicialização e Pipeline (`Startup.cs`)

| Etapa | Registro / Middleware | Finalidade |
| :--- | :--- | :--- |
| **Validação Global** | `ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop` | Interrompe a cascata de validações por propriedade no primeiro erro do FluentValidation. |
| **CORS** | `services.AddCors(...)` + `app.UseCors()` | Política padrão permitindo origens, cabeçalhos e métodos HTTP em ambiente local. |
| **Controllers e ModelState** | `InvalidModelStateResponseFactory = ApiResponsePipelineExtensions.BuildInvalidModelStateResult` | Padroniza falhas de *model binding* em `ResponseApiError` com código `356`. |
| **Swagger / OpenAPI v1** | `ConfigureSwagger(services)` + `UseSwagger()` / `UseSwaggerUI()` em `Development` | Publica a especificação `"NievoEasyFin Analytics API"` (`v1`), XML docs e autenticação `Bearer` JWT. |
| **Autenticação JWT** | `AddJwtBearer(...)` + `CreateStandardizedJwtBearerEvents()` | Valida emissor, audiência, assinatura e tempo de vida (skew de 5 minutos), padronizando `401` (`358`) e `403` (`359`). |
| **Injeção de Dependências** | `Singleton`: `JsonWebTokenConfiguration`; `Scoped`: `JsonWebTokenService`, `IAnalyticsHealthCheckService -> AnalyticsHealthCheckService` | Compartilha a configuração de JWT em instância única (`Singleton`) e garante isolamento de escopo por requisição (`Scoped`) com baixo acoplamento via interface. |
| **Exceções Globais** | `app.UseGlobalExceptionMiddleware()` | Captura exceções não tratadas e retorna `500 Internal Server Error` com `ResponseApiError` (`360`). |

---

## 🧪 4. Testes Automatizados e Arquivos Relacionados

### Arquivos de Implementação
- `backend/NievoEasyFin.Analytics/analytics.csproj`
- `backend/NievoEasyFin.Analytics/Program.cs`
- `backend/NievoEasyFin.Analytics/Startup.cs`
- `backend/NievoEasyFin.Analytics/Controllers/Admin/v1/HealthCheckController.cs`
- `backend/NievoEasyFin.Analytics/Properties/launchSettings.json`
- `backend/NievoEasyFin.Analytics/analytics.http`
- `backend/NievoEasyFin.Application/Interfaces/Services/IAnalyticsHealthCheckService.cs`
- `backend/NievoEasyFin.Application/Services/Base/AnalyticsHealthCheckService.cs`
- `backend/NievoEasyFin.Application/Interfaces/Response/GetAnalyticsHealthCheckResponse.cs`
- `backend/NievoEasyFin.Application/Interfaces/Enum/EnumErrosApi.cs` (`#region AnalyticsHealthCheck` — `361`)

### Suíte de Testes (`NievoEasyFin.Tests`)
- `backend/NievoEasyFin.Tests/API/Analytics/Admin/HealthCheckControllerAnalyticsTest.cs`: 5 testes xUnit validando delegação do controller, metadados de rota/`[AllowAnonymous]`/`[HttpGet]`/`[ProducesResponseType]`, contrato `ResponseApiSucess` + `GetAnalyticsHealthCheckResponse` (`code: [361]`), descrição do enum e registro de DI em `Startup.ConfigureServices`.
- `backend/NievoEasyFin.Tests/API/ResponseEnvelopeAndPipelineTest.cs`: Valida estabilidade numérica de `EnumErrosApi` (`0..360`) e adição do código `361` (`HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE`).
- `backend/NievoEasyFin.Tests/API/AllEndpointsEnumCodeContractTest.cs`: Valida o contrato exato de código de sucesso em `Analytics_HealthCheck_ReturnsExactSuccessEnumCode`.
