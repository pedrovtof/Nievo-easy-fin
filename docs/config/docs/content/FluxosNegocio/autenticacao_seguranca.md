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
    participant Google as Google OAuth2 API
    participant DB as Postgres (user_details e journey)
    participant JWT as JsonWebTokenService

    Frontend ->>+ Auth: POST /api/public/v1/Authenticator/singin-sso (provider, provider_access_token)
    Auth ->>+ Validator: ValidateAsync(request)
    Validator -->>- Auth: ValidationResult

    alt Payload Inválido (37, 38)
        Auth -->> Frontend: HTTP 400 Bad Request (ResponseApiError code [37, 38])
    else Payload Válido
        Auth ->>+ Google: ValidateProviderAsync (valida token e aud = GOOGLE_ID_CLIENT)
        Google -->>- Auth: Payload (email, sub, name) ou Error
        alt Provedor ou Token Inválido (34, 35, 36)
            Auth -->> Frontend: HTTP 400 Bad Request (ResponseApiError)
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
    deactivate Auth
```

---

## 🔄 3. Redefinição de Senha por PIN

Operação gerenciada pelo controlador RESTful `UsersController` (`/api/public/v1/Users`):

1. **Solicitação (`POST /api/public/v1/Users/password-reset`):** O usuário informa o e-mail. Se existir na tabela `user_details.user`, é gerado um PIN de 6 dígitos salvo no Redis (chave `reset_password:{email}`, TTL de 15 min) e enviado via `SmtpProvider`.
2. **Confirmação (`PATCH /api/public/v1/Users/password-reset`):** O usuário envia e-mail, PIN e nova senha. O sistema valida o PIN no Redis, gera o novo hash PBKDF2 e atualiza a coluna `password` na tabela `user_details.user` via `UpdateUserPasswordAsync`.
