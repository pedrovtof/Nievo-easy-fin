# Endpoints de Usuário, Bancos, Cartões, Metas, Categorias e Pagamentos (Core Service)

O Monólito `NievoEasyFin.Core` (Porta interna `8082`, rota de entrada Kong `/api/core`) gerencia as entidades do domínio financeiro, incluindo instituições bancárias, contas do usuário, cartões de crédito/débito, planejamento de metas, hierarquia de categorias orçamentárias e transações de pagamento (`payment`).

Seguindo os princípios **SOLID** (em especial o Princípio da Responsabilidade Única - *SRP* e o Princípio da Segregação de Interfaces - *ISP*) e as convenções de design de **APIs RESTful**, os serviços e controllers foram desacoplados em contratos granulares:
- **`UserController`** (`/api/public/v1/User`): Consome `ICoreUserService` para gerenciar recursos vinculados diretamente ao usuário logado (perfil, contas bancárias, cartões, metas e categorias).
- **`PaymentController`** (`/api/public/v1/Payment`): Consome `IPaymentService` para gerenciar lançamentos financeiros (`payment.transaction`), status (`payment.transaction_status`), tipos (`payment.transaction_type`), agendadores (`payment.scheduler_type`) e situações de fluxo de caixa (`payment.transaction_situation` — `Entrada` / `Saida`).
- **`BankController` (Público)** (`/api/public/v1/Bank`): Consome `IPublicBankService` para consulta do catálogo de instituições financeiras e produtos bancários.
- **`CardController`** (`/api/public/v1/Card`): Consome `ICardService` para consulta de tipos e bandeiras de cartões.
- **`BankController` (Privado)** (`/api/private/v1/Bank`): Consome `IPrivateBankService` para operações administrativas de cadastro de bancos e cartões no catálogo global.
- **`HealthCheckController`** (`/api/admin/v1/HealthCheck`): Verificações de integridade de nós de banco de dados e serviço.

---

## 👤 1. Endpoints do Usuário (`/api/public/v1/User`)

Estes endpoints exigem o cabeçalho `Authorization: Bearer <token_jwt>` contendo a claim de e-mail do usuário autenticado.

### 1. `POST /api/public/v1/User/banks`
Vincula uma conta bancária ao usuário logado (`accounts.user_bank`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição (Request Body):**
  ```json
  {
    "bank_name": "Itaú Unibanco",
    "bank_type": 1,
    "nick_name": "Minha Conta Principal"
  }
  ```
- **Respostas:**
  - `200 OK`: Vínculo criado com sucesso (`accounts.user_bank`).
  - `400 Bad Request`: Vínculo já cadastrado para este usuário.
  - `404 Not Found`: Usuário ou Banco não encontrado.

---

### 2. `GET /api/public/v1/User/banks`
Retorna a lista paginada de contas bancárias vinculadas ao usuário logado.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta (Query Params):**
  - `page`: Número da página (padrão: 1).
  - `page_size`: Quantidade de itens por página (padrão: 10).
- **Respostas:**
  - `200 OK`: Retorna `ResponsePaginationBase<GetUserBanksResponse>`.

---

### 3. `POST /api/public/v1/User/bank-card`
Cadastra e vincula um cartão de banco à carteira do usuário logado (`accounts.user_bank_card`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição:**
  ```json
  {
    "bank_id": 2,
    "card_id": 5,
    "nickname": "Cartão Black Itaú",
    "expire_at": "2029-12-31T23:59:59Z"
  }
  ```
- **Regras de Validação e Unicidade (`idx_unic_user_bank_card`):**
  - `bank_id` e `card_id`: Obrigatórios e maiores que zero (`> 0`).
  - `nickname` (`CardUserName`): Obrigatório.
  - `expire_at`: Data futura (`expire_at > DateTime.Today`).
  - **Unicidade (`card_id` + `user_id`):** Verifica previamente via `GetUserBankCardByCardIdAndUserId` se o usuário já possui o cartão ativo vinculado na carteira, prevenindo violação do índice único `idx_unic_user_bank_card`.
- **Respostas:**
  - `200 OK`: Cartão do usuário cadastrado (`POSTUSERCARDASYNC_CORESERVICE_200_CARD_CREATED`).
  - `400 Bad Request`: Dados inválidos ou cartão já existente para este usuário (`POSTUSERCARDASYNC_CORESERVICE_400_USER_CARD_ALREADY_EXISTS`).
  - `404 Not Found`: Banco, Cartão do Banco ou Usuário não encontrado (`POSTUSERCARDASYNC_CORESERVICE_404_BANK_NOT_FOUND`, `POSTUSERCARDASYNC_CORESERVICE_404_BANKCARD_NOT_FOUND`, `POSTUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend)
    box Application Layer (Core)
        participant Controller as UserController
        participant Validator as PostUserCardValidatorAsync
        participant Service as CoreUserService
    end
    box Data Access Layer
        participant BankModel as BankModel
        participant BankCardModel as BankCardModel
        participant UserModel as UserModel
        participant UserCardModel as UserBankCardModel
        participant DB as PostgreSQL (accounts / user_details)
    end

    Client ->>+ Controller: POST /api/public/v1/User/bank-card (JWT + Payload)
    Controller ->>+ Service: PostUserCard(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload Inválido
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Payload Válido
        Service ->>+ BankModel: GetBankByIdAsync(bankId)
        BankModel ->>+ DB: SELECT FROM accounts.bank WHERE id = @bankId AND active = true
        DB -->>- BankModel: BankEntity / null
        BankModel -->>- Service: BankEntity / null

        alt Banco Não Encontrado
            Service -->> Controller: 404 NotFound (BANK_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Banco Encontrado
            Service ->>+ BankCardModel: GetBankCardByBankIdAndCardId(bankId, cardId)
            BankCardModel ->>+ DB: SELECT FROM accounts.bank_card WHERE bank_id = @bankId AND id = @cardId
            DB -->>- BankCardModel: BankCardEntity / null
            BankCardModel -->>- Service: BankCardEntity / null

            alt Cartão do Banco Não Encontrado
                Service -->> Controller: 404 NotFound (BANKCARD_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Cartão do Banco Encontrado
                Service ->>+ UserModel: GetUserByEmailAsync(email)
                UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
                DB -->>- UserModel: UserEntity / null
                UserModel -->>- Service: UserEntity / null

                alt Usuário Não Encontrado
                    Service -->> Controller: 404 NotFound (USER_NOT_FOUND)
                    Controller -->> Client: 404 NotFound
                else Usuário Encontrado
                    Service ->>+ UserCardModel: GetUserBankCardByCardIdAndUserId(cardId, userId)
                    UserCardModel ->>+ DB: SELECT FROM accounts.user_bank_card WHERE card_id = @cardId AND user_id = @userId AND active = true
                    DB -->>- UserCardModel: UserBankCardEntity / null
                    UserCardModel -->>- Service: UserBankCardEntity / null

                    alt Cartão Já Vinculado ao Usuário (idx_unic_user_bank_card)
                        Service -->> Controller: 400 BadRequest (USER_CARD_ALREADY_EXISTS)
                        Controller -->> Client: 400 BadRequest
                    else Cartão Disponível para Vínculo
                        Service ->>+ UserCardModel: CreateUserBankCard(bankId, cardId, userId, cardUserName, expireAt)
                        UserCardModel ->>+ DB: INSERT INTO accounts.user_bank_card
                        DB -->>- UserCardModel: UserBankCardEntity
                        UserCardModel -->>- Service: UserBankCardEntity
                        Service -->>- Controller: 200 OK (CARD_CREATED)
                        Controller -->>- Client: 200 OK (ResponseApiSucess)
                    end
                end
            end
        end
    end
```

---

### 4. `GET /api/public/v1/User/bank-card`
Retorna os cartões bancários cadastrados na carteira do usuário logado.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta:**
  - `page`: Número da página.
  - `page_size`: Quantidade de itens por página.
  - `bank_id`: Filtro por instituição financeira (opcional).
  - `active`: Filtro por estado ativo/inativo (opcional).
  - `flag`: Filtro por bandeira do cartão (opcional).
- **Respostas:**
  - `200 OK`: Retorna `ResponsePaginationBase<GetUserBankCardResponse>`.

---

### 5. `POST /api/public/v1/User/goal`
Cria uma nova meta financeira ou teto orçamentário para o usuário logado (`goals.goals`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição:**
  ```json
  {
    "name": "Reserva de Emergência",
    "description": "Acumular 6 meses de despesas essenciais",
    "amount": 25000,
    "is_percent": false,
    "expire_at": "2027-12-31T00:00:00Z"
  }
  ```
- **Regras de Validação:**
  - `name`: Obrigatório, com tamanho entre 2 e 99 caracteres.
  - `amount`: Valor monetário ou percentual maior que zero (`amount > 0`).
  - `expire_at`: Obrigatório e data no futuro (`expire_at > DateTime.Today`).
  - **Unicidade:** Não é permitido duplicar o nome de uma meta ativa para o mesmo usuário.
- **Respostas:**
  - `200 OK`: Meta criada com sucesso (`POSTUSERGOALASYNC_CORESERVICE_200_GOAL_CREATED`).
  - `400 Bad Request`: Parâmetros inválidos, data expirada ou meta já existente (`POSTUSERGOALASYNC_CORESERVICE_400_GOAL_ALREADY_EXIST`).
  - `404 Not Found`: Usuário não encontrado.

---

### 6. `GET /api/public/v1/User/goal`
Retorna a lista paginada de metas financeiras do usuário logado.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta:**
  - `active` (`boolean`, opcional, padrão: `true`): Filtra por metas ativas ou inativas.
  - `page` (`int`, opcional, padrão: `1`): Número da página.
  - `page_size` (`int`, opcional, padrão: `10`): Quantidade de itens por página.
- **Respostas:**
  - `200 OK`: Retorna `ResponsePaginationBase<UserGoalView>` contendo itens com `id`, `name`, `description`, `active`, `amount`, `is_percent`, `expire_at`, `created_at`, `updated_at`.
  - `400 Bad Request`: Paginação inválida.
  - `404 Not Found`: Usuário não encontrado.

---

### 7. `POST /api/public/v1/User/category`
Cria uma categoria financeira associada à conta do usuário (`goals.category`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição:**
  ```json
  {
    "name": "Supermercado",
    "description": "Compras de alimentos e mantimentos",
    "goal": 1,
    "parent_category": null
  }
  ```
- **Regras de Negócio e Validação:**
  - `name`: Obrigatório, tamanho entre 2 e 99 caracteres.
  - **Exclusividade Mútua Obrigatória:** A categoria **deve** ser associada estritamente a uma Meta (`goal > 0`) **OU** a uma Categoria Pai (`parent_category > 0`), nunca a ambos e nunca a nenhum (`POSTUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_BE_CREATED_WITH_ONE_GOAL_OR_PARENT`).
  - Se informada `parent_category`, ela deve existir e estar ativa no banco (`POSTUSERCATEGORYASYNC_CORESERVICE_404_PARENTCATEGORY_NOT_FOUND`).
  - **Unicidade:** Não é permitido duplicar o nome de uma categoria ativa para o mesmo usuário (`POSTUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ALREADY_EXIST`).
- **Respostas:**
  - `200 OK`: Categoria criada com sucesso (`POSTUSERCATEGORYASYNC_CORESERVICE_200_CREATED`).
  - `400 Bad Request`: Violação de vínculo exclusivo, nome duplicado ou campos inválidos.
  - `404 Not Found`: Usuário ou Categoria Pai não encontrada.

---

### 8. `GET /api/public/v1/User/category`
Retorna a lista paginada de categorias do usuário logado, incluindo o nome e descrição da meta vinculada via `LEFT JOIN`.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta:**
  - `active` (`boolean`, opcional, padrão: `true`): Filtra por categorias ativas ou inativas.
  - `page` (`int`, opcional, padrão: `1`): Número da página.
  - `page_size` (`int`, opcional, padrão: `10`): Quantidade de itens por página.
- **Respostas:**
  - `200 OK`: Retorna `ResponsePaginationBase<UserCategoryView>` contendo itens com `id`, `name`, `description`, `active`, `parent_category`, `goal_name`, `goal_description`, `created_at`, `updated_at`.
  - `400 Bad Request`: Paginação inválida.
  - `404 Not Found`: Usuário não encontrado.

---

### 8.1. `GET /api/public/v1/User/details`
Retorna os dados cadastrais e o status atual do usuário autenticado (`user_details.user` com `INNER JOIN` em `user_details.user_status`) para exibição no cabeçalho (`Header`) e na página de configurações/perfil (`Settings`).

- **Headers:** `Authorization: Bearer <token_jwt>` (o `UserController` extrai a claim `email` do token via `JsonWebTokenService`).
- **Regras de Validação (`GetUserDetailsValidatorAsync`):**
  - `email` (da claim JWT): Obrigatório (`GETUSERDETAILSYASYNC_CORESERVICE_400_EMPTY_EMAIL`) e com formato válido de e-mail (`GETUSERDETAILSYASYNC_CORESERVICE_400_INVALID_EMAIL`).
  - O usuário deve existir com `status_id = ACTIVE` (`EnumUserStatus.ACTIVE`).
- **Exemplo de Resposta (`200 OK` - `GetUserDetailsResponse`):**
  ```json
  {
    "sucess": true,
    "data": {
      "email": "demo@nievo.com",
      "name": "Mock User",
      "phone": 11987654321,
      "status": "ACTIVE"
    }
  }
  ```
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` contendo `GetUserDetailsResponse` (`email`, `name`, `phone`, `status`).
  - `400 Bad Request`: E-mail ausente ou inválido na claim (`GETUSERDETAILSYASYNC_CORESERVICE_400_EMPTY_EMAIL`, `GETUSERDETAILSYASYNC_CORESERVICE_400_INVALID_EMAIL`).
  - `404 Not Found`: Usuário não encontrado ou inativo (`GETUSERDETAILSYASYNC_CORESERVICE_404_USER_NOT_FOUND` — `"Please validate the user."`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as GetUserDetailsValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant DB as PostgreSQL (AuthReplica - user_details)
    end

    Client ->>+ Controller: GET /api/public/v1/User/details (Authorization: Bearer <JWT>)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: GetUserDetails(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Claim de E-mail Vazia ou Inválida
        Service -->> Controller: 400 BadRequest (EMPTY_EMAIL / INVALID_EMAIL)
        Controller -->> Client: 400 BadRequest (ResponseApiError)
    else Claim de E-mail Válida
        Service ->>+ UserModel: GetUserDetailsByEmail(email, EnumUserStatus.ACTIVE)
        UserModel ->>+ DB: SELECT u.name, u.email, u.phone, us.name FROM user_details."user" u INNER JOIN user_details.user_status us
        DB -->>- UserModel: UserDetailsViews / null
        UserModel -->>- Service: UserDetailsViews / null

        alt Usuário Não Encontrado ou Inativo
            Service -->> Controller: 404 NotFound (GETUSERDETAILSYASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound (ResponseApiError)
        else Usuário Ativo Encontrado
            Service ->> Service: new GetUserDetailsResponse(user)
            Service -->>- Controller: 200 OK (GetUserDetailsResponse)
            Controller -->>- Client: 200 OK (ResponseApiSucess)
        end
    end
```

---

### 8.2. `PATCH /api/public/v1/User`
Atualiza os dados cadastrais editáveis (`full_name`, `phone`) e a preferência de alerta de orçamento (`budget_alert`) do usuário autenticado na tabela `user_details.user`, consumido pelo botão **Save Changes** da página `Settings`.

- **Headers:** `Authorization: Bearer <token_jwt>` (o `UserController` extrai a claim `email` do token via `JsonWebTokenService`).
- **Corpo da Requisição (`PatchUserRequest`):**
  ```json
  {
    "full_name": "Mock User",
    "phone": 11987654321,
    "budget_alert": true
  }
  ```
- **Regras de Validação (`PatchUserValidatorAsync`):**
  - `full_name`: Obrigatório e não vazio (`PATCHUSERASYNC_CORESERVICE_400_FULLNAME_NULL_OR_EMPTY`).
  - `phone`: Opcional (`long?`), porém quando informado deve conter exatamente 11 dígitos (`PATCHUSERASYNC_CORESERVICE_400_PHONE_INVALID`).
  - `budget_alert`: Booleano obrigatório (`PATCHUSERASYNC_CORESERVICE_400_BUDGET_NULL`).
- **Respostas:**
  - `200 OK`: Configurações do usuário atualizadas com sucesso (`PATCHUSERASYNC_CORESERVICE_200_UPDATED` — `"Updated with sucess."`).
  - `400 Bad Request`: Campos obrigatórios ausentes ou telefone inválido (`PATCHUSERASYNC_CORESERVICE_400_FULLNAME_NULL_OR_EMPTY`, `PATCHUSERASYNC_CORESERVICE_400_PHONE_INVALID`, `PATCHUSERASYNC_CORESERVICE_400_BUDGET_NULL`).
  - `404 Not Found`: Usuário não encontrado/inativo (`PATCHUSERASYNC_CORESERVICE_404_USER_NOT_FOUND`) ou falha na atualização (`PATCHUSERASYNC_CORESERVICE_400_NOTUPDATED`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Settings)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as PatchUserValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant DB as PostgreSQL (AuthOrigin / AuthReplica - user_details)
    end

    Client ->>+ Controller: PATCH /api/public/v1/User (JWT + PatchUserRequest)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: PatchUser(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload Inválido (full_name vazio ou phone != 11 dígitos)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Payload Válido
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details."user" WHERE email = @email AND status_id = ACTIVE
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado
            Service -->> Controller: 404 NotFound (PATCHUSERASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Ativo Encontrado
            Service ->>+ UserModel: UpdateUserConfigAsync(user.Id, budgetAlert, fullName, phone)
            UserModel ->>+ DB: UPDATE user_details."user" SET budget_warning, phone, name, updated_at WHERE id = @userId
            DB -->>- UserModel: rowsAffected
            UserModel -->>- Service: bool (rowsAffected > 0)

            alt Nenhuma Linha Atualizada
                Service -->> Controller: 404 NotFound (PATCHUSERASYNC_CORESERVICE_400_NOTUPDATED)
                Controller -->> Client: 404 NotFound
            else Atualização Concluída
                Service -->>- Controller: 200 OK (PATCHUSERASYNC_CORESERVICE_200_UPDATED)
                Controller -->>- Client: 200 OK (ResponseApiSucess)
            end
        end
    end
```

```mermaid
classDiagram
    class UserController {
        <<controller>>
        -ICoreUserService _userService
        -JsonWebTokenService _jsonWebTokenService
        +GetUserDetails(authorization: string, request: GetUserDetailsRequest) Task~IActionResult~
        +PatchUser(authorization: string, request: PatchUserRequest) Task~IActionResult~
        +PutUserBanks(authorization: string, request: PutUserBanksRequest) Task~IActionResult~
        +PutUserCard(authorization: string, request: PutUserCardRequest) Task~IActionResult~
        +PatchUserGoal(authorization: string, request: PatchUserGoalRequest) Task~IActionResult~
        +PatchUserCategory(authorization: string, request: PatchUserCategoryRequest) Task~IActionResult~
    }

    class ICoreUserService {
        <<interface>>
        +GetUserDetails(request: GetUserDetailsRequest) Task~IActionResult~
        +PatchUser(request: PatchUserRequest) Task~IActionResult~
        +PutUserBanks(request: PutUserBanksRequest) Task~IActionResult~
        +PutUserCard(request: PutUserCardRequest) Task~IActionResult~
        +PatchUserGoal(request: PatchUserGoalRequest) Task~IActionResult~
        +PatchUserCategory(request: PatchUserCategoryRequest) Task~IActionResult~
    }

    class CoreUserService {
        <<service>>
        -UserModel _userModel
        +GetUserDetails(request: GetUserDetailsRequest) Task~IActionResult~
        +PatchUser(request: PatchUserRequest) Task~IActionResult~
        +PutUserBanks(request: PutUserBanksRequest) Task~IActionResult~
        +PutUserCard(request: PutUserCardRequest) Task~IActionResult~
        +PatchUserGoal(request: PatchUserGoalRequest) Task~IActionResult~
        +PatchUserCategory(request: PatchUserCategoryRequest) Task~IActionResult~
    }

    class PatchUserRequest {
        +string FullName
        +long? Phone
        +bool BudgetAlert
        +SetEmail(string email) void
        +GetEmail() string
    }

    class PatchUserValidatorAsync {
        +ValidateAsync(PatchUserRequest instance) Task~ValidationResult~
    }

    class UserModel {
        +GetUserByEmailAsync(string email, int statusId) Task~UserEntity~
        +GetUserDetailsByEmail(string email, EnumUserStatus userStatus) Task~UserDetailsViews~
        +UpdateUserConfigAsync(int userId, bool budgetAlert, string fullName, long? phone) Task~bool~
    }

    class UserEntity {
        +int Id
        +string? Name
        +string? Email
        +long? Phone
        +int? StatusId
        +bool? BudgetWarning
        +DateTime? CreatedAt
        +DateTime? UpdatedAt
    }

    UserController --> ICoreUserService : delegates
    CoreUserService ..|> ICoreUserService : implements
    CoreUserService --> PatchUserValidatorAsync : validates
    CoreUserService --> PatchUserRequest : consumes
    CoreUserService --> UserModel : queries & updates
    UserModel --|> UserEntity : inherits
```

---

### 8.3. `PUT /api/public/v1/User/banks`
Atualiza o apelido (`nick_name`) de uma conta bancária ativa vinculada ao usuário autenticado na tabela `accounts.user_bank`, preservando `active = true` (sem inativação) e atualizando `updated_at`.

- **Headers:** `Authorization: Bearer <token_jwt>` (claim `email` extraída via `JsonWebTokenService`)
- **Corpo da Requisição (`PutUserBanksRequest`):**
  ```json
  {
    "bank_id": 1,
    "nickname": "Conta Salário Principal"
  }
  ```
- **Regras de Validação (`PutUserBanksValidatorAsync`):**
  - `email` (da claim JWT): Obrigatório (`205` — `PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL`) e válido (`206` — `PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL`).
  - `bank_id`: Obrigatório e maior que zero (`207` — `PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_ID`).
  - `nickname`: Obrigatório, não composto apenas de espaços (`208` — `PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_NICKNAME`) e com no máximo 150 caracteres após `Trim()` (`209` — `PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_NICKNAME`).
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `PutUserBanksResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 213,
      "message": "User bank account updated successfully."
    }
  }
  ```
- **Respostas:**
  - `200 OK`: Conta bancária atualizada (`213` — `PUTUSERBANKSASYNC_CORESERVICE_200_UPDATED`).
  - `400 Bad Request`: Erro de validação (`205`–`209`) ou falha ao atualizar registro (`212` — `PUTUSERBANKSASYNC_CORESERVICE_400_NOT_UPDATED`).
  - `404 Not Found`: Usuário não encontrado (`210` — `PUTUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND`) ou conta ativa não localizada para `user_id` + `bank_id` (`211` — `PUTUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Banks)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as PutUserBanksValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant UserBankModel as UserBankModel
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: PUT /api/public/v1/User/banks (Bearer Token + PutUserBanksRequest)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: PutUserBanks(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload ou Claim Inválidos (205..209)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Payload Válido
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (210)
            Service -->> Controller: 404 NotFound (PUTUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ UserBankModel: GetUserBankByUserAndBankAsync(user.Id, request.BankId)
            UserBankModel ->>+ DB: SELECT FROM accounts.user_bank WHERE user_id = @userId AND bank_id = @bankId AND active = true
            DB -->>- UserBankModel: UserBankEntity / null
            UserBankModel -->>- Service: UserBankEntity / null

            alt Conta Bancária Ativa Não Encontrada (211)
                Service -->> Controller: 404 NotFound (PUTUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Conta Ativa Encontrada
                Service ->>+ UserBankModel: UpdateUserBankAsync(user.Id, request.BankId, nickName.Trim())
                UserBankModel ->>+ DB: UPDATE accounts.user_bank SET nick_name, updated_at WHERE user_id AND bank_id AND active = true
                DB -->>- UserBankModel: rowsAffected
                UserBankModel -->>- Service: bool (rowsAffected > 0)

                alt Nenhuma Linha Atualizada (212)
                    Service -->> Controller: 400 BadRequest (PUTUSERBANKSASYNC_CORESERVICE_400_NOT_UPDATED)
                    Controller -->> Client: 400 BadRequest
                else Atualização Concluída (213)
                    Service -->>- Controller: 200 OK (PutUserBanksResponse code=213)
                    Controller -->>- Client: 200 OK (ResponseApiSucess)
                end
            end
        end
    end
```

---

### 8.4. `PUT /api/public/v1/User/bank-card`
Atualiza o apelido (`name`) e a data de expiração (`expired_at`) de um cartão bancário ativo da carteira do usuário na tabela `accounts.user_bank_card`, preservando `active = true` (sem inativação) e atualizando `updated_at`.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição (`PutUserCardRequest`):**
  ```json
  {
    "id": 10,
    "nickname": "Cartão Black Pessoal",
    "expire_at": "2030-12-31T23:59:59Z"
  }
  ```
- **Regras de Validação (`PutUserCardValidatorAsync`):**
  - `email` (da claim JWT): Obrigatório (`214`) e válido (`215`).
  - `id`: Identificador primário do registro em `accounts.user_bank_card`, obrigatório e maior que zero (`216` — `PUTUSERCARDASYNC_CORESERVICE_400_INVALID_ID`).
  - `nickname` (`CardUserName`): Obrigatório (`217` — `PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_NICKNAME`) e com no máximo 150 caracteres após `Trim()` (`218` — `PUTUSERCARDASYNC_CORESERVICE_400_INVALID_NICKNAME`).
  - `expire_at`: Data válida estritamente futura (`expireAt.Date > DateTime.Today`) (`219` — `PUTUSERCARDASYNC_CORESERVICE_400_INVALID_EXPIRE_AT`).
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `PutUserCardResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 223,
      "message": "User bank card updated successfully."
    }
  }
  ```
- **Respostas:**
  - `200 OK`: Cartão atualizado com sucesso (`223` — `PUTUSERCARDASYNC_CORESERVICE_200_UPDATED`).
  - `400 Bad Request`: Erro de validação (`214`–`219`) ou falha na atualização (`222` — `PUTUSERCARDASYNC_CORESERVICE_400_NOT_UPDATED`).
  - `404 Not Found`: Usuário não encontrado (`220` — `PUTUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND`) ou cartão ativo não pertencente ao usuário (`221` — `PUTUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Cards)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as PutUserCardValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant CardModel as UserBankCardModel
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: PUT /api/public/v1/User/bank-card (Bearer Token + PutUserCardRequest)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: PutUserCard(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload ou Claim Inválidos (214..219)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Payload Válido
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (220)
            Service -->> Controller: 404 NotFound (PUTUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ CardModel: GetUserBankCardByIdAndUserIdAsync(request.Id, user.Id)
            CardModel ->>+ DB: SELECT FROM accounts.user_bank_card WHERE id = @id AND user_id = @userId AND active = true
            DB -->>- CardModel: UserBankCardEntity / null
            CardModel -->>- Service: UserBankCardEntity / null

            alt Cartão Ativo Não Encontrado (221)
                Service -->> Controller: 404 NotFound (PUTUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Cartão Ativo Encontrado
                Service ->>+ CardModel: UpdateUserBankCardAsync(existingCard.Id, user.Id, cardUserName.Trim(), expireAt)
                CardModel ->>+ DB: UPDATE accounts.user_bank_card SET name, expired_at, updated_at WHERE id AND user_id AND active = true
                DB -->>- CardModel: rowsAffected
                CardModel -->>- Service: bool (rowsAffected > 0)

                alt Nenhuma Linha Atualizada (222)
                    Service -->> Controller: 400 BadRequest (PUTUSERCARDASYNC_CORESERVICE_400_NOT_UPDATED)
                    Controller -->> Client: 400 BadRequest
                else Atualização Concluída (223)
                    Service -->>- Controller: 200 OK (PutUserCardResponse code=223)
                    Controller -->>- Client: 200 OK (ResponseApiSucess)
                end
            end
        end
    end
```

---

### 8.5. `PATCH /api/public/v1/User/goal`
Atualiza parcialmente uma meta financeira ativa do usuário na tabela `goals.goals`, preservando `active = true` (sem inativação), aplicando teto percentual (`1..100`) quando `is_percent = true` e verificando unicidade de nome entre metas ativas do usuário.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição (`PatchUserGoalRequest` — atualização parcial):**
  ```json
  {
    "id": 4,
    "name": "Reserva de Emergência Atualizada",
    "description": "Meta revisada para 12 meses de despesas",
    "amount": 35000,
    "is_percent": false,
    "expire_at": "2028-12-31T23:59:59Z"
  }
  ```
- **Regras de Validação e Domínio (`PatchUserGoalValidatorAsync` + `CoreUserService`):**
  - `email` (JWT): Obrigatório (`224`) e válido (`225`).
  - `id`: Obrigatório e maior que zero (`226` — `PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_ID`).
  - **Atualização Parcial Obrigatória:** Pelo menos um campo mutável (`name`, `description`, `amount`, `expire_at`, `is_percent`) deve ser informado (`227` — `PATCHUSERGOALASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE`).
  - `name` (opcional): Quando informado, não vazio (`228`) e entre 2 e 99 caracteres após `Trim()` (`229`). Se alterado, não pode colidir com outra meta ativa do usuário (`236` — `PATCHUSERGOALASYNC_CORESERVICE_400_GOAL_ALREADY_EXIST`).
  - `description` (opcional): Máximo de 255 caracteres (`230`).
  - `amount` (opcional): Maior que zero (`231`).
  - **Teto Percentual Efetivo:** Combinando valores informados e persistidos (`effectiveIsPercent` e `effectiveAmount`), se `effectiveIsPercent == true` e `effectiveAmount > 100`, retorna `400 Bad Request` (`232` — `PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_PERCENT_AMOUNT`).
  - `expire_at` (opcional): Data estritamente futura (`expireAt.Date > DateTime.Today`) (`233`).
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `PatchUserGoalResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 238,
      "message": "User goal updated successfully."
    }
  }
  ```
- **Respostas:**
  - `200 OK`: Meta atualizada (`238` — `PATCHUSERGOALASYNC_CORESERVICE_200_UPDATED`).
  - `400 Bad Request`: Validação (`224`–`233`), nome duplicado (`236`) ou erro na persistência (`237`).
  - `404 Not Found`: Usuário (`234`) ou meta ativa do usuário (`235`) não encontrada.

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Budget)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as PatchUserGoalValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant GoalModel as GoalModel
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: PATCH /api/public/v1/User/goal (Bearer Token + PatchUserGoalRequest)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: PatchUserGoal(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload Inválido ou Sem Campos (224..231, 233)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Payload Válido
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (234)
            Service -->> Controller: 404 NotFound (PATCHUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ GoalModel: GetGoalValidByIdAndUserIdAsync(request.Id, user.Id)
            GoalModel ->>+ DB: SELECT FROM goals.goals WHERE id = @id AND user_id = @userId AND active = true
            DB -->>- GoalModel: GoalEntity / null
            GoalModel -->>- Service: GoalEntity / null

            alt Meta Ativa Não Encontrada (235)
                Service -->> Controller: 404 NotFound (PATCHUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Meta Ativa Encontrada
                alt effectiveIsPercent e effectiveAmount acima de 100 (232)
                    Service -->> Controller: 400 BadRequest (PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_PERCENT_AMOUNT)
                    Controller -->> Client: 400 BadRequest
                else Percentual ou Valor Válido
                    opt Nome alterado em relação ao registro atual
                        Service ->>+ GoalModel: GetGoalValidByUserAndNameExcludingIdAsync(user.Id, effectiveName, existingGoal.Id)
                        GoalModel ->>+ DB: SELECT FROM goals.goals WHERE user_id = @userId AND active = true AND name = @name AND id != @id
                        DB -->>- GoalModel: GoalEntity / null
                        GoalModel -->>- Service: GoalEntity / null
                    end

                    alt Nome Duplicado em Meta Ativa (236)
                        Service -->> Controller: 400 BadRequest (PATCHUSERGOALASYNC_CORESERVICE_400_GOAL_ALREADY_EXIST)
                        Controller -->> Client: 400 BadRequest
                    else Nome Disponível
                        Service ->>+ GoalModel: UpdateGoalAsync(id, userId, name, description, amount, isPercent, expireAt)
                        GoalModel ->>+ DB: UPDATE goals.goals SET name, description, amount, is_percent, expire_at, updated_at WHERE id AND user_id AND active = true
                        DB -->>- GoalModel: rowsAffected
                        GoalModel -->>- Service: bool (rowsAffected > 0)

                        alt Nenhuma Linha Atualizada (237)
                            Service -->> Controller: 400 BadRequest (PATCHUSERGOALASYNC_CORESERVICE_400_NOT_UPDATED)
                            Controller -->> Client: 400 BadRequest
                        else Atualização Concluída (238)
                            Service -->>- Controller: 200 OK (PatchUserGoalResponse code=238)
                            Controller -->>- Client: 200 OK (ResponseApiSucess)
                        end
                    end
                end
            end
        end
    end
```

---

### 8.6. `PATCH /api/public/v1/User/category`
Atualiza parcialmente uma categoria ativa do usuário na tabela `goals.category`, mantendo exclusividade estrita (XOR) entre `goal` e `parent_category`, validação de posse pelo usuário autenticado, bloqueio de autorreferência e detecção de ciclos na árvore hierárquica, preservando `active = true`.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição (`PatchUserCategoryRequest` — atualização parcial):**
  ```json
  {
    "id": 7,
    "name": "Supermercado e Feira",
    "description": "Compras recorrentes de alimentação",
    "goal": 4
  }
  ```
- **Regras de Validação e Domínio (`PatchUserCategoryValidatorAsync` + `CoreUserService.ResolveCategoryRelationAsync`):**
  - `email` (JWT): Obrigatório (`239`) e válido (`240`).
  - `id`: Maior que zero (`241`).
  - **Atualização Parcial Obrigatória:** Pelo menos um campo entre `name`, `description`, `goal` ou `parent_category` deve ser informado (`242` — `PATCHUSERCATEGORYASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE`).
  - `name` (opcional): Não vazio (`243`), 2–99 caracteres após `Trim()` (`244`) e único entre categorias ativas do usuário (`255` — `PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ALREADY_EXIST`).
  - `description` (opcional): Máximo de 255 caracteres (`245`).
  - `goal` e `parent_category` (opcionais): Quando informados, devem ser `>= 0` (`246`, `247`).
  - **Exclusividade Mútua (XOR):** Não é permitido informar `goal > 0` e `parent_category > 0` simultaneamente, nem limpar ambos via `0` deixando a categoria órfã (`248` — `PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_HAVE_ONE_GOAL_OR_PARENT`).
  - **Troca de Vínculo Automática:** Informar `goal > 0` valida posse da meta (`253` — `404 GOAL_NOT_FOUND`) e zera `parent_category = null`; informar `parent_category > 0` bloqueia autorreferência (`249` — `400 SELF_PARENT_NOT_ALLOWED`), valida posse da categoria pai (`254` — `404 PARENT_CATEGORY_NOT_FOUND`), verifica ciclos ancestrais em consulta única via `GetActiveCategoryParentMapByUserIdAsync` + `HasCircularParent` (`250` — `400 CIRCULAR_PARENT_NOT_ALLOWED`) e zera `goal_id = null`.
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `PatchUserCategoryResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 257,
      "message": "User category updated successfully."
    }
  }
  ```
- **Respostas:**
  - `200 OK`: Categoria atualizada (`257` — `PATCHUSERCATEGORYASYNC_CORESERVICE_200_UPDATED`).
  - `400 Bad Request`: Validação (`239`–`248`), autorreferência (`249`), ciclo hierárquico (`250`), nome duplicado (`255`) ou falha de atualização (`256`).
  - `404 Not Found`: Usuário (`251`), categoria alvo (`252`), meta informada (`253`) ou categoria pai informada (`254`) não encontrada.

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Categories)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as PatchUserCategoryValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant CategoryModel as CategoryModel
        participant GoalModel as GoalModel
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: PATCH /api/public/v1/User/category (Bearer Token + PatchUserCategoryRequest)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: PatchUserCategory(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload Inválido ou Ambos goal e parent_category positivos (239..248)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Payload Válido
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (251)
            Service -->> Controller: 404 NotFound (PATCHUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ CategoryModel: GetCategoryValidByIdAndUserIdAsync(request.Id, user.Id)
            CategoryModel ->>+ DB: SELECT FROM goals.category WHERE id = @id AND user_id = @userId AND active = true
            DB -->>- CategoryModel: CategoryEntity / null
            CategoryModel -->>- Service: CategoryEntity / null

            alt Categoria Ativa Não Encontrada (252)
                Service -->> Controller: 404 NotFound (PATCHUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Categoria Ativa Encontrada
                opt Nome alterado em relação ao registro atual
                    Service ->>+ CategoryModel: GetCategoryValidByNameAndUserIdExcludingIdAsync(effectiveName, user.Id, existingCategory.Id)
                    CategoryModel ->>+ DB: SELECT FROM goals.category WHERE user_id = @userId AND active = true AND name = @name AND id != @id
                    DB -->>- CategoryModel: CategoryEntity / null
                    CategoryModel -->>- Service: CategoryEntity / null
                end

                alt Nome Duplicado (255)
                    Service -->> Controller: 400 BadRequest (PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ALREADY_EXIST)
                    Controller -->> Client: 400 BadRequest
                else Nome Disponível - ResolveCategoryRelationAsync
                    alt request.Goal maior que zero
                        Service ->>+ GoalModel: GetGoalValidByIdAndUserIdAsync(request.Goal, user.Id)
                        GoalModel ->>+ DB: SELECT FROM goals.goals WHERE id = @goalId AND user_id = @userId AND active = true
                        DB -->>- GoalModel: GoalEntity / null
                        GoalModel -->>- Service: GoalEntity / null
                    else request.ParentCategory maior que zero
                        Service ->>+ CategoryModel: GetCategoryValidByIdAndUserIdAsync(request.ParentCategory, user.Id)
                        CategoryModel ->>+ DB: SELECT FROM goals.category WHERE id = @parentId AND user_id = @userId AND active = true
                        DB -->>- CategoryModel: CategoryEntity / null
                        CategoryModel -->>- Service: CategoryEntity / null
                        Service ->>+ CategoryModel: GetActiveCategoryParentMapByUserIdAsync(user.Id)
                        CategoryModel ->>+ DB: SELECT id, parent_category FROM goals.category WHERE user_id = @userId AND active = true
                        DB -->>- CategoryModel: Dictionary~int, int?~
                        CategoryModel -->>- Service: parentMap
                        Service ->> Service: HasCircularParent(categoryId, parentId, parentMap)
                    end

                    alt Violação de Vínculo, Posse, Autorreferência ou Ciclo (248..250, 253..254)
                        Service -->> Controller: 400 BadRequest ou 404 NotFound (ResponseApiError)
                        Controller -->> Client: 400 ou 404
                    else Vínculo Válido e Acíclico
                        Service ->>+ CategoryModel: UpdateCategoryAsync(id, userId, name, description, goalId, parentCategory)
                        CategoryModel ->>+ DB: UPDATE goals.category SET name, description, goal_id, parent_category, updated_at WHERE id AND user_id AND active = true
                        DB -->>- CategoryModel: rowsAffected
                        CategoryModel -->>- Service: bool (rowsAffected > 0)

                        alt Nenhuma Linha Atualizada (256)
                            Service -->> Controller: 400 BadRequest (PATCHUSERCATEGORYASYNC_CORESERVICE_400_NOT_UPDATED)
                            Controller -->> Client: 400 BadRequest
                        else Atualização Concluída (257)
                            Service -->>- Controller: 200 OK (PatchUserCategoryResponse code=257)
                            Controller -->>- Client: 200 OK (ResponseApiSucess)
                        end
                    end
                end
            end
        end
    end
```

---

## 🏦 2. Endpoints Públicos de Bancos (`/api/public/v1/Bank`)

Controlador dedicado a consultas do catálogo público de instituições financeiras e seus cartões disponíveis.

### 9. `GET /api/public/v1/Bank`
Retorna uma lista paginada de instituições financeiras cadastradas no sistema (`accounts.bank`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta:**
  - `page`: Número da página (padrão: 1).
  - `page_size`: Quantidade de itens por página (padrão: 10).
- **Respostas:**
  - `200 OK`: Retorna `ResponsePaginationBase<GetBanksResponse>`.

---

### 10. `GET /api/public/v1/Bank/card`
Consulta o catálogo de cartões de banco filtrado por parâmetros.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta:**
  - `page`: Número da página.
  - `page_size`: Quantidade de itens por página.
  - `bank_id`: Identificador do banco.
  - `card_type`: Tipo de cartão.
  - `flag`: Bandeira do cartão.
- **Respostas:**
  - `200 OK`: Retorna `ResponsePaginationBase<BankCardView>`.

---

## 💳 3. Endpoints Públicos de Cartões (`/api/public/v1/Card`)

Controlador responsável pela consulta de metadados de cartões (tipos e bandeiras).

### 11. `GET /api/public/v1/Card/type`
Retorna os tipos de cartão cadastrados no sistema (`Crédito`, `Débito`, `Múltiplo`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta:** `page`, `page_size`.
- **Respostas:**
  - `200 OK`: Retorna `ResponsePaginationBase<GetCardTypeResponse>`.

---

### 12. `GET /api/public/v1/Card/flag`
Retorna as bandeiras de cartão cadastradas (`Visa`, `Mastercard`, `Elo`, `Amex`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta:** `page`, `page_size`.
- **Respostas:**
  - `200 OK`: Retorna `ResponsePaginationBase<GetCardFlagResponse>`.

---

## 🔒 4. Endpoints Privados / Administrativos (`/api/private/v1/Bank`)

Controlador reservado a operações administrativas para expansão do catálogo global de bancos e cartões.

### 13. `POST /api/private/v1/Bank`
Cadastra uma nova instituição financeira no catálogo global (`accounts.bank`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição:**
  ```json
  {
    "name": "Nubank",
    "bank_type": 1
  }
  ```
- **Respostas:**
  - `200 OK`: Banco criado com sucesso (`accounts.bank`).
  - `400 Bad Request`: Banco já existente ou tipo inválido.

---

### 14. `POST /api/private/v1/Bank/card`
Cadastra um novo produto de cartão no catálogo global do sistema (`accounts.bank_card`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição:**
  ```json
  {
    "bank_id": 2,
    "card_type": 1,
    "name": "Itaú Personnalité Black",
    "flag": "Mastercard"
  }
  ```
- **Respostas:**
  - `200 OK`: Cartão cadastrado no catálogo (`accounts.bank_card`).
  - `404 Not Found`: Banco, Tipo de cartão ou Bandeira não encontrada.

---

## 🛠️ 5. Endpoints de Infraestrutura (`/api/admin/v1/HealthCheck`)

Verifica a saúde do serviço Core e a conectividade com os nós do cluster de banco de dados.

### 15. `GET /api/admin/v1/HealthCheck`
Verifica se o servidor Core está ativo e respondendo.

- **Autorização:** Acesso livre (`[AllowAnonymous]`).
- **Respostas:**
  - `200 OK`: Retorna `{"message": "Alive"}`.

---

### 16. `GET /api/admin/v1/HealthCheck/pgsql:main-node`
Valida conectividade com o nó Master do PostgreSQL (`CoreOrigin`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Respostas:**
  - `200 OK`: Retorna resultado da consulta `select 1 as test_mainNode`.
  - `400 Bad Request`: Falha na comunicação com o banco primário.

---

### 17. `GET /api/admin/v1/HealthCheck/pgsql:replica-node`
Valida conectividade com o nó Réplica do PostgreSQL (`CoreReplica`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Respostas:**
  - `200 OK`: Retorna resultado da consulta `select 1 as test_replicaNode`.
  - `400 Bad Request`: Falha na comunicação com a réplica de leitura.

---

## 💸 6. Endpoints Públicos de Pagamentos e Transações (`/api/public/v1/Payment`)

Controlador dedicado ao lançamento e consulta de transações financeiras do usuário (`payment.transaction`) e seus domínios auxiliares (`status`, `type`, `scheduler`, `situation`).

### 18. `POST /api/public/v1/Payment`
Registra uma nova transação financeira (`payment.transaction`) vinculada ao usuário autenticado, classificando sua situação (`Entrada` ou `Saida`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição:**
  ```json
  {
    "name": "Salário Mensal",
    "description": "Crédito folha de pagamento",
    "transaction_status": 2,
    "transaction_type": 2,
    "transaction_situation": 1,
    "categorie": 1,
    "pay_date": "2026-11-12T00:00:00Z",
    "amount": 5500,
    "card": null,
    "bank": 1,
    "scheduler": null
  }
  ```
- **Regras de Validação (`PostPaymentTransactionValidatorAsync`):**
  - `name`, `description` e `category_name`: Obrigatórios (não nulos e não vazios).
  - `amount`: Obrigatório e maior que `0` (`> 0`). Caso a situação da transação seja `Saida` (`EnumTransactionSituation.SAIDA`), o `PaymentService` converte automaticamente o valor para negativo (`request.Amount = request.Amount * -1`) antes de persistir no banco.
  - `transaction_status`: Obrigatório e `> 0`.
  - `transaction_type`: Obrigatório e `> 0`.
  - `transaction_situation`: Obrigatório e `>= 1` (`1 = Entrada`, `2 = Saida`, mapeados em `EnumTransactionSituation`).
  - `bank`: Obrigatório e `>= 0`.
  - `card`: Opcional (`>= 0`, consultado na base apenas quando `> 0`).
  - `scheduler`: Opcional (`>= 0`, consultado na base apenas quando `> 0`).
- **Respostas:**
  - `201 Created`: Transação registrada com sucesso (`POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS`).
  - `400 Bad Request`: Violação de validação nos campos obrigatórios.
  - `404 Not Found`: Usuário, Categoria, Status, Tipo, Situação (`POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SITUATION_NOT_FOUND`), Banco, Cartão ou Agendador não encontrado.

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend)
    box Application Layer (Core)
        participant Controller as PaymentController
        participant Validator as PostPaymentTransactionValidatorAsync
        participant Service as PaymentService
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant CategoryModel as CategoryModel
        participant StatusModel as TransactionStatusModel
        participant TypeModel as TransactionTypeModel
        participant SituationModel as TransactionSituationModel
        participant TxModel as TransactionModel
        participant DB as PostgreSQL (payment / goals / accounts)
    end

    Client ->>+ Controller: POST /api/public/v1/Payment (JWT + PostPaymentTransactionRequest)
    Controller ->>+ Service: PostPaymentTransaction(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload Inválido
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Payload Válido
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        Service ->>+ CategoryModel: GetCategoryValidByNameAndUserId(categoryName, userId)
        CategoryModel ->>+ DB: SELECT FROM goals.category
        DB -->>- CategoryModel: CategoryEntity / null
        CategoryModel -->>- Service: CategoryEntity / null

        Service ->>+ StatusModel: GetTransactionStatusByIdAsync(transactionStatus)
        StatusModel ->>+ DB: SELECT FROM payment.transaction_status
        DB -->>- StatusModel: TransactionStatusEntity / null
        StatusModel -->>- Service: TransactionStatusEntity / null

        Service ->>+ TypeModel: GetTransactionTypeByIdAsync(transactionType)
        TypeModel ->>+ DB: SELECT FROM payment.transaction_type
        DB -->>- TypeModel: TransactionTypeEntity / null
        TypeModel -->>- Service: TransactionTypeEntity / null

        Service ->>+ SituationModel: GetTransactionSituationByIdAsync(transactionSituation)
        SituationModel ->>+ DB: SELECT FROM payment.transaction_situation WHERE id = @id AND active = true
        DB -->>- SituationModel: TransactionSituationEntity / null
        SituationModel -->>- Service: TransactionSituationEntity / null

        alt Situação da Transação Não Encontrada
            Service -->> Controller: 404 NotFound (SITUATION_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Domínios Validados (e Banco/Cartão/Scheduler verificados)
            opt situation.Name == "Saida" (EnumTransactionSituation.SAIDA)
                Service ->> Service: request.Amount = request.Amount * -1
            end
            Service ->>+ TxModel: CreatePaymentTransaction(...)
            TxModel ->>+ DB: INSERT INTO payment.transaction
            DB -->>- TxModel: TransactionEntity
            TxModel -->>- Service: TransactionEntity
            Service -->>- Controller: 201 Created (POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS)
            Controller -->>- Client: 201 Created (ResponseApiSucess)
        end
    end
```

---

### 19. `GET /api/public/v1/Payment`
Retorna a lista paginada de transações financeiras do usuário autenticado com suporte a múltiplos filtros combinados, incluindo filtro por situação (`transaction_situation_id`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta (Query Params):**
  - `page` (`int`, padrão: `1`): Número da página.
  - `page_size` (`int`, padrão: `10`): Quantidade de itens por página.
  - `transaction_status_id` (`int?`): Filtro por status da transação.
  - `transaction_type_id` (`int?`): Filtro por tipo da transação.
  - `transaction_situation_id` (`int?`): Filtro por situação da transação (`Entrada` / `Saida`).
  - `categorie_id` (`int?`): Filtro por categoria.
  - `pay_date` (`DateTime?`): Filtro por data de pagamento.
  - `card_id` (`int?`): Filtro por cartão do usuário.
  - `bank_id` (`int?`): Filtro por banco do usuário.
  - `scheduler_id` (`int?`): Filtro por recorrência.
  - `created_at` (`DateTime?`): Filtro por data de criação.
- **Respostas:**
  - `200 OK`: Retorna `ResponsePaginationBase<GetPaymentTransactionAsyncResponse>` contendo `id`, `name`, `description`, `status`, `type`, `situation`, `categorie`, `pay_date`, `amount`, `card`, `bank`, `scheduler`, `created_at`.

---

### 20. `GET /api/public/v1/Payment/situation`
Retorna a lista paginada de situações de transação (`Entrada`, `Saida`) cadastradas na tabela `payment.transaction_situation`.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta (Query Params):**
  - `page` (`int`, padrão: `1`): Número da página (`> 0`).
  - `page_size` (`int`, padrão: `10`): Quantidade de itens por página (`1..100`).
  - `active` (`bool`, padrão: `true`): Filtra situações ativas ou inativas.
- **Respostas:**
  - `200 OK`: Retorna `ResponsePaginationBase<GetPaymentTransactionSituationAsyncResponse>` (`GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_200_SUCESS`).
  - `400 Bad Request`: Parâmetros de paginação inválidos (`GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_400_INVALID_REQUEST`).
  - `404 Not Found`: Nenhuma situação encontrada (`GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_404_SITUATIONS_NOT_FOUND`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend)
    box Application Layer (Core)
        participant Controller as PaymentController
        participant Validator as GetPaymentTransactionSituationValidatorAsync
        participant Service as PaymentService
    end
    box Data Access Layer
        participant SituationModel as TransactionSituationModel
        participant DB as PostgreSQL (CoreReplica - payment)
    end

    Client ->>+ Controller: GET /api/public/v1/Payment/situation?page=1&page_size=10&active=true
    Controller ->>+ Service: GetPaymentTransactionSituation(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Paginação Inválida
        Service -->> Controller: 400 BadRequest (INVALID_REQUEST)
        Controller -->> Client: 400 BadRequest
    else Paginação Válida
        Service ->>+ SituationModel: GetTransactionSituationAsync(page, pageSize, active)
        SituationModel ->>+ DB: SELECT id, name, description, active, count(*) over() FROM payment.transaction_situation
        DB -->>- SituationModel: List<TransactionSituationView>
        SituationModel -->>- Service: Tuple(items, totalRecords)

        alt Nenhum Registro Encontrado (totalRecords == 0)
            Service -->> Controller: 404 NotFound (SITUATIONS_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Registros Encontrados
            Service -->>- Controller: 200 OK (ResponsePaginationBase)
            Controller -->>- Client: 200 OK (ResponseApiSucess)
        end
    end
```

---

### 21. `GET /api/public/v1/Payment/status`, `/type` e `/scheduler`
Endpoints auxiliares de metadados de transações:
- **`GET /api/public/v1/Payment/status`**: Lista paginada de status (`payment.transaction_status`).
- **`GET /api/public/v1/Payment/type`**: Lista paginada de tipos (`payment.transaction_type`).
- **`GET /api/public/v1/Payment/scheduler`**: Lista paginada de agendadores (`payment.scheduler_type`).

---

### 22. `PATCH /api/public/v1/Payment`
Atualiza parcialmente uma transação financeira existente do usuário autenticado na tabela `payment.transaction`, validando propriedade de todos os vínculos, suportando limpeza explícita de cartão (`card: 0`) e recorrência (`scheduler: 0`), e recalculando automaticamente o sinal contábil do valor (`amount`) conforme a situação (`Entrada` positiva / `Saida` negativa).

- **Headers:** `Authorization: Bearer <token_jwt>` (claim `email` extraída via `JsonWebTokenService`)
- **Corpo da Requisição (`PatchPaymentTransactionRequest` — atualização parcial com 11 campos opcionais):**
  ```json
  {
    "id": "b7c9c2e1-4c7d-4e5a-9b8f-2a1d3e4f5a6b",
    "name": "Supermercado do Mês",
    "description": "Compra revisada com itens de higiene",
    "transaction_status": 2,
    "transaction_situation": 2,
    "transaction_type": 1,
    "category_name": "Supermercado",
    "pay_date": "2026-12-10T12:00:00Z",
    "amount": 425.75,
    "bank": 1,
    "card": 0,
    "scheduler": 0
  }
  ```
- **Regras de Validação e Domínio (`PatchPaymentTransactionValidatorAsync` + `PaymentService.PatchPaymentTransaction`):**
  - `email` (JWT): Obrigatório (`258`) e válido (`259`).
  - `id`: UUID obrigatório diferente de `Guid.Empty` (`260` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID`).
  - **Atualização Parcial Obrigatória:** Pelo menos um dos 11 campos opcionais (`transaction_status`, `transaction_situation`, `category_name`, `pay_date`, `amount`, `bank`, `card`, `transaction_type`, `scheduler`, `name`, `description`) deve ser informado (`261` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE`).
  - `transaction_status`, `transaction_situation`, `transaction_type`, `bank` (opcionais): Quando informados, devem ser `> 0` (`262`, `263`, `264`, `265`).
  - `card` e `scheduler` (opcionais): Quando informados, devem ser `>= 0` (`266`, `267`). O valor **`0`** remove o vínculo gravando `NULL` (`card_id = null` / `scheduler_id = null`). Para `card > 0`, o serviço realiza busca dupla em `UserBankCardModel`: primeiro por `user_bank_card.id` (`GetUserBankCardByIdAndUserIdAsync`) e, em fallback, por `card_id` (`GetUserBankCardByCardIdAndUserId`).
  - `amount` (opcional): Quando informado, deve ser `>= 0.01` (`268`). Sempre que `amount` **ou** `transaction_situation` for alterado, o serviço usa `Math.Abs(request.Amount ?? existingTransaction.Amount)` e aplica sinal negativo (`* -1`) quando a situação efetiva for `Saida` ou sinal positivo quando for `Entrada`.
  - `name` (opcional): Não vazio (`269`) e máximo de 150 caracteres (`270`).
  - `description` (opcional): Máximo de 255 caracteres (`271`).
  - `category_name` (opcional): Não vazio (`272`) e máximo de 150 caracteres (`273`).
  - `pay_date` (opcional): Data válida posterior a `1900-01-01` (`274`).
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `PatchPaymentTransactionResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 285,
      "message": "Payment transaction updated successfully."
    }
  }
  ```
- **Respostas:**
  - `200 OK`: Transação atualizada com sucesso (`285` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED`).
  - `400 Bad Request`: Violação de validação (`258`–`274`) ou erro ao atualizar registro (`284` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NOT_UPDATED`).
  - `404 Not Found`: Usuário (`275`), Transação do usuário (`276`), Banco do usuário (`277`), Cartão do usuário (`278`), Tipo (`279`), Status (`280`), Agendador (`281`), Categoria (`282`) ou Situação (`283`) não encontrado.

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Transactions)
    box Application Layer (Core)
        participant Controller as PaymentController
        participant JwtService as JsonWebTokenService
        participant Service as PaymentService
        participant Validator as PatchPaymentTransactionValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant TxModel as TransactionModel
        participant DomainModels as Models Auxiliares (Bank, Card, Type, Status, Scheduler, Category, Situation)
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: PATCH /api/public/v1/Payment (Bearer Token + PatchPaymentTransactionRequest)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: PatchPaymentTransaction(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload Inválido ou Sem Campos (258..274)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Payload Válido
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (275)
            Service -->> Controller: 404 NotFound (PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ TxModel: GetPaymentTransactionByIdAndUserIdAsync(request.Id, user.Id)
            TxModel ->>+ DB: SELECT FROM payment.transaction WHERE id = @id AND user_id = @userId
            DB -->>- TxModel: TransactionEntity / null
            TxModel -->>- Service: TransactionEntity / null

            alt Transação Não Encontrada para o Usuário (276)
                Service -->> Controller: 404 NotFound (PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Transação Encontrada
                opt Campos de Domínio Informados (Bank, Card, Type, Status, Scheduler, Category, Situation)
                    Service ->>+ DomainModels: Valida vínculos informados (card=0 e scheduler=0 limpam FK para null; card positivo usa busca dupla id / card_id)
                    DomainModels ->>+ DB: SELECT nas tabelas accounts / goals / payment (CoreReplica)
                    DB -->>- DomainModels: Entidades / null
                    DomainModels -->>- Service: Entidades resolvidas ou ausência
                end

                alt Algum Vínculo Informado Não Encontrado (277..283)
                    Service -->> Controller: 404 NotFound (ResponseApiError)
                    Controller -->> Client: 404 NotFound
                else Todos os Vínculos Validados
                    opt request.Amount ou request.TransactionSituation informados
                        Service ->> Service: Recalcula magnitude = Math.Abs(...) e aplica sinal negativo para Saida ou positivo para Entrada
                    end
                    Service ->>+ TxModel: UpdatePaymentTransactionAsync(id, userId, effectiveFields...)
                    TxModel ->>+ DB: UPDATE payment.transaction SET campos, updated_at WHERE id = @id AND user_id = @userId
                    DB -->>- TxModel: rowsAffected
                    TxModel -->>- Service: bool (rowsAffected > 0)

                    alt Nenhuma Linha Atualizada (284)
                        Service -->> Controller: 400 BadRequest (PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NOT_UPDATED)
                        Controller -->> Client: 400 BadRequest
                    else Atualização Concluída (285)
                        Service -->>- Controller: 200 OK (PatchPaymentTransactionResponse code=285)
                        Controller -->>- Client: 200 OK (ResponseApiSucess)
                    end
                end
            end
        end
    end
```
