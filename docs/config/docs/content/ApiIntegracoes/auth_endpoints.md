# Endpoints de Autenticação (Auth Service)

O microsserviço `NievoEasyFin.Auth` (`.NET 11`, porta container `8080` / porta local dev `5090`, prefixo de entrada Kong `/auth`) gerencia todo o ciclo de vida da identidade do usuário, tokens JWT, termos de uso e recuperação de credenciais.

Em conformidade com os princípios **SOLID** (Princípio da Responsabilidade Única - *SRP* e Princípio da Segregação de Interfaces - *ISP*) e padrões **RESTful**, as responsabilidades foram organizadas entre:
- **`UserController`** (`/api/public/v1/User`): Consome `IAuthUserService` para criação de usuários (tradicional e SSO) e fluxo de redefinição de senha (`password-reset`).
- **`AuthenticatorController`** (`/api/public/v1/Authenticator`): Consome `IAuthenticatorService` para operações de autenticação de sessão (`singin`), validação de e-mail por PIN e consulta aos termos de uso vigentes.
- **`HealthCheckController`** (`/api/admin/v1/HealthCheck`): Endpoints administrativos de verificação de nós de banco de dados, cache Redis e serviço SMTP.

> **Padronização de Envelopes e `EnumErrosApi`:** Todos os endpoints deste serviço retornam `ResponseApiSucess` (`{ "success": true, "data": ..., "code": [<enumId>] }`) ou `ResponseApiError` (`{ "error": true, "messages": [...], "errors": N, "code": [<enumId>, ...] }`). Falhas globais de model binding (`356`), validação sem mapeamento (`357`), autenticação JWT (`358`), autorização (`359`) e exceções internas (`360`) são padronizadas via `GlobalExceptionMiddleware` e `ApiResponsePipelineExtensions` (detalhes em [Envelopes de Resposta e Pipeline Global](padrao_respostas_enum_id.md)).

---

## 👤 1. Endpoints de Usuários e Recuperação (`/api/public/v1/User`)

### 1. `POST /api/public/v1/User/singup`
Cria uma nova conta de usuário tradicional por e-mail e senha.

- **Headers Obrigatórios:**
  - `User-Agent`: Identificação do cliente.
  - `Host`: Endereço IP / Host de origem.
- **Corpo da Requisição (Request Body):**
  ```json
  {
    "name": "Joe Black",
    "email": "joe.black@example.com",
    "password": "1Meet-Death!",
    "accept_terms": true
  }
  ```
- **Respostas:**
  - `201 Created`: Usuário criado com sucesso (`13` — `POSTCREATEUSERASYNC_AUTHSERVICE_201_CREATED`; Status: `INVALID` / Aguardando confirmação por PIN).
    ```json
    {
      "success": true,
      "data": "User created with sucess",
      "code": [13]
    }
    ```
  - `400 Bad Request`: Erro de validação de campos (`0`–`5`, `7`–`10`), e-mail já existente (`6`), e-mail pendente de validação (`12`) ou erro ao registrar aceite de termos (`11`), retornados em `ResponseApiError` com `messages` e `code` alinhados.

---

### 2. `POST /api/public/v1/User/singup-sso`
Cria ou vincula uma conta de usuário utilizando login social (Google OAuth, mapeado pelo enumerador `EnumSsoProvider.GOOGLE = 1` com ID determinístico semeado na migração `cfc9672516f6_insert_basicos.py` em `journey.sso_provider`, assim como `EnumUserStatus` `1..3` em `user_details.user_status`). A consulta do provedor ativo em `journey.sso_provider` e a validação do token Google OAuth2 são realizadas pela instância *scoped* de `SSoProviderAuth` vinculada ao `AuthReplica` da requisição.

- **Headers Obrigatórios:** `User-Agent`, `Host`.
- **Corpo da Requisição:**
  ```json
  {
    "provider_name": "google",
    "provider_access_token": "ya29.a0ARW5m76...",
    "accept_terms": true
  }
  ```
- **Respostas:**
  - `201 Created`: Novo usuário criado via SSO com status `ACTIVE` e vínculo salvo em `journey.user_provider_sso` (`25` — `POSTCREATEUSERSSOASYNC_AUTHSERVICE_201_CREATED`).
  - `200 OK`: Usuário SSO já existente no sistema (`24` — `POSTCREATEUSERSSOASYNC_AUTHSERVICE_200_USER_ALREADY_EXISTS`).
  - `400 Bad Request`: Erros de validação (`14`, `18`–`21`, `23`), provedor não configurado/inativo (multi-código `[15, 16]`), resposta inválida do provedor (`17`) ou falha no registro de termos (`22`).

---

### 3. `POST /api/public/v1/User/password-reset`
Inicia o processo de recuperação de conta solicitando um PIN numérico de 6 dígitos para o e-mail do usuário.

- **Corpo da Requisição:**
  ```json
  {
    "email": "joe.black@example.com"
  }
  ```
- **Respostas:**
  - `201 Created`: PIN gerado e armazenado em cache Redis (`reset_password:{email}`), enviado por e-mail via SMTP (`43` — `POSTRESETPASSWORDASYNC_AUTHSERVICE_201_USER_TOKEN`).
  - `400 Bad Request`: E-mail vazio ou inválido (`39` — `INVALID_EMAIL`, `40` — `EMAIL_NULL_OR_EMPTY`).
  - `404 Not Found`: Usuário não localizado (`41` — `POSTRESETPASSWORDASYNC_AUTHSERVICE_404_USER_NOT_FOUNND`) ou token ainda ativo em cache (`42` — `POSTRESETPASSWORDASYNC_AUTHSERVICE_400_USER_TOKEN_FOUND_IN_CACHE`).

---

### 4. `PATCH /api/public/v1/User/password-reset`
Conclui a redefinição de senha informando o PIN recebido por e-mail e a nova senha.

- **Corpo da Requisição:**
  ```json
  {
    "email": "joe.black@example.com",
    "pin_token": "482910",
    "password": "NewStrongPassword123!"
  }
  ```
- **Respostas:**
  - `200 OK`: Senha atualizada com sucesso no PostgreSQL (`user_details.user`) (`56` — `PATCHRESETPASSWORDASYNC_AUTHSERVICE_200_PASSWORD_CHANGED`).
  - `400 Bad Request`: Validação de campos (`44`, `45`, `47`, `51`–`53`), PIN inválido (`49`), senha igual à atual (`54`) ou falha na atualização (`55`).
  - `404 Not Found`: Usuário não localizado (`46` — `USER_NOT_FOUND`) ou token ausente/expirado no cache (`48` — `USER_TOKEN_NOT_FOUND_IN_CACHE`).

---

## 🔑 2. Endpoints de Sessão e Autenticação (`/api/public/v1/Authenticator`)

### 5. `POST /api/public/v1/Authenticator/singin`
Realiza a autenticação de um usuário tradicional (e-mail e senha).

- **Corpo da Requisição:**
  ```json
  {
    "email": "joe.black@example.com",
    "password": "1Meet-Death!"
  }
  ```
- **Respostas:**
  - `200 OK`: Retorna o Token JWT assinado dentro de `ResponseApiSucess` (`326` — `POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS`).
    ```json
    {
      "success": true,
      "data": {
        "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
      },
      "code": [326]
    }
    ```
  - `400 Bad Request`: Campos obrigatórios vazios (`26`, `27`) ou senha incorreta (`30` — `POSTLOGINUSERASYNC_AUTHSERVICE_400_WRONG_PASSWORD`).
  - `404 Not Found`: Usuário não localizado, bloqueado ou e-mail pendente de validação (multi-código `[28, 29]` — `USER_NOT_FOUND`, `USER_BLOCKED`).

---

### 6. `POST /api/public/v1/Authenticator/singin-sso`
Realiza o login de usuário via SSO Google, utilizando `SSoProviderAuth` em escopo de requisição (`AddScoped`) com `AuthReplica` isolado para validar o provedor ativo em `journey.sso_provider` e verificar o token (`tokeninfo`/`userinfo`) na API do Google.

- **Corpo da Requisição:**
  ```json
  {
    "provider_name": "google",
    "provider_access_token": "ya29.a0ARW5m76..."
  }
  ```
- **Respostas:**
  - `200 OK`: Retorna o Token JWT dentro de `ResponseApiSucess` (`327` — `POSTLOGINUSERSSOASYNC_AUTHSERVICE_200_SUCCESS`).
  - `400 Bad Request`: Validação (`37`, `38`), provedor não configurado/inativo (multi-código `[34, 35]`), erro na resposta do provedor (`36`), vínculo SSO inexistente (`31`) ou usuário bloqueado/não encontrado (multi-código `[32, 33]`).

---

### 7. `POST /api/public/v1/Authenticator/validate:email`
Confirma a ativação da conta do usuário informando o PIN de 6 dígitos enviado por e-mail no cadastro.

- **Corpo da Requisição:**
  ```json
  {
    "email": "joe.black@example.com",
    "pin_token": "123456"
  }
  ```
- **Respostas:**
  - `200 OK`: Conta ativada com sucesso (`status_id = 2`) (`64` — `POSTVALIDATEEMAILASYNC_AUTHSERVICE_200_USER_VALIDATED`).
  - `400 Bad Request`: Validação (`57`–`59`), conta já validada/bloqueada (`61`), PIN divergente (`63`) ou erro ao atualizar status (`65`).
  - `404 Not Found`: Usuário não encontrado (`60`) ou token não localizado no cache (`62`).

---

### 8. `POST /api/public/v1/Authenticator/send-validate:email`
Solicita o reenvio do e-mail de ativação de conta com um novo PIN temporário.

- **Corpo da Requisição:**
  ```json
  {
    "email": "joe.black@example.com"
  }
  ```
- **Respostas:**
  - `200 OK`: E-mail de validação reenviado com novo PIN (`71` — `POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_200_TOKEN_CREATED`).
  - `400 Bad Request`: E-mail vazio/inválido (`66`, `67`), usuário já validado/bloqueado (`69`) ou token já ativo em cache (`70`).
  - `404 Not Found`: Usuário não localizado (`68` — `POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_404_USER_NOT_FOUND`).

---

### 9. `GET /api/public/v1/Authenticator/accept-terms:singup`
Retorna o Termo de Uso ativo vigente para exibição na tela de cadastro.

- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `AcceptTermsViews` (`title`, `description`, `content`, `version`, `code`) e `code: [328]` (`GETACCEPTTERMSASYNC_AUTHSERVICE_200_SUCCESS`).
  - `400 Bad Request`: Termo de cadastro vigente não encontrado (`72` — `GETACCEPTTERMSASYNC_AUTHSERVICE_400_TERMS_NOT_FOUND`).

---

## 🛠️ 3. Endpoints Administrativos (`/api/admin/v1/HealthCheck`)

Todos os endpoints administrativos de verificação de saúde retornam os envelopes padronizados `ResponseApiSucess` e `ResponseApiError` com códigos dedicados da região `#region HealthCheck` (`343..350`). Rotas anotadas com `[Authorize]` retornam `401 Unauthorized` (`358`) ou `403 Forbidden` (`359`) via `ApiResponsePipelineExtensions` quando o token JWT falha.

### 10. `GET /api/admin/v1/HealthCheck`
Verifica a saúde básica do microsserviço de autenticação.

- **Autorização:** Livre (`[AllowAnonymous]`).
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `code: [343]` (`HEALTHCHECK_AUTHSERVICE_200_ALIVE`).
    ```json
    {
      "success": true,
      "data": { "message": "Alive" },
      "code": [343]
    }
    ```

---

### 11. `GET /api/admin/v1/HealthCheck/pgsql:main-node`
Valida conectividade com o nó Master do PostgreSQL (`AuthOrigin`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `{"test_mainNode": 1}` e `code: [344]` (`HEALTHCHECK_AUTHSERVICE_200_PGSQL_MAIN_NODE_OK`).
  - `400 Bad Request`: Falha na consulta ao nó principal (`ResponseApiError` com `code: [345]` — `HEALTHCHECK_AUTHSERVICE_400_PGSQL_MAIN_NODE_UNAVAILABLE`).
  - `401 Unauthorized` / `403 Forbidden`: Falha JWT (`358` / `359`).

---

### 12. `GET /api/admin/v1/HealthCheck/pgsql:replica-node`
Valida conectividade com o nó Réplica do PostgreSQL (`AuthReplica`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `{"test_replicaNode": 1}` e `code: [346]` (`HEALTHCHECK_AUTHSERVICE_200_PGSQL_REPLICA_NODE_OK`).
  - `400 Bad Request`: Falha na consulta à réplica de leitura (`ResponseApiError` com `code: [347]` — `HEALTHCHECK_AUTHSERVICE_400_PGSQL_REPLICA_NODE_UNAVAILABLE`).
  - `401 Unauthorized` / `403 Forbidden`: Falha JWT (`358` / `359`).

---

### 13. `GET /api/admin/v1/HealthCheck/cache:main-node`
Valida gravação e leitura no cache Redis (`AuthDbCacheService`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Respostas:**
  - `200 OK`: Cache operacional (`ResponseApiSucess` com `code: [348]` — `HEALTHCHECK_AUTHSERVICE_200_CACHE_MAIN_NODE_OK`).
  - `400 Bad Request`: Falha de comunicação com o Redis (`ResponseApiError` com `code: [349]` — `HEALTHCHECK_AUTHSERVICE_400_CACHE_MAIN_NODE_UNAVAILABLE`).
  - `401 Unauthorized` / `403 Forbidden`: Falha JWT (`358` / `359`).

---

### 14. `POST /api/admin/v1/HealthCheck/smtp`
Dispara teste de envio de e-mail através do serviço SMTP configurado (`SmtpModel`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição:** `"Joe.Black@example.com"`
- **Respostas:**
  - `200 OK`: Requisição de disparo enviada (`ResponseApiSucess` com `data: "Test email sent successfully."` e `code: [350]` — `HEALTHCHECK_AUTHSERVICE_200_SMTP_SENT`).
  - `400 Bad Request`: Payload inválido no model binding (`356` — `API_400_INVALID_REQUEST_MODEL`).
  - `401 Unauthorized` / `403 Forbidden`: Falha JWT (`358` / `359`).

```mermaid
sequenceDiagram
    autonumber
    actor Ops as Operador / Monitoramento
    box ASP.NET Core Pipeline (Auth)
        participant JwtMw as JwtBearer Middleware
        participant Controller as HealthCheckController (Auth)
    end
    box Infraestrutura Auth
        participant PG as PostgreSQL (AuthOrigin / AuthReplica)
        participant Redis as AuthDbCacheService (Redis)
        participant Smtp as SmtpModel (SMTP)
    end

    alt GET /api/admin/v1/HealthCheck (AllowAnonymous)
        Ops ->>+ Controller: GET /api/admin/v1/HealthCheck
        Controller -->>- Ops: 200 OK (ResponseApiSucess code [343])
    else Rotas Protegidas (Authorize)
        Ops ->>+ JwtMw: GET pgsql / cache ou POST smtp (Bearer JWT)
        alt Token Ausente ou Inválido
            JwtMw -->> Ops: 401 Unauthorized (ResponseApiError code [358])
        else Acesso Negado
            JwtMw -->> Ops: 403 Forbidden (ResponseApiError code [359])
        else Token Válido
            JwtMw ->>+ Controller: Encaminha requisição administrativa
            alt Verificação PGSQL Main ou Replica
                Controller ->>+ PG: SELECT 1 (Dapper)
                PG -->>- Controller: dataFrame ou null
                alt Nó Disponível
                    Controller -->> Ops: 200 OK (ResponseApiSucess code [344] ou [346])
                else Nó Indisponível
                    Controller -->> Ops: 400 Bad Request (ResponseApiError code [345] ou [347])
                end
            else Verificação Redis Cache
                Controller ->>+ Redis: TestCacheServiceAsync("test", "example")
                Redis -->>- Controller: resultado ou null
                alt Cache Disponível
                    Controller -->> Ops: 200 OK (ResponseApiSucess code [348])
                else Cache Indisponível
                    Controller -->> Ops: 400 Bad Request (ResponseApiError code [349])
                end
            else Teste SMTP (POST /smtp)
                Controller ->>+ Smtp: TestSendEmailAsync(email)
                Smtp -->>- Controller: Envio concluído
                Controller -->> Ops: 200 OK (ResponseApiSucess code [350])
            end
            deactivate Controller
        end
        deactivate JwtMw
    end
```
