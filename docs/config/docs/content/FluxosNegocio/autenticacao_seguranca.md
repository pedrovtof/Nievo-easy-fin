# Fluxo de Autenticação e Segurança

A camada de autenticação e segurança do **Nievo EasyFin** é centralizada no microsserviço `NievoEasyFin.Auth`, gerenciando acessos ao schema `user_details` (dados e status) e `journey` (provedores SSO e termos).

---

## 🔑 1. Autenticação Local (Login Tradicional)

```mermaid
sequenceDiagram
    autonumber
    actor Frontend as Frontend (React / Vite)
    participant Auth as AuthenticatorService (C#)
    participant Validator as PostLoginUserValidatorAsync
    participant Crypto as CryptoPasswordService
    participant DB as Postgres (user_details.user)
    participant JWT as JsonWebTokenService

    Frontend ->>+ Auth: POST /api/public/v1/Authenticator/singin (email, password)
    Auth ->>+ Validator: ValidateAsync(request)
    Validator -->>- Auth: ValidationResult

    alt Payload Inválido (26, 27)
        Auth -->> Frontend: HTTP 400 Bad Request (ResponseApiError code [26, 27])
    else Payload Válido
        Auth ->>+ DB: GetUserByEmailAsync(email, statusId = 2)
        DB -->>- Auth: UserEntity ou null
        alt Usuário não encontrado ou status != 2 (ACTIVE)
            Auth -->> Frontend: HTTP 404 Not Found (ResponseApiError multi-código [28, 29])
        else Usuário ativo encontrado
            Auth ->>+ Crypto: HashValidateAsync(password, user.Password)
            Crypto -->>- Auth: true ou false
            alt Senha incorreta
                Auth -->> Frontend: HTTP 400 Bad Request (ResponseApiError code [30])
            else Senha correta
                Auth ->>+ JWT: GenerateTokenAsync(user.Email)
                JWT -->>- Auth: string JWT Token
                Auth -->> Frontend: HTTP 200 OK (ResponseApiSucess data.token + code [326])
            end
        end
    end
    deactivate Auth
```

---

## 🌐 2. Autenticação SSO Google

```mermaid
sequenceDiagram
    autonumber
    actor Frontend as Frontend (React / Vite)
    participant Auth as AuthenticatorService (C#)
    participant Validator as PostLoginUserSsoValidatorAsync
    participant SsoAuth as SSoProviderAuth (Scoped)
    participant Google as Google OAuth2 API
    participant DB as Postgres (AuthReplica / AuthOrigin)
    participant JWT as JsonWebTokenService

    Frontend ->>+ Auth: POST /api/public/v1/Authenticator/singin-sso (provider, provider_access_token)
    Auth ->>+ Validator: ValidateAsync(request)
    Validator -->>- Auth: ValidationResult

    alt Payload Inválido (37, 38)
        Auth -->> Frontend: HTTP 400 Bad Request (ResponseApiError code [37, 38])
    else Payload Válido
        Auth ->>+ SsoAuth: GetProviderByNameAsync(provider)
        SsoAuth ->>+ DB: Consulta journey.sso_provider via AuthReplica isolado
        DB -->>- SsoAuth: SsoProviderEntity ou null
        SsoAuth -->>- Auth: SsoProviderEntity ou null

        alt Provedor Não Configurado ou Inativo ([34, 35])
            Auth -->> Frontend: HTTP 400 Bad Request (ResponseApiError code [34, 35])
        else Provedor Ativo
            Auth ->>+ SsoAuth: ValidateProviderAsync(provider.Name, token)
            SsoAuth ->>+ Google: GET tokeninfo (aud = GOOGLE_ID_CLIENT) e userinfo
            Google -->>- SsoAuth: ResponseProvider (email, sub, name) ou Error
            SsoAuth -->>- Auth: ResponseProvider

            alt Token ou Projeto Google Inválido (36)
                Auth -->> Frontend: HTTP 400 Bad Request (ResponseApiError code [36])
            else Token Válido
                Auth ->>+ DB: GetUserProviderSsoBySubAndProviderAsync e GetUserByProviderSubAndIdAsync
                DB -->>- Auth: UserEntity ou null
                alt Vínculo SSO ou Usuário Ausente/Bloqueado (31 ou [32, 33])
                    Auth -->> Frontend: HTTP 400 Bad Request (ResponseApiError)
                else Usuário Ativo Localizado
                    Auth ->>+ JWT: GenerateTokenAsync(user.Email)
                    JWT -->>- Auth: string JWT Token
                    Auth -->> Frontend: HTTP 200 OK (ResponseApiSucess data.token + code [327])
                end
            end
        end
    end
    deactivate Auth
```

### Arquitetura de Classes — Isolamento por Instância (`SSoProviderAuth`)

O componente `SSoProviderAuth` (registrado via `AddScoped<SSoProviderAuth>()` em `NievoEasyFin.Auth/Startup.cs`) é consumido por `AuthUserService` (`POST /api/public/v1/Users/singup-sso`) e `AuthenticatorService` (`POST /api/public/v1/Authenticator/singin-sso`). Para evitar condições de corrida (*race conditions*) e sobrescrita cruzada de `DbContext` entre requisições concorrentes, o contexto de leitura `AuthReplica` (`_AuthReplicaNodeDatabase`) e os parâmetros de integração OAuth (`GOOGLE_API_USER_INFO`, `GOOGLE_API_TOKEN_INFO` e `GOOGLE_ID_CLIENT`) são mantidos exclusivamente em campos de instância `private readonly`, com guarda obrigatória `ArgumentNullException.ThrowIfNull(authReplicaNodeDatabase)` no construtor.

```mermaid
classDiagram
    direction TB

    class EasyFinDbContext {
        <<abstract>>
        #string PGSQL_DATABASE_CONNECTION_STRING
        +DbSet~SsoProviderEntity~ SsoProvider
    }

    class AuthReplica {
        <<repository>>
        #string PGSQL_DATABASE_CONNECTION_STRING
        +AuthReplica(options: DbContextOptions~AuthReplica~, configuration: IConfiguration)
    }

    class SsoProviderEntity {
        <<entity>>
        +int Id
        +bool Active
        +string? Name
        +string? Description
        +DateTime? CreatedAt
        +DateTime? UpdatedAt
    }

    class ResponseProvider {
        <<dto>>
        +string? Sub
        +string? Name
        +string? GivenName
        +string? FamilyName
        +string? Picture
        +string? Email
        +string? Error
        +string? Aud
        +WithError(error: string) void
    }

    class SSoProviderAuth {
        <<service>>
        -AuthReplica _AuthReplicaNodeDatabase
        -string GOOGLE_API_USER_INFO
        -string GOOGLE_API_TOKEN_INFO
        -string GOOGLE_ID_CLIENT
        +SSoProviderAuth(authReplicaNodeDatabase: AuthReplica)
        +GetProviderByNameAsync(provider: string) Task~SsoProviderEntity~
        +ValidateProviderAsync(provider: string, token: string?) Task~ResponseProvider~
        -ProviderGoogleAsync(provider: string, token: string) Task~ResponseProvider~
        -ProviderGoogleAsync(client: HttpClient, token: string) Task~bool~
        -ProviderGithub(provider: string, token: string?) Task~ResponseProvider~
    }

    class AuthUserService {
        <<service>>
        -SSoProviderAuth _ssoProviderAuth
        +PostCreateUserSsoAsync(request: PostCreateUserSsoRequest) Task~IActionResult~
    }

    class AuthenticatorService {
        <<service>>
        -SSoProviderAuth _ssoProviderAuth
        +PostLoginUserSsoAsync(request: PostLogiPostLoginUserSsoRequest) Task~IActionResult~
    }

    EasyFinDbContext <|-- AuthReplica : inherits
    EasyFinDbContext "1" --> "0..*" SsoProviderEntity : queries
    SsoProviderEntity <|-- SSoProviderAuth : inherits
    SSoProviderAuth "1" --> "1" AuthReplica : scoped instance
    SSoProviderAuth ..> ResponseProvider : returns
    AuthUserService ..> SSoProviderAuth : injects scoped
    AuthenticatorService ..> SSoProviderAuth : injects scoped
```

- **Arquivos relacionados:** `backend/NievoEasyFin.Application/Infrastructure/Auth/SSoProviderAuth.cs`, `backend/NievoEasyFin.Auth/Startup.cs`, `backend/NievoEasyFin.Application/Services/Base/AuthUserService.cs`, `backend/NievoEasyFin.Application/Services/Base/AuthenticatorService.cs` e `backend/NievoEasyFin.Tests/API/Auth/Public/SSoProviderAuthTest.cs`.

---

## 🔄 3. Redefinição de Senha por PIN

Operação gerenciada pelo controlador RESTful `UsersController` (`/api/public/v1/Users`):

1. **Solicitação (`POST /api/public/v1/Users/password-reset`):** O usuário informa o e-mail. Se existir na tabela `user_details.user`, é gerado um PIN de 6 dígitos salvo no Redis (chave `reset_password:{email}`, TTL de 15 min) e enviado via `SmtpProvider`.
2. **Confirmação (`PATCH /api/public/v1/Users/password-reset`):** O usuário envia e-mail, PIN e nova senha. O sistema valida o PIN no Redis, gera o novo hash PBKDF2 e atualiza a coluna `password` na tabela `user_details.user` via `UpdateUserPasswordAsync`.
