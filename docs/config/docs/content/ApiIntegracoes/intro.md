# APIs e Integrações

A comunicação entre os clientes (Frontend React/Vite, aplicativos móbiles ou integrações externas) e os microsserviços do **Nievo EasyFin** é inteiramente padronizada e centralizada pelo **Kong API Gateway**.

---

## 🌐 1. Base URLs e Roteamento

Todas as chamadas devem utilizar o endereço público do Kong Gateway (Porta `8000`). O Gateway intercepta os prefixos de URL e roteia internamente para os respectivos serviços:

```
https://api.nievo.com.br/
├── /api/auth/...   --> Roteado para Auth Service (Porta 8081)
├── /api/core/...   --> Roteado para Core Service (Porta 8082)
└── /api/data/...   --> Roteado para Data Service Python (Porta 8083)
```

> **Execução Local dos Serviços .NET (`launchSettings.json`):** `NievoEasyFin.Auth` (`http://localhost:5090`), `NievoEasyFin.Core` (`http://localhost:5203`) e `NievoEasyFin.Analytics` (`http://localhost:5204` / `https://localhost:7282`, via `make dotnet-run-analytics`).

---

## 📑 2. Convenções e Headers Obrigatórios

### 📥 Headers HTTP

Todas as requisições enviadas à API devem incluir os seguintes cabeçalhos conforme a natureza do endpoint:

| Header | Tipo | Obrigatório em | Descrição |
| :--- | :--- | :--- | :--- |
| `Content-Type` | `string` | POST / PUT / PATCH | Deve ser `application/json`. |
| `User-Agent` | `string` | Cadastro (`/singup`) | Identificação do navegador/cliente para auditoria de termos. |
| `Host` | `string` | Cadastro (`/singup`) | Endereço IP / Host de origem para auditoria de termos. |
| `Authorization`| `string` | Endpoints Privados | Token no formato `Bearer <token_jwt>`. |

---

## 📦 3. Envelopes de Resposta Padronizados

Para garantir previsibilidade e rastreabilidade determinística na integração do frontend e de clientes externos, **todos os 52 endpoints** (Auth, Core e Analytics, incluindo `HealthCheck`, `GET /api/public/v1/payment/summary-balance` e `GET /api/public/v1/payment/summary-goals`) e todas as respostas do pipeline HTTP retornam um envelope JSON consistente contendo o array numérico `code` mapeado para `EnumErrosApi` (`0..388`):

### 🟢 Resposta de Sucesso Padrão (`ResponseApiSucess`)

```json
{
  "success": true,
  "data": {
    "message": "Operação realizada com sucesso."
  },
  "code": [326]
}
```

### 🔴 Resposta de Erro Padrão (`ResponseApiError`)

As listas `messages` e `code` são mantidas estritamente alinhadas por índice (1:1), e `errors` reflete `messages.Count`:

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

### 📄 Resposta Paginada Padrão (`ResponsePaginationBase<T>`)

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

### 🛡️ Pipeline Global HTTP (`ApiResponsePipelineExtensions`)

Registrado em `NievoEasyFin.Auth/Startup.cs`, `NievoEasyFin.Core/Startup.cs` e `NievoEasyFin.Analytics/Startup.cs`, o pipeline global intercepta falhas fora dos serviços para garantir que nenhuma resposta saia sem `ResponseApiError` e `code`:

- **`400 Bad Request` (`356` — `API_400_INVALID_REQUEST_MODEL`):** `InvalidModelStateResponseFactory` para falhas de desserialização/model binding.
- **`400 Bad Request` (`357` — `API_400_VALIDATION_ERROR`):** fallback seguro de `ResponseApiError.ResolveValidationErrorCode` para falhas de validação sem mapeamento numérico ou nominal em `EnumErrosApi`.
- **`401 Unauthorized` (`358` — `API_401_UNAUTHORIZED`):** `JwtBearerEvents.OnChallenge` quando o token JWT está ausente, inválido ou expirado.
- **`403 Forbidden` (`359` — `API_403_FORBIDDEN`):** `JwtBearerEvents.OnForbidden` quando o chamador autenticado não possui permissão.
- **`500 Internal Server Error` (`360` — `API_500_INTERNAL_SERVER_ERROR`):** middleware `GlobalExceptionMiddleware` registrado via `UseGlobalExceptionMiddleware()` (com alias compatível `UseStandardizedApiExceptionHandler()`) para exceções não tratadas, retornando mensagem genérica sem expor detalhes internos.

> Para detalhes técnicos completos, catálogo de códigos `326..388`, diagrama de classes, diagrama de sequência do pipeline e árvore de decisão de resolução de códigos, consulte **[Envelopes de Resposta e Pipeline Global (Enum ID)](padrao_respostas_enum_id.md)**.

---

## 📑 4. Especificações de Endpoints

Consulte as seções detalhadas a seguir para verificar os contratos completos, payloads de entrada, parâmetros de consulta e códigos de retorno de cada microsserviço:

- **[Envelopes de Resposta e Pipeline Global (Enum ID)](padrao_respostas_enum_id.md):** Especificação de `ResponseApiSucess`, `ResponseApiError`, `ApiResponsePipelineExtensions` e catálogo `EnumErrosApi` (`326..388`).
- **[Endpoints de Autenticação (Auth)](auth_endpoints.md):** Rotas do microsserviço `NievoEasyFin.Auth`.
- **[Endpoints de Contas, Cartões, Metas e Categorias (Core)](core_endpoints.md):** Rotas do Monólito `NievoEasyFin.Core`.
- **[Endpoints de Saúde e Analytics (Analytics)](analytics_endpoints.md):** Rotas e arquitetura do microsserviço `NievoEasyFin.Analytics`.