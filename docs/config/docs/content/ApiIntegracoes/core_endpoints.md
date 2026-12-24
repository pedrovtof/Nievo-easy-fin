# Endpoints de Usuário, Bancos, Cartões, Metas, Categorias e Pagamentos (Core Service)

O Monólito `NievoEasyFin.Core` (`.NET 11`, porta container `8080` / porta local dev `5203`, prefixo de entrada Kong `/core`) gerencia as entidades do domínio financeiro, incluindo instituições bancárias, contas do usuário, cartões de crédito/débito, planejamento de metas, hierarquia de categorias orçamentárias e transações de pagamento (`payment`).

Seguindo os princípios **SOLID** (em especial o Princípio da Responsabilidade Única - *SRP* e o Princípio da Segregação de Interfaces - *ISP*) e as convenções de design de **APIs RESTful**, os serviços e controllers foram desacoplados em contratos granulares:
- **`UserController`** (`/api/public/v1/User`): Consome `ICoreUserService` para gerenciar recursos vinculados diretamente ao usuário logado (perfil, contas bancárias, cartões, metas e categorias).
- **`PaymentController`** (`/api/public/v1/Payment`): Consome `IPaymentService` para gerenciar lançamentos financeiros (`payment.transaction`), status (`payment.transaction_status`), tipos (`payment.transaction_type`), agendadores (`payment.scheduler_type`) e situações de fluxo de caixa (`payment.transaction_situation` — `Entrada` / `Saida`).
- **`BankController` (Público)** (`/api/public/v1/Bank`): Consome `IPublicBankService` para consulta do catálogo de instituições financeiras e produtos bancários.
- **`CardController`** (`/api/public/v1/Card`): Consome `ICardService` para consulta de tipos e bandeiras de cartões.
- **`BankController` (Privado)** (`/api/private/v1/Bank`): Consome `IPrivateBankService` para operações administrativas de cadastro de bancos e cartões no catálogo global.
- **`HealthCheckController`** (`/api/admin/v1/HealthCheck`): Verificações de integridade de nós de banco de dados e serviço.

> **Padronização de Envelopes e `EnumErrosApi`:** Todos os endpoints do Core retornam `ResponseApiSucess` (`{ "success": true, "data": ..., "code": [<enumId>] }`) ou `ResponseApiError` (`{ "error": true, "messages": [...], "errors": N, "code": [<enumId>, ...] }`). Falhas de model binding (`356`), validação sem código mapeado (`357`), JWT (`358`/`359`) e exceções internas (`360`) são interceptadas por `ApiResponsePipelineExtensions` (consulte [Envelopes de Resposta e Pipeline Global](padrao_respostas_enum_id.md)).

---

## 🔢 0. Enumeradores Tipados de Domínio (`NievoEasyFin.Application.Interfaces.Enum`)

Os contratos de entrada do Core utilizam enumeradores tipados alinhados aos IDs explícitos semeados pelas migrações Alembic:

| Enumerador | Tabela de Domínio | Valores / IDs Mapeados |
| :--- | :--- | :--- |
| **`EnumBankType`** | `accounts.bank_type` | `1=TRADICIONAL`, `2=DIGITAL`, `3=CORRETORA`, `4=CARTEIRA_DIGITAL`, `5=CONTA_GLOBAL`, `6=BENEFICIOS` |
| **`EnumBankCardType`** | `accounts.bank_card_type` | `1=CREDITO`, `2=DEBITO`, `3=MULTIPLO`, `4=PRE_PAGO`, `5=BENEFICIOS` |
| **`EnumBankCardFlag`** | `accounts.bank_card_flag` | `1=VISA`, `2=MASTERCARD`, `3=AMERICAN_EXPRESS`, `4=ELO`, `5=HIPERCARD`, `6=DINERS_CLUB`, `7=DISCOVER`, `8=JCB`, `9=AURA`, `10=CABAL`, `11=UNIONPAY`, `12=SOROCRED`, `13=BANRICOMPRAS` |
| **`EnumTransactionStatus`** | `payment.transaction_status` | `1=EFETIVADO`, `2=PENDENTE`, `3=AGENDADO`, `4=ATRASADO`, `5=CANCELADO`, `6=ESTORNADO` |
| **`EnumTransactionType`** | `payment.transaction_type` | `1=PIX`, `2=CARTAO_DE_CREDITO`, `3=CARTAO_DE_DEBITO`, `4=BOLETO`, `5=TRANSFERENCIA_BANCARIA`, `6=DINHEIRO`, `7=CARTEIRA_DIGITAL`, `8=VALE_BENEFICIO`, `9=REEMBOLSO`, `10=CONTESTACAO`, `11=ASSINATURA` |
| **`EnumTransactionSituation`** | `payment.transaction_situation` | `1=ENTRADA` (valor positivo), `2=SAIDA` (valor convertido para negativo) |
| **`EnumSchedulerType`** | `payment.scheduler_type` | **`0=DEFAULT`** (`[Description("Default")]`, valor sentinela para omitir no `POST` ou limpar no `PATCH` gravando `scheduler_id = NULL`), `1=DIARIO`, `2=SEMANAL`, `3=QUINZENAL`, `4=MENSAL`, `5=BIMESTRAL`, `6=TRIMESTRAL`, `7=SEMESTRAL`, `8=ANUAL` |

---

## 👤 1. Endpoints do Usuário (`/api/public/v1/User`)

Estes endpoints exigem o cabeçalho `Authorization: Bearer <token_jwt>` contendo a claim de e-mail do usuário autenticado.

### 1. `POST /api/public/v1/User/banks`
Vincula uma conta bancária ao usuário logado (`accounts.user_bank`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição (`PostUserBanksRequest`):**
  ```json
  {
    "bank_name": "Itaú Unibanco",
    "bank_type": 1,
    "nickname": "Minha Conta Principal"
  }
  ```
- **Regras de Validação (`PostUserBanksValidatorAsync`):**
  - `bank_type` (`EnumBankType`): Obrigatório, `>= 1` (`79` — `POSTUSERBANKSASYNC_CORESERVICE_400_INVALID_BANKTYPE`).
  - `bank_name`: Obrigatório e não vazio (`80` — `POSTUSERBANKSASYNC_CORESERVICE_400_EMPTY_BANK_NAME`).
  - `email` (JWT): Obrigatório (`81` — `POSTUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL`) e formato válido (`82` — `POSTUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL`).
  - `nickname` (`string?`): Opcional.
- **Respostas:**
  - `200 OK`: Vínculo criado com sucesso (`86` — `POSTUSERBANKSASYNC_CORESERVICE_200_CREATED`).
  - `400 Bad Request`: Erro de validação (`79`–`82`) ou vínculo já cadastrado para este usuário (`85` — `POSTUSERBANKSASYNC_CORESERVICE_400_ALREADY_EXISTS_USER_BANK`).
  - `404 Not Found`: Usuário (`83` — `POSTUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND`) ou Banco (`84` — `POSTUSERBANKSASYNC_CORESERVICE_400_BANK_NOT_FOUND`) não encontrado.

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as PostUserBanksValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant BankCache as AuthDbCacheService / BankModel
        participant UserBankModel as UserBankModel
        participant DB as PostgreSQL / Redis
    end

    Client ->>+ Controller: POST /api/public/v1/User/banks (Bearer Token + PostUserBanksRequest)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->>+ Service: PostUserBanks(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload Inválido (79..82)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Payload Válido
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (83)
            Service -->> Controller: 404 NotFound (POSTUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ BankCache: GetBankByNameAndTypeAsync(bankName, (int)bankType)
            BankCache ->>+ DB: Consulta Redis ou accounts.bank
            DB -->>- BankCache: BankEntity / null
            BankCache -->>- Service: BankEntity / null

            alt Banco Não Encontrado (84)
                Service -->> Controller: 404 NotFound (POSTUSERBANKSASYNC_CORESERVICE_400_BANK_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Banco Encontrado
                Service ->>+ UserBankModel: GetUserBankByUserAndBankAsync(user.Id, bank.Id)
                UserBankModel ->>+ DB: SELECT FROM accounts.user_bank
                DB -->>- UserBankModel: UserBankEntity / null
                UserBankModel -->>- Service: UserBankEntity / null

                alt Conta Já Vinculada (85)
                    Service -->> Controller: 400 BadRequest (POSTUSERBANKSASYNC_CORESERVICE_400_ALREADY_EXISTS_USER_BANK)
                    Controller -->> Client: 400 BadRequest
                else Vínculo Disponível
                    Service ->>+ UserBankModel: CreateUserBankAsync(user.Id, nickname, bank.Id)
                    UserBankModel ->>+ DB: INSERT INTO accounts.user_bank
                    DB -->>- UserBankModel: UserBankEntity
                    UserBankModel -->>- Service: UserBankEntity
                    Service -->>- Controller: 200 OK (86 CREATED)
                    Controller -->>- Client: 200 OK (ResponseApiSucess)
                end
            end
        end
    end
```

---

### 2. `GET /api/public/v1/User/banks`
Retorna a lista paginada de contas bancárias vinculadas ao usuário logado.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta (Query Params):**
  - `page`: Número da página (padrão: 1).
  - `page_size`: Quantidade de itens por página (padrão: 10).
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `ResponsePaginationBase<GetUserBanksResponse>` e `code: [333]` (`GETUSERBANKSASYNC_CORESERVICE_200_SUCCESS`).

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
  - `200 OK`: Retorna `ResponseApiSucess` com `ResponsePaginationBase<GetUserBankCardResponse>` e `code: [334]` (`GETUSERCARDASYNC_CORESERVICE_200_SUCCESS`).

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
  - `200 OK`: Retorna `ResponseApiSucess` com `ResponsePaginationBase<UserGoalView>` contendo itens com `id`, `name`, `description`, `active`, `amount`, `is_percent`, `expire_at`, `created_at`, `updated_at` e `code: [335]` (`GETUSERGOALASYNC_CORESERVICE_200_SUCCESS`).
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
  - `200 OK`: Retorna `ResponseApiSucess` com `ResponsePaginationBase<UserCategoryView>` contendo itens com `id`, `name`, `description`, `active`, `parent_category`, `goal_name`, `goal_description`, `created_at`, `updated_at` e `code: [336]` (`GETUSERCATEGORYASYNC_CORESERVICE_200_SUCCESS`).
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
    "success": true,
    "data": {
      "email": "demo@nievo.com",
      "name": "Mock User",
      "phone": 11987654321,
      "status": "ACTIVE"
    },
    "code": [337]
  }
  ```
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` contendo `GetUserDetailsResponse` (`email`, `name`, `phone`, `status`) e `code: [337]` (`GETUSERDETAILSASYNC_CORESERVICE_200_SUCCESS`).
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
        +DeleteUserBanks(authorization: string, request: DeleteUserBanksRequest) Task~IActionResult~
        +DeleteUserCard(authorization: string, request: DeleteUserCardRequest) Task~IActionResult~
        +DeleteUserGoal(authorization: string, request: DeleteUserGoalRequest) Task~IActionResult~
        +DeleteUserCategory(authorization: string, request: DeleteUserCategoryRequest) Task~IActionResult~
    }

    class ICoreUserService {
        <<interface>>
        +GetUserDetails(request: GetUserDetailsRequest) Task~IActionResult~
        +PatchUser(request: PatchUserRequest) Task~IActionResult~
        +PutUserBanks(request: PutUserBanksRequest) Task~IActionResult~
        +PutUserCard(request: PutUserCardRequest) Task~IActionResult~
        +PatchUserGoal(request: PatchUserGoalRequest) Task~IActionResult~
        +PatchUserCategory(request: PatchUserCategoryRequest) Task~IActionResult~
        +DeleteUserBanks(request: DeleteUserBanksRequest) Task~IActionResult~
        +DeleteUserCard(request: DeleteUserCardRequest) Task~IActionResult~
        +DeleteUserGoal(request: DeleteUserGoalRequest) Task~IActionResult~
        +DeleteUserCategory(request: DeleteUserCategoryRequest) Task~IActionResult~
    }

    class CoreUserService {
        <<service>>
        -UserModel _userModel
        -TransactionModel _transactionModel
        +GetUserDetails(request: GetUserDetailsRequest) Task~IActionResult~
        +PatchUser(request: PatchUserRequest) Task~IActionResult~
        +PutUserBanks(request: PutUserBanksRequest) Task~IActionResult~
        +PutUserCard(request: PutUserCardRequest) Task~IActionResult~
        +PatchUserGoal(request: PatchUserGoalRequest) Task~IActionResult~
        +PatchUserCategory(request: PatchUserCategoryRequest) Task~IActionResult~
        +DeleteUserBanks(request: DeleteUserBanksRequest) Task~IActionResult~
        +DeleteUserCard(request: DeleteUserCardRequest) Task~IActionResult~
        +DeleteUserGoal(request: DeleteUserGoalRequest) Task~IActionResult~
        +DeleteUserCategory(request: DeleteUserCategoryRequest) Task~IActionResult~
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
    },
    "code": [213]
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
Atualiza o apelido (`name`) e a data de expiração (`expired_at`) de um cartão bancário ativo da carteira do usuário na tabela `accounts.user_bank_card`, utilizando busca estrita pela chave primária `accounts.user_bank_card.id` (`GetUserBankCardByIdAndUserIdAsync` com `.AsNoTracking()`, sem fallback para `card_id` e sem alterar as tabelas de catálogo `accounts.bank_card` ou `accounts.bank`), preservando `active = true` (sem inativação) e atualizando `updated_at`.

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
    },
    "code": [223]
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
            CardModel ->>+ DB: SELECT AsNoTracking() FROM accounts.user_bank_card WHERE id = @id AND user_id = @userId AND active = true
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
    },
    "code": [238]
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
    },
    "code": [257]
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

### 8.7. `DELETE /api/public/v1/User/banks`
Inativa (remoção lógica com `active = false` e `updated_at = DateTime.Now`) **apenas 1 conta bancária ativa** do usuário autenticado selecionada de forma determinística (`existingUserBanks.OrderBy(x => x.Id).First()`) pelo apelido (`bank_name` -> `accounts.user_bank.nick_name`), preservando demais contas ativas mesmo em caso de `nick_name` duplicado. Antes de inativar cartões, verifica em `CoreOrigin` (`HasActiveUserBankByUserAndBankAsync`) se o usuário ainda possui outra conta ativa para o mesmo `bank_id`: somente quando não houver outra conta ativa é que os cartões ativos do usuário para aquele `bank_id` (`accounts.user_bank_card`) são inativados em lote; caso contrário, os cartões compartilhados são preservados. Em seguida, cancela todas as transações não canceladas vinculadas à conta inativada (`bank_id == userBankId`, incluindo transações diretas com `card_id = NULL`) ou aos cartões efetivamente inativados (`transaction_status_id = 5 / CANCELADO`). Nunca altera tabelas de catálogo (`accounts.bank`, `accounts.bank_card`).

- **Headers:** `Authorization: Bearer <token_jwt>` (claim `email` extraída via `JsonWebTokenService`)
- **Parâmetros de Consulta (`DeleteUserBanksRequest` — `[FromQuery]`):**
  - `bank_name` (`string`, obrigatório): Apelido (`nick_name`) da conta bancária ativa do usuário a remover (após `Trim()`, não vazio e com no máximo 150 caracteres).
- **Regras de Validação (`DeleteUserBanksValidatorAsync`):**
  - `email` (JWT): Obrigatório (`286` — `DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL`) e formato válido (`287` — `DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL`).
  - `bank_name`: Não vazio ou composto apenas de espaços (`288` — `DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_BANK_NAME`) e com tamanho `<= 150` caracteres após `Trim()` (`289` — `DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_NAME`).
- **Regras de Domínio (Inativação Determinística e Preservação de Cartões Compartilhados):**
  - Seleciona deterministicamente uma única conta alvo (`OrderBy(x => x.Id).First()`) e executa `UserBankModel.InactivateUserBanksByIdAsync(user.Id, userBankId)`.
  - Consulta `UserBankModel.HasActiveUserBankByUserAndBankAsync(user.Id, bankId)` em `CoreOrigin`; apenas quando retorna `false` coleta os cartões ativos via `UserBankCardModel.GetActiveUserBankCardIdsByUserAndBankIdsAsync(user.Id, bankId)` e inativa em lote via `InactivateUserBankCardsByIdsAsync`.
  - Cancela transações via `TransactionModel.CancelTransactionsByUserBankOrCardIdsAsync(user.Id, userBankId, inactivatedCardIds)` cobrindo `x.BankId == userBankId || (x.CardId.HasValue && userBankCardIds.Contains(x.CardId.Value))`.
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `DeleteUserBanksResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 293,
      "message": "User bank account removed successfully."
    },
    "code": [293]
  }
  ```
- **Respostas:**
  - `200 OK`: Conta bancária alvo inativada e cascata condicional aplicada (`293` — `DELETEUSERBANKSASYNC_CORESERVICE_200_DELETED`).
  - `400 Bad Request`: Erro de validação (`286`–`289`) ou falha ao inativar registro (`292` — `DELETEUSERBANKSASYNC_CORESERVICE_400_NOT_DELETED`).
  - `404 Not Found`: Usuário não encontrado (`290` — `DELETEUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND`) ou conta ativa com o apelido informado não encontrada para o usuário (`291` — `DELETEUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Banks)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as DeleteUserBanksValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant UserBankModel as UserBankModel
        participant CardModel as UserBankCardModel
        participant TxModel as TransactionModel
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: DELETE /api/public/v1/User/banks?bank_name=... (Bearer Token)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: DeleteUserBanks(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Parâmetros ou Claim Inválidos (286..289)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Parâmetros Válidos
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (290)
            Service -->> Controller: 404 NotFound (DELETEUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ UserBankModel: GetActiveUserBanksByUserAndNickNameAsync(user.Id, bankName.Trim())
            UserBankModel ->>+ DB: SELECT AsNoTracking() FROM accounts.user_bank WHERE user_id AND nick_name AND active = true
            DB -->>- UserBankModel: List~UserBankEntity~
            UserBankModel -->>- Service: existingUserBanks

            alt Nenhuma Conta Ativa Encontrada (291)
                Service -->> Controller: 404 NotFound (DELETEUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Conta Ativa Encontrada
                Service ->> Service: Seleciona 1 conta alvo determinística (OrderBy Id asc, First)
                Service ->>+ UserBankModel: InactivateUserBanksByIdAsync(user.Id, userBankId)
                UserBankModel ->>+ DB: UPDATE accounts.user_bank SET active = false, updated_at WHERE user_id AND id = @userBankId AND active = true
                DB -->>- UserBankModel: rowsAffected
                UserBankModel -->>- Service: bool (rowsAffected > 0)

                alt Nenhuma Linha Inativada (292)
                    Service -->> Controller: 400 BadRequest (DELETEUSERBANKSASYNC_CORESERVICE_400_NOT_DELETED)
                    Controller -->> Client: 400 BadRequest
                else Conta Única Inativada - Verificar Cascata Condicional
                    Service ->>+ UserBankModel: HasActiveUserBankByUserAndBankAsync(user.Id, bankId)
                    UserBankModel ->>+ DB: SELECT AsNoTracking() ANY FROM accounts.user_bank (CoreOrigin) WHERE user_id AND bank_id AND active = true
                    DB -->>- UserBankModel: bool
                    UserBankModel -->>- Service: hasAnotherActiveAccountForSameBank

                    alt Outra Conta Ativa Compartilha o Mesmo bank_id
                        Note over Service,CardModel: Preserva cartões ativos do usuário (inactivatedCardIds permanece vazio)
                    else Nenhuma Outra Conta Ativa para o Mesmo bank_id
                        Service ->>+ CardModel: GetActiveUserBankCardIdsByUserAndBankIdsAsync(user.Id, bankId)
                        CardModel ->>+ DB: SELECT id FROM accounts.user_bank_card WHERE user_id AND bank_id = @bankId AND active = true
                        DB -->>- CardModel: inactivatedCardIds
                        CardModel -->>- Service: inactivatedCardIds

                        opt Existem Cartões Ativos Vinculados
                            Service ->>+ CardModel: InactivateUserBankCardsByIdsAsync(user.Id, inactivatedCardIds)
                            CardModel ->>+ DB: UPDATE accounts.user_bank_card SET active = false, updated_at WHERE id IN @inactivatedCardIds
                            DB -->>- CardModel: rowsAffected
                            CardModel -->>- Service: count
                        end
                    end

                    Service ->>+ TxModel: CancelTransactionsByUserBankOrCardIdsAsync(user.Id, userBankId, inactivatedCardIds)
                    TxModel ->>+ DB: UPDATE payment.transaction SET transaction_status_id = 5, updated_at WHERE bank_id = @userBankId OR card_id IN @inactivatedCardIds
                    DB -->>- TxModel: rowsAffected
                    TxModel -->>- Service: count

                    Note over Service,DB: Catálogos accounts.bank e accounts.bank_card permanecem intactos
                    Service -->>- Controller: 200 OK (DeleteUserBanksResponse code=293)
                    Controller -->>- Client: 200 OK (ResponseApiSucess)
                end
            end
        end
    end
```

---

### 8.8. `DELETE /api/public/v1/User/bank-card`
Inativa (remoção lógica com `active = false` e `updated_at = DateTime.Now`) um cartão ativo da carteira do usuário (`accounts.user_bank_card`) localizado estritamente pela chave primária `accounts.user_bank_card.id` (`GetUserBankCardByIdAndUserIdAsync` com `.AsNoTracking()`, evitando remover cartão incorreto quando `id != card_id` e nunca alterando `accounts.bank_card` ou `accounts.bank`) e cancela em lote todas as transações não canceladas vinculadas a este cartão (`payment.transaction.transaction_status_id = 5 / CANCELADO`).

- **Headers:** `Authorization: Bearer <token_jwt>` (claim `email` extraída via `JsonWebTokenService`)
- **Parâmetros de Consulta (`DeleteUserCardRequest` — `[FromQuery]`):**
  - `user_bank_card_id` (`int`, obrigatório): Identificador primário do cartão em `accounts.user_bank_card` (`> 0`).
- **Regras de Validação (`DeleteUserCardValidatorAsync`):**
  - `email` (JWT): Obrigatório (`294` — `DELETEUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL`) e válido (`295` — `DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL`).
  - `user_bank_card_id`: Maior que zero (`296` — `DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_ID`).
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `DeleteUserCardResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 300,
      "message": "User bank card removed successfully."
    },
    "code": [300]
  }
  ```
- **Respostas:**
  - `200 OK`: Cartão inativado e transações vinculadas canceladas (`300` — `DELETEUSERCARDASYNC_CORESERVICE_200_DELETED`).
  - `400 Bad Request`: Erro de validação (`294`–`296`) ou falha na inativação (`299` — `DELETEUSERCARDASYNC_CORESERVICE_400_NOT_DELETED`).
  - `404 Not Found`: Usuário não encontrado (`297` — `DELETEUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND`) ou cartão ativo não pertencente ao usuário (`298` — `DELETEUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Cards)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as DeleteUserCardValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant CardModel as UserBankCardModel
        participant TxModel as TransactionModel
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: DELETE /api/public/v1/User/bank-card?user_bank_card_id=10 (Bearer Token)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: DeleteUserCard(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Parâmetros ou Claim Inválidos (294..296)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Parâmetros Válidos
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (297)
            Service -->> Controller: 404 NotFound (DELETEUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ CardModel: GetUserBankCardByIdAndUserIdAsync(request.UserBankCardId, user.Id)
            CardModel ->>+ DB: SELECT AsNoTracking() FROM accounts.user_bank_card WHERE id = @id AND user_id = @userId AND active = true
            DB -->>- CardModel: UserBankCardEntity / null
            CardModel -->>- Service: UserBankCardEntity / null

            alt Cartão Ativo Não Encontrado (298)
                Service -->> Controller: 404 NotFound (DELETEUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Cartão Ativo Encontrado
                Service ->>+ CardModel: InactivateUserBankCardAsync(existingCard.Id, user.Id)
                CardModel ->>+ DB: UPDATE accounts.user_bank_card SET active = false, updated_at WHERE id AND user_id AND active = true
                DB -->>- CardModel: rowsAffected
                CardModel -->>- Service: bool (rowsAffected > 0)

                alt Nenhuma Linha Inativada (299)
                    Service -->> Controller: 400 BadRequest (DELETEUSERCARDASYNC_CORESERVICE_400_NOT_DELETED)
                    Controller -->> Client: 400 BadRequest
                else Cartão Inativado - Cancelar Transações
                    Service ->>+ TxModel: CancelTransactionsByUserAndCardIdAsync(user.Id, existingCard.Id)
                    TxModel ->>+ DB: UPDATE payment.transaction SET transaction_status_id = 5, updated_at WHERE user_id AND card_id = @cardId AND status != 5
                    DB -->>- TxModel: rowsAffected
                    TxModel -->>- Service: count

                    Service -->>- Controller: 200 OK (DeleteUserCardResponse code=300)
                    Controller -->>- Client: 200 OK (ResponseApiSucess)
                end
            end
        end
    end
```

---

### 8.9. `DELETE /api/public/v1/User/goal`
Inativa (remoção lógica com `active = false` e `updated_at = DateTime.Now`) uma meta financeira ativa do usuário (`goals.goals`) e propaga em lote a inativação de todas as categorias diretamente vinculadas (`goal_id`) e de **toda a subárvore recursiva de subcategorias filhas** (`parent_category`) usando travessia BFS em memória sem consultas N+1. **Preserva integralmente todas as transações financeiras** existentes em `payment.transaction` (nenhuma transação é alterada ou cancelada).

- **Headers:** `Authorization: Bearer <token_jwt>` (claim `email` extraída via `JsonWebTokenService`)
- **Parâmetros de Consulta (`DeleteUserGoalRequest` — `[FromQuery]`):**
  - `id` (`int`, obrigatório): Identificador da meta financeira em `goals.goals` (`> 0`).
- **Regras de Validação (`DeleteUserGoalValidatorAsync`):**
  - `email` (JWT): Obrigatório (`301` — `DELETEUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL`) e válido (`302` — `DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_EMAIL`).
  - `id`: Maior que zero (`303` — `DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_ID`).
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `DeleteUserGoalResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 307,
      "message": "User goal removed successfully."
    },
    "code": [307]
  }
  ```
- **Respostas:**
  - `200 OK`: Meta e categorias/subcategorias vinculadas inativadas (`307` — `DELETEUSERGOALASYNC_CORESERVICE_200_DELETED`).
  - `400 Bad Request`: Erro de validação (`301`–`303`) ou falha na inativação (`306` — `DELETEUSERGOALASYNC_CORESERVICE_400_NOT_DELETED`).
  - `404 Not Found`: Usuário não encontrado (`304` — `DELETEUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND`) ou meta ativa não encontrada para o usuário (`305` — `DELETEUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Budget)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as DeleteUserGoalValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant GoalModel as GoalModel
        participant CategoryModel as CategoryModel
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: DELETE /api/public/v1/User/goal?id=4 (Bearer Token)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: DeleteUserGoal(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Parâmetros ou Claim Inválidos (301..303)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Parâmetros Válidos
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (304)
            Service -->> Controller: 404 NotFound (DELETEUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ GoalModel: GetGoalValidByIdAndUserIdAsync(request.Id, user.Id)
            GoalModel ->>+ DB: SELECT FROM goals.goals WHERE id = @id AND user_id = @userId AND active = true
            DB -->>- GoalModel: GoalEntity / null
            GoalModel -->>- Service: GoalEntity / null

            alt Meta Ativa Não Encontrada (305)
                Service -->> Controller: 404 NotFound (DELETEUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Meta Ativa Encontrada
                Service ->>+ GoalModel: InactivateGoalAsync(existingGoal.Id, user.Id)
                GoalModel ->>+ DB: UPDATE goals.goals SET active = false, updated_at WHERE id AND user_id AND active = true
                DB -->>- GoalModel: rowsAffected
                GoalModel -->>- Service: bool (rowsAffected > 0)

                alt Nenhuma Linha Inativada (306)
                    Service -->> Controller: 400 BadRequest (DELETEUSERGOALASYNC_CORESERVICE_400_NOT_DELETED)
                    Controller -->> Client: 400 BadRequest
                else Meta Inativada - Inativar Categorias em Lote
                    Service ->>+ CategoryModel: GetActiveCategoryHierarchyNodesByUserIdAsync(user.Id)
                    CategoryModel ->>+ DB: SELECT AsNoTracking() id, goal_id, parent_category FROM goals.category WHERE user_id AND active = true
                    DB -->>- CategoryModel: activeCategories
                    CategoryModel -->>- Service: activeCategories

                    opt Existem Categorias Vinculadas à Meta (goal_id == existingGoal.Id)
                        Service ->> Service: CollectCategorySubtreeIds(rootCategoryIds, activeCategories) (BFS segura contra ciclos)
                        Service ->>+ CategoryModel: InactivateCategoriesByIdsAsync(user.Id, categoryIdsToInactivate)
                        CategoryModel ->>+ DB: UPDATE goals.category SET active = false, updated_at WHERE id IN @categoryIdsToInactivate
                        DB -->>- CategoryModel: rowsAffected
                        CategoryModel -->>- Service: count
                    end

                    Note over Service,DB: Transações em payment.transaction permanecem intactas
                    Service -->>- Controller: 200 OK (DeleteUserGoalResponse code=307)
                    Controller -->>- Client: 200 OK (ResponseApiSucess)
                end
            end
        end
    end
```

---

### 8.10. `DELETE /api/public/v1/User/category`
Inativa (remoção lógica com `active = false` e `updated_at = DateTime.Now`) uma categoria ativa do usuário (`goals.category`) e **recursivamente toda a subárvore de subcategorias filhas** (`parent_category`) em lote (consulta única + travessia BFS segura contra ciclos, sem N+1). **Preserva integralmente todas as transações financeiras** vinculadas em `payment.transaction`.

- **Headers:** `Authorization: Bearer <token_jwt>` (claim `email` extraída via `JsonWebTokenService`)
- **Parâmetros de Consulta (`DeleteUserCategoryRequest` — `[FromQuery]`):**
  - `id` (`int`, obrigatório): Identificador da categoria em `goals.category` (`> 0`).
- **Regras de Validação (`DeleteUserCategoryValidatorAsync`):**
  - `email` (JWT): Obrigatório (`308` — `DELETEUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL`) e válido (`309` — `DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL`).
  - `id`: Maior que zero (`310` — `DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_ID`).
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `DeleteUserCategoryResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 314,
      "message": "User category removed successfully."
    },
    "code": [314]
  }
  ```
- **Respostas:**
  - `200 OK`: Categoria e subcategorias descendentes inativadas (`314` — `DELETEUSERCATEGORYASYNC_CORESERVICE_200_DELETED`).
  - `400 Bad Request`: Erro de validação (`308`–`310`) ou falha na inativação (`313` — `DELETEUSERCATEGORYASYNC_CORESERVICE_400_NOT_DELETED`).
  - `404 Not Found`: Usuário não encontrado (`311` — `DELETEUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND`) ou categoria ativa não encontrada para o usuário (`312` — `DELETEUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Categories)
    box Application Layer (Core)
        participant Controller as UserController
        participant JwtService as JsonWebTokenService
        participant Service as CoreUserService
        participant Validator as DeleteUserCategoryValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant CategoryModel as CategoryModel
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: DELETE /api/public/v1/User/category?id=7 (Bearer Token)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: DeleteUserCategory(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Parâmetros ou Claim Inválidos (308..310)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Parâmetros Válidos
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (311)
            Service -->> Controller: 404 NotFound (DELETEUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ CategoryModel: GetCategoryValidByIdAndUserIdAsync(request.Id, user.Id)
            CategoryModel ->>+ DB: SELECT FROM goals.category WHERE id = @id AND user_id = @userId AND active = true
            DB -->>- CategoryModel: CategoryEntity / null
            CategoryModel -->>- Service: CategoryEntity / null

            alt Categoria Ativa Não Encontrada (312)
                Service -->> Controller: 404 NotFound (DELETEUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Categoria Ativa Encontrada
                Service ->>+ CategoryModel: GetActiveCategoryHierarchyNodesByUserIdAsync(user.Id)
                CategoryModel ->>+ DB: SELECT AsNoTracking() id, goal_id, parent_category FROM goals.category WHERE user_id AND active = true
                DB -->>- CategoryModel: activeCategories
                CategoryModel -->>- Service: activeCategories

                Service ->> Service: CollectCategorySubtreeIds([existingCategory.Id], activeCategories) (BFS segura contra ciclos)
                Service ->>+ CategoryModel: InactivateCategoriesByIdsAsync(user.Id, categoryIdsToInactivate)
                CategoryModel ->>+ DB: UPDATE goals.category SET active = false, updated_at WHERE id IN @categoryIdsToInactivate
                DB -->>- CategoryModel: rowsAffected
                CategoryModel -->>- Service: rowsAffected

                alt Nenhuma Linha Inativada (313)
                    Service -->> Controller: 400 BadRequest (DELETEUSERCATEGORYASYNC_CORESERVICE_400_NOT_DELETED)
                    Controller -->> Client: 400 BadRequest
                else Subárvore Inativada (314)
                    Note over Service,DB: Transações em payment.transaction permanecem intactas
                    Service -->>- Controller: 200 OK (DeleteUserCategoryResponse code=314)
                    Controller -->>- Client: 200 OK (ResponseApiSucess)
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
  - `200 OK`: Retorna `ResponseApiSucess` com `ResponsePaginationBase<GetBanksResponse>` e `code: [329]` (`GETBANKSASYNC_CORESERVICE_200_SUCCESS`).

---

### 10. `GET /api/public/v1/Bank/card`
Consulta o catálogo paginado de cartões de banco filtrado por parâmetros opcionais tipados (`GetBankCardRequest`).

- **Headers:** `Authorization: Bearer <token_jwt>` (claim `email` extraída via `JsonWebTokenService`)
- **Parâmetros de Consulta (Query Params):**
  - `page` (`int`, padrão: `1`): Número da página (`> 0`).
  - `page_size` (`int`, padrão: `10`): Quantidade de itens por página (`1..100`).
  - `bank` (`int?`, opcional): Identificador do banco (`> 0` quando informado).
  - `card_type` (`EnumBankCardType?`, opcional): Tipo de cartão (`1=CREDITO`, `2=DEBITO`, `3=MULTIPLO`, `4=PRE_PAGO`, `5=BENEFICIOS`; validado em `GetBankCardValidatorAsync` via `Valid((int?)x)` aceitando `null` ou `> 0`).
  - `flag` (`string?`, opcional): Nome da bandeira do cartão (não vazio quando informado).
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `GetBankCardResponse` / `ResponsePaginationBase<BankCardView>` (lista vazia quando não há registros) e `code: [330]` (`GETBANKCARDASYNC_CORESERVICE_200_SUCCESS`).
  - `400 Bad Request`: Erro de validação (`108` `INVALID_PAGE`, `110` `EMPTY_EMAIL`, `111` `INVALID_EMAIL`, `112` `INVALID_BANK_ID`, `113` `INVALID_CARD_TYPE`, `114` `INVALID_CARD_FLAG`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend)
    box Application Layer (Core)
        participant Controller as BankController (Public)
        participant JwtService as JsonWebTokenService
        participant Service as BankService
        participant Validator as GetBankCardValidatorAsync
    end
    box Data Access Layer
        participant Model as BankCardModel
        participant DB as PostgreSQL (CoreReplica - accounts)
    end

    Client ->>+ Controller: GET /api/public/v1/Bank/card?page=1&page_size=10&card_type=1
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->>+ Service: GetBankCard(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult (valida CardType via Valid((int?)x))

    alt Parâmetros Inválidos (108..114)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Parâmetros Válidos
        Service ->>+ Model: GetBankCardsAsync(page, pageSize, bankId, cardType, flag)
        Model ->>+ DB: SELECT Dapper em accounts.bank_card JOIN bank, bank_card_type, bank_card_flag
        DB -->>- Model: List~BankCardView~ + Records
        Model -->>- Service: Tuple(items, itemsCount)
        Service -->>- Controller: 200 OK (GetBankCardResponse / ResponsePaginationBase)
        Controller -->>- Client: 200 OK (ResponseApiSucess)
    end
```

---

## 💳 3. Endpoints Públicos de Cartões (`/api/public/v1/Card`)

Controlador responsável pela consulta de metadados de cartões (tipos e bandeiras).

### 11. `GET /api/public/v1/Card/type`
Retorna os tipos de cartão cadastrados no sistema (`Crédito`, `Débito`, `Múltiplo`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta:** `page`, `page_size`.
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `ResponsePaginationBase<GetCardTypeResponse>` e `code: [331]` (`GETCARDTYPEASYNC_CORESERVICE_200_SUCCESS`).

---

### 12. `GET /api/public/v1/Card/flag`
Retorna as bandeiras de cartão cadastradas (`Visa`, `Mastercard`, `Elo`, `Amex`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta:** `page`, `page_size`.
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `ResponsePaginationBase<GetCardFlagResponse>` e `code: [332]` (`GETCARDFLAGASYNC_CORESERVICE_200_SUCCESS`).

---

## 🔒 4. Endpoints Privados / Administrativos (`/api/private/v1/Bank`)

Controlador reservado a operações administrativas para expansão do catálogo global de bancos e cartões.

### 13. `POST /api/private/v1/Bank`
Cadastra uma nova instituição financeira no catálogo global (`accounts.bank`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição (`PostAccountsBanksRequest`):**
  ```json
  {
    "name": "Nubank",
    "bank_type": 2
  }
  ```
- **Regras de Validação (`PostAccountsBanksValidatorAsync`):**
  - `name`: Obrigatório e não vazio (`73` — `POSTACCOUNTSBANKS_CORESERVICE_400_EMPTY_NAME`).
  - `bank_type` (`EnumBankType`): Obrigatório (`74` — `POSTACCOUNTSBANKS_CORESERVICE_400_EMPTY_BANKTYPE`) e `>= 1` (`75` — `POSTACCOUNTSBANKS_CORESERVICE_400_LESS_THAN_0_BANKTYPE`).
- **Respostas:**
  - `200 OK`: Banco criado com sucesso (`78` — `POSTACCOUNTSBANKS_CORESERVICE_200_CREATED`).
  - `400 Bad Request`: Erro de validação (`73`–`75`), banco já existente para o mesmo `name` + `bank_type` (`76` — `POSTACCOUNTSBANKS_CORESERVICE_400_BANK_ALREADY_EXISTS`) ou tipo não encontrado (`77` — `POSTACCOUNTSBANKS_CORESERVICE_400_BANKTYPE_INVALID`).

```mermaid
sequenceDiagram
    autonumber
    actor Admin as Cliente Administrativo
    box Application Layer (Core)
        participant Controller as BankController (Private)
        participant Service as BankService
        participant Validator as PostAccountsBanksValidatorAsync
    end
    box Data Access Layer
        participant Cache as AuthDbCacheService
        participant BankModel as BankModel / BankTypeModel
        participant DB as PostgreSQL (accounts) / Redis
    end

    Admin ->>+ Controller: POST /api/private/v1/Bank (Bearer Token + PostAccountsBanksRequest)
    Controller ->>+ Service: PostAccountsBanks(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload Inválido (73..75)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Admin: 400 BadRequest
    else Payload Válido
        Service ->>+ Cache: GetBankByNameAndTypeAsync(name, (int)bankType)
        Cache ->>+ DB: Consulta Redis ou accounts.bank
        DB -->>- Cache: BankEntity / null
        Cache -->>- Service: BankEntity / null

        alt Banco Já Existente (76)
            Service -->> Controller: 400 BadRequest (POSTACCOUNTSBANKS_CORESERVICE_400_BANK_ALREADY_EXISTS)
            Controller -->> Admin: 400 BadRequest
        else Banco Novo
            Service ->>+ Cache: GetBankTypeByIdAsync((int)bankType)
            Cache ->>+ DB: Consulta Redis ou accounts.bank_type
            DB -->>- Cache: BankTypeEntity / null
            Cache -->>- Service: BankTypeEntity / null

            alt Tipo de Banco Inválido (77)
                Service -->> Controller: 400 BadRequest (POSTACCOUNTSBANKS_CORESERVICE_400_BANKTYPE_INVALID)
                Controller -->> Admin: 400 BadRequest
            else Tipo Válido
                Service ->>+ BankModel: CreateBankAsync(name, (int)bankType)
                BankModel ->>+ DB: INSERT INTO accounts.bank
                DB -->>- BankModel: BankEntity
                BankModel -->>- Service: BankEntity
                Service -->>- Controller: 200 OK (78 CREATED)
                Controller -->>- Admin: 200 OK (ResponseApiSucess)
            end
        end
    end
```

---

### 14. `POST /api/private/v1/Bank/card`
Cadastra um novo produto de cartão no catálogo global do sistema (`accounts.bank_card`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição (`PostBankCardRequest`):**
  ```json
  {
    "bank_id": 2,
    "card_type": 1,
    "name": "Itaú Personnalité Black",
    "flag": "Mastercard"
  }
  ```
- **Regras de Validação (`PostBankCardValidatorAsync`):**
  - `name`: Obrigatório (`92` — `EMPTY_NAME`), tamanho entre 2 e 100 caracteres (`93` — `INVALID_NAME`).
  - `flag`: Obrigatório e não vazio (`94` — `INVALID_FLAG`), correspondendo a um nome ativo em `accounts.bank_card_flag` (`EnumBankCardFlag`).
  - `bank_id`: Obrigatório (`95` — `EMPTY_BANK_ID`) e `>= 1` (`96` — `INVALID_BANK_ID`).
  - `card_type` (`EnumBankCardType`): Obrigatório (`99` — `EMPTY_CARD_TYPE`) e `>= 1` (`100` — `INVALID_CARD_TYPE`).
- **Respostas:**
  - `200 OK`: Cartão cadastrado no catálogo (`103` — `POSTBANKCARDASYNC_CORESERVICE_200_CARD_CREATED`).
  - `400 Bad Request`: Erro de validação (`92`–`96`, `99`–`100`) ou cartão já cadastrado para o mesmo `(bank_id, card_type, name)` (`102` — `POSTBANKCARDASYNC_CORESERVICE_400_CARD_ALREADY_EXISTS`).
  - `404 Not Found`: Banco (`97` — `BANK_NOT_FOUND`), Tipo de cartão (`101` — `CARD_TYPE_NOT_FOUND`) ou Bandeira (`98` — `FLAG_NOT_FOUND`) não encontrada.

```mermaid
sequenceDiagram
    autonumber
    actor Admin as Cliente Administrativo
    box Application Layer (Core)
        participant Controller as BankController (Private)
        participant Service as BankService
        participant Validator as PostBankCardValidatorAsync
    end
    box Data Access Layer
        participant Models as BankModel / BankCardTypeModel / BankCardFlagModel / BankCardModel
        participant DB as PostgreSQL (accounts)
    end

    Admin ->>+ Controller: POST /api/private/v1/Bank/card (Bearer Token + PostBankCardRequest)
    Controller ->>+ Service: PostBankCard(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Payload Inválido (92..96, 99..100)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Admin: 400 BadRequest
    else Payload Válido
        Service ->>+ Models: Valida Bank, BankCardType ((int)cardType), duplicidade em BankCard e BankCardFlag
        Models ->>+ DB: SELECT em accounts.bank, bank_card_type, bank_card e bank_card_flag
        DB -->>- Models: Entidades / null
        Models -->>- Service: Resultado das validações

        alt Banco, Tipo ou Bandeira Não Encontrados (97, 98, 101)
            Service -->> Controller: 404 NotFound (ResponseApiError)
            Controller -->> Admin: 404 NotFound
        else Cartão Já Existente no Catálogo (102)
            Service -->> Controller: 400 BadRequest (POSTBANKCARDASYNC_CORESERVICE_400_CARD_ALREADY_EXISTS)
            Controller -->> Admin: 400 BadRequest
        else Dados Válidos
            Service ->>+ Models: CreateBankCardAsync(bankId, (int)cardType, name, flag.Id)
            Models ->>+ DB: INSERT INTO accounts.bank_card
            DB -->>- Models: BankCardEntity
            Models -->>- Service: BankCardEntity
            Service -->>- Controller: 200 OK (103 CARD_CREATED)
            Controller -->>- Admin: 200 OK (ResponseApiSucess)
        end
    end
```

---

## 🛠️ 5. Endpoints de Infraestrutura (`/api/admin/v1/HealthCheck`)

Verifica a saúde do serviço Core e a conectividade com os nós do cluster de banco de dados, retornando os envelopes padronizados `ResponseApiSucess` e `ResponseApiError` com os códigos da região `#region HealthCheck` (`351..355`).

### 15. `GET /api/admin/v1/HealthCheck`
Verifica se o servidor Core está ativo e respondendo.

- **Autorização:** Acesso livre (`[AllowAnonymous]`).
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `code: [351]` (`HEALTHCHECK_CORESERVICE_200_ALIVE`).
    ```json
    {
      "success": true,
      "data": { "message": "Alive" },
      "code": [351]
    }
    ```

---

### 16. `GET /api/admin/v1/HealthCheck/pgsql:main-node`
Valida conectividade com o nó Master do PostgreSQL (`CoreOrigin`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com resultado da consulta `select 1 as test_mainNode` e `code: [352]` (`HEALTHCHECK_CORESERVICE_200_PGSQL_MAIN_NODE_OK`).
  - `400 Bad Request`: Falha na comunicação com o banco primário (`ResponseApiError` com `code: [353]` — `HEALTHCHECK_CORESERVICE_400_PGSQL_MAIN_NODE_UNAVAILABLE`).
  - `401 Unauthorized` / `403 Forbidden`: Falha JWT (`358` / `359`).

---

### 17. `GET /api/admin/v1/HealthCheck/pgsql:replica-node`
Valida conectividade com o nó Réplica do PostgreSQL (`CoreReplica`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com resultado da consulta `select 1 as test_replicaNode` e `code: [354]` (`HEALTHCHECK_CORESERVICE_200_PGSQL_REPLICA_NODE_OK`).
  - `400 Bad Request`: Falha na comunicação com a réplica de leitura (`ResponseApiError` com `code: [355]` — `HEALTHCHECK_CORESERVICE_400_PGSQL_REPLICA_NODE_UNAVAILABLE`).
  - `401 Unauthorized` / `403 Forbidden`: Falha JWT (`358` / `359`).

```mermaid
sequenceDiagram
    autonumber
    actor Ops as Operador / Monitoramento
    box ASP.NET Core Pipeline (Core)
        participant JwtMw as JwtBearer Middleware
        participant Controller as HealthCheckController (Core)
    end
    box Infraestrutura Core
        participant PGMain as PostgreSQL (CoreOrigin)
        participant PGReplica as PostgreSQL (CoreReplica)
    end

    alt GET /api/admin/v1/HealthCheck (AllowAnonymous)
        Ops ->>+ Controller: GET /api/admin/v1/HealthCheck
        Controller -->>- Ops: 200 OK (ResponseApiSucess code [351])
    else Rotas Protegidas (Authorize)
        Ops ->>+ JwtMw: GET /pgsql:main-node ou /pgsql:replica-node (Bearer JWT)
        alt Token Ausente ou Inválido
            JwtMw -->> Ops: 401 Unauthorized (ResponseApiError code [358])
        else Acesso Negado
            JwtMw -->> Ops: 403 Forbidden (ResponseApiError code [359])
        else Token Válido
            JwtMw ->>+ Controller: Encaminha requisição administrativa
            alt Consulta Nó Principal (CoreOrigin)
                Controller ->>+ PGMain: SELECT 1 as test_mainNode (Dapper)
                PGMain -->>- Controller: dataFrame ou null
                alt Nó Principal Disponível
                    Controller -->> Ops: 200 OK (ResponseApiSucess code [352])
                else Nó Principal Indisponível
                    Controller -->> Ops: 400 Bad Request (ResponseApiError code [353])
                end
            else Consulta Nó Réplica (CoreReplica)
                Controller ->>+ PGReplica: SELECT 1 as test_replicaNode (Dapper)
                PGReplica -->>- Controller: dataFrame ou null
                alt Nó Réplica Disponível
                    Controller -->> Ops: 200 OK (ResponseApiSucess code [354])
                else Nó Réplica Indisponível
                    Controller -->> Ops: 400 Bad Request (ResponseApiError code [355])
                end
            end
            deactivate Controller
        end
        deactivate JwtMw
    end
```

---

## 💸 6. Endpoints Públicos de Pagamentos e Transações (`/api/public/v1/Payment`)

Controlador dedicado ao lançamento e consulta de transações financeiras do usuário (`payment.transaction`) e seus domínios auxiliares (`status`, `type`, `scheduler`, `situation`).

### 18. `POST /api/public/v1/Payment`
Registra uma nova transação financeira (`payment.transaction`) vinculada ao usuário autenticado, utilizando enumeradores tipados para status, tipo, situação (`Entrada` ou `Saida`) e recorrência opcional (`EnumSchedulerType?`).

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Corpo da Requisição (`PostPaymentTransactionRequest`):**
  ```json
  {
    "name": "Salário Mensal",
    "description": "Crédito folha de pagamento",
    "transaction_status": 1,
    "transaction_type": 1,
    "transaction_situation": 1,
    "category_name": "Salário",
    "pay_date": "2026-11-12T00:00:00Z",
    "amount": 5500.00,
    "card": 0,
    "bank": 1,
    "scheduler": 0
  }
  ```
- **Regras de Validação (`PostPaymentTransactionValidatorAsync`):**
  - `email` (JWT): Obrigatório (`158` — `EMPTY_EMAIL`) e formato válido (`159` — `INVALID_EMAIL`).
  - `name`, `description` e `category_name`: Obrigatórios (não nulos e não vazios; códigos `167`, `168`, `170`, `171`, `172`, `173`).
  - `pay_date`: Obrigatório (`174` — `NULL_PAYDATE`) e posterior a `1900-01-01` (`175` — `INVALID_PAYDATE`).
  - `amount` (`decimal`): Obrigatório e maior que `0.00m` (`163` — `INVALID_AMOUNT`). Quando `situation.Id == (int)EnumTransactionSituation.SAIDA`, o `PaymentService` converte automaticamente `request.Amount = request.Amount * -1` antes de persistir no banco.
  - `transaction_status` (`EnumTransactionStatus`): Obrigatório e `> 0` (`162` — `INVALID_TRANSACTION_STATUS`).
  - `transaction_type` (`EnumTransactionType`): Obrigatório e `> 0` (`164` — `INVALID_TRANSACTION_TYPE`).
  - `transaction_situation` (`EnumTransactionSituation`): Obrigatório e `>= 1` (`1 = ENTRADA`, `2 = SAIDA`; `166` — `INVALID_SITUATION`).
  - `bank`: Obrigatório e `>= 0` (`161` — `INVALID_BANK`).
  - `card`: `>= 0` (`160` — `INVALID_CARD`). Quando `0`, grava `card_id = null`. Quando `> 0`, busca o cartão ativo estritamente pela chave primária `accounts.user_bank_card.id` (`UserBankCardModel.GetUserBankCardByIdAndUserIdAsync(request.Card, user.Id)` com `.AsNoTracking()`), retornando `404` (`178` — `POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND`) se inexistente, e valida pertencimento cartão ↔ conta bancária comparando `card.BankId != bank.BankId` (`accounts.bank.id`), retornando `404` (`323` — `POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_FOR_THIS_BANK` — `"Not found any card with this identification for the user in this bank."`) se o cartão não pertencer ao banco da conta informada.
  - `scheduler` (`EnumSchedulerType?`): Opcional (`null` ou `>= 0`). Aceita **`0` (`EnumSchedulerType.DEFAULT`)** com o mesmo comportamento de `null`, gravando `scheduler_id = null` sem consultar `payment.scheduler_type`. Valores negativos (`< 0`) falham com `400 Bad Request` (`165` — `POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER` — `"Scheduler identifier must be zero or greater."`).
- **Respostas:**
  - `201 Created`: Transação registrada com sucesso (`184` — `POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS`).
  - `400 Bad Request`: Violação de validação nos campos obrigatórios ou `scheduler < 0` (`158`–`175`).
  - `404 Not Found`: Usuário (`176`), Banco do usuário (`177`), Cartão do usuário (`178`), Cartão incompatível com o banco da conta (`323` — `POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_FOR_THIS_BANK`), Tipo (`179`), Status (`180`), Agendador (`181`), Categoria (`182`) ou Situação (`183`) não encontrado.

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
        participant BankCardModels as UserBankModel / UserBankCardModel
        participant DomainModels as Models Auxiliares (Type, Status, Scheduler, Category, Situation)
        participant TxModel as TransactionModel
        participant DB as PostgreSQL (payment / goals / accounts)
    end

    Client ->>+ Controller: POST /api/public/v1/Payment (JWT + PostPaymentTransactionRequest)
    Controller ->>+ Service: PostPaymentTransaction(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult (Scheduler null ou >= DEFAULT=0)

    alt Payload Inválido (158..175)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Payload Válido
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (176)
            Service -->> Controller: 404 NotFound (USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ BankCardModels: GetUserBankByUserAndBankAsync(user.Id, request.Bank)
            BankCardModels ->>+ DB: SELECT FROM accounts.user_bank WHERE user_id AND bank_id AND active = true
            DB -->>- BankCardModels: UserBankEntity / null
            BankCardModels -->>- Service: bank

            alt Banco do Usuário Não Encontrado (177)
                Service -->> Controller: 404 NotFound (BANK_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Banco Encontrado
                opt request.Card maior que zero
                    Service ->>+ BankCardModels: GetUserBankCardByIdAndUserIdAsync(request.Card, user.Id)
                    BankCardModels ->>+ DB: SELECT AsNoTracking() FROM accounts.user_bank_card WHERE id = @card AND user_id AND active = true
                    DB -->>- BankCardModels: UserBankCardEntity / null
                    BankCardModels -->>- Service: card
                end

                alt Cartão Não Encontrado (178) ou card.BankId diferente de bank.BankId (323)
                    Service -->> Controller: 404 NotFound (178 USER_CARD_NOT_FOUND ou 323 USER_CARD_NOT_FOUND_FOR_THIS_BANK)
                    Controller -->> Client: 404 NotFound
                else Cartão Omitido ou Compatível com o Banco
                    Service ->>+ DomainModels: Valida Type, Status, Scheduler (se != null e != DEFAULT), Category e Situation
                    DomainModels ->>+ DB: SELECT em payment / goals (CoreReplica)
                    DB -->>- DomainModels: Entidades / null
                    DomainModels -->>- Service: Entidades resolvidas ou ausência

                    alt Algum Vínculo Auxiliar Não Encontrado (179..183)
                        Service -->> Controller: 404 NotFound (ResponseApiError)
                        Controller -->> Client: 404 NotFound
                    else Todos os Domínios Validados
                        opt situation.Id == (int)EnumTransactionSituation.SAIDA
                            Service ->> Service: request.Amount = request.Amount * -1
                        end
                        Service ->>+ TxModel: CreatePaymentTransaction(..., card?.Id, bank.Id, scheduler?.Id, situation.Id)
                        TxModel ->>+ DB: INSERT INTO payment.transaction (scheduler_id = NULL se null ou DEFAULT=0)
                        DB -->>- TxModel: TransactionEntity
                        TxModel -->>- Service: TransactionEntity
                        Service -->>- Controller: 201 Created (184 POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS)
                        Controller -->>- Client: 201 Created (ResponseApiSucess)
                    end
                end
            end
        end
    end
```

---

### 19. `GET /api/public/v1/Payment`
Retorna a lista paginada de transações financeiras do usuário autenticado com suporte a múltiplos filtros combinados tipados (`GetPaymentTransactionRequest`).

- **Headers:** `Authorization: Bearer <token_jwt>` (claim `email` extraída via `JsonWebTokenService`)
- **Parâmetros de Consulta (Query Params):**
  - `page` (`int`, padrão: `1`): Número da página (`> 0`; `191` — `GETPAYMENTTRANSACTION_CORESERVICE_400_INVALID_PAGE`).
  - `page_size` (`int`, padrão: `10`): Quantidade de itens por página (`1..50`; `192` — `GETPAYMENTTRANSACTION_CORESERVICE_400_INVALID_PAGESIZE`).
  - `user_bank_card` (`int?`, opcional): Filtro pelo `id` do cartão vinculado ao usuário (`accounts.user_bank_card`).
  - `scheduler_exists` (`bool?`, opcional): `true` retorna apenas transações com `scheduler_id IS NOT NULL`; `false` retorna apenas transações com `scheduler_id IS NULL`.
  - `transaction_status_id` (`EnumTransactionStatus?`, opcional): Filtro por status da transação (`1..6`).
  - `transaction_type_id` (`EnumTransactionType?`, opcional): Filtro por tipo da transação (`1..11`).
  - `transaction_situation_id` (`EnumTransactionSituation?`, opcional): Filtro por situação da transação (`1=ENTRADA`, `2=SAIDA`).
  - `category` (`int?`, opcional): Filtro pelo `id` da categoria (`goals.category`).
  - `pay_date_start` (`DateTime?`, opcional): Data inicial (`t.pay_date >= @payDateStart`).
  - `pay_date_end` (`DateTime?`, opcional): Data final (`t.pay_date <= @payDateEnd`).
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `ResponsePaginationBase<GetPaymentTransactionAsyncResponse>` contendo `id`, `name`, `description`, `amount`, `cron_tab`, `status`, `type`, `category`, `pay_date`, `user_card_name`, `user_bank_nick_name`, `bank_name`, `situation`, `created_at` e `code: [341]` (`GETPAYMENTTRANSACTION_CORESERVICE_200_SUCCESS`). Transações canceladas (`status = "Cancelado"`, `transaction_status_id = 5`) continuam sendo retornadas normalmente para histórico e auditoria.
  - `400 Bad Request`: Paginação inválida (`191`, `192`).
  - `404 Not Found`: Usuário não encontrado (`193` — `GETPAYMENTTRANSACTION_CORESERVICE_404_USER_NOT_FOUND`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend)
    box Application Layer (Core)
        participant Controller as PaymentController
        participant JwtService as JsonWebTokenService
        participant Service as PaymentService
        participant Validator as GetPaymentTransactionValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant TxModel as TransactionModel
        participant DB as PostgreSQL (AuthReplica / CoreReplica)
    end

    Client ->>+ Controller: GET /api/public/v1/Payment?page=1&page_size=10&transaction_status_id=1
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->>+ Service: GetPaymentTransaction(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult (page > 0, page_size 1..50)

    alt Paginação Inválida (191..192)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Paginação Válida
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (193)
            Service -->> Controller: 404 NotFound (GETPAYMENTTRANSACTION_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ TxModel: GetPaymentTransactionAsync(..., EnumTransactionStatus?, EnumTransactionType?, EnumTransactionSituation?)
            TxModel ->>+ DB: SELECT Dapper em payment.transaction com filtros opcionais tipados
            DB -->>- TxModel: List~TransactionView~ + Records
            TxModel -->>- Service: Tuple(transactions, records)
            Service -->>- Controller: 200 OK (ResponsePaginationBase)
            Controller -->>- Client: 200 OK (ResponseApiSucess)
        end
    end
```

---

### 20. `GET /api/public/v1/Payment/situation`
Retorna a lista paginada de situações de transação (`Entrada`, `Saida`) cadastradas na tabela `payment.transaction_situation`.

- **Headers:** `Authorization: Bearer <token_jwt>`
- **Parâmetros de Consulta (Query Params):**
  - `page` (`int`, padrão: `1`): Número da página (`> 0`; `194` — `GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_400_INVALID_PAGE`).
  - `page_size` (`int`, padrão: `10`): Quantidade de itens por página (`1..50`; `195` — `GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_400_INVALID_PAGESIZE`).
- **Respostas:**
  - `200 OK`: Retorna `ResponseApiSucess` com `ResponsePaginationBase<GetPaymentTransactionSituationAsyncResponse>` (inclusive lista vazia quando sem registros) e `code: [342]` (`GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_200_SUCCESS`).
  - `400 Bad Request`: Parâmetros de paginação inválidos (`194`, `195`).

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

    Client ->>+ Controller: GET /api/public/v1/Payment/situation?page=1&page_size=10
    Controller ->>+ Service: GetPaymentTransactionSituation(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Paginação Inválida (194, 195)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Paginação Válida
        Service ->>+ SituationModel: GetTransactionSituationAsync(page, pageSize)
        SituationModel ->>+ DB: SELECT id, name, description, active, count(*) over() FROM payment.transaction_situation
        DB -->>- SituationModel: List~TransactionSituationView~
        SituationModel -->>- Service: Tuple(items, totalRecords)
        Service -->>- Controller: 200 OK (ResponsePaginationBase + code [342])
        Controller -->>- Client: 200 OK (ResponseApiSucess)
    end
```

---

### 21. `GET /api/public/v1/Payment/status`, `/type` e `/scheduler`
Endpoints auxiliares de metadados de transações (todos retornam `ResponseApiSucess` com `ResponsePaginationBase` e seu respectivo código `EnumErrosApi`):
- **`GET /api/public/v1/Payment/status`**: Lista paginada de status (`payment.transaction_status`) — `code: [338]` (`GETPAYMENTTRANSACTIONSTATUS_CORESERVICE_200_SUCCESS`).
- **`GET /api/public/v1/Payment/type`**: Lista paginada de tipos (`payment.transaction_type`) — `code: [339]` (`GETPAYMENTTRANSACTIONTYPE_CORESERVICE_200_SUCCESS`).
- **`GET /api/public/v1/Payment/scheduler`**: Lista paginada de agendadores (`payment.scheduler_type`) — `code: [340]` (`GETPAYMENTSCHEDULER_CORESERVICE_200_SUCCESS`).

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
  - **Estabilidade Numérica (`261`):** O validator não aplica mais a checagem `NO_FIELDS_TO_UPDATE` (todos os 11 campos de atualização são opcionais). O membro `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE` permanece na posição `261` de `EnumErrosApi` estritamente para estabilidade numérica, preservando `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED = 285`.
  - `transaction_status` (`EnumTransactionStatus?`), `transaction_situation` (`EnumTransactionSituation?`), `transaction_type` (`EnumTransactionType?`) e `bank` (`int?`): Quando informados, devem ser `> 0` (`262`, `263`, `264`, `265`).
  - `card` (`int?`) e `scheduler` (`EnumSchedulerType?`): Quando informados, devem ser `>= 0` (`266` — `"Card identifier must be zero or greater."`; `267` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER` — `"Scheduler identifier must be greater than -1."`). O valor **`0`** (`EnumSchedulerType.DEFAULT` para `scheduler`) remove o vínculo gravando `NULL` (`card_id = null` / `scheduler_id = null`), permitindo trocar `bank` e desvincular `card` simultaneamente.
  - **Consistência Cartão ↔ Conta Bancária (`324` e `325`):**
    - Quando `request.Bank` é informado **sem** `request.Card` e a transação já possui `existingTransaction.CardId`: consulta o cartão salvo estritamente via `UserBankCardModel.GetUserBankCardByIdAndUserIdAsync(existingTransaction.CardId.Value, user.Id)`; se o cartão não existir ou estiver inativo, retorna `404 Not Found` (`324` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANKCARD_NOT_FOUND` — `"Not found a valid bank for the transaction card."`); se `existingCard.BankId != bank.BankId`, retorna `404 Not Found` (`325` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK` — `"Not found any card with this identification and bank for the user."`).
    - Quando `request.Card > 0`: busca o cartão ativo estritamente pela PK `accounts.user_bank_card.id` (`UserBankCardModel.GetUserBankCardByIdAndUserIdAsync(request.Card.Value, user.Id)` com `.AsNoTracking()`, sem fallback para `card_id`; `404` / `278` se não encontrado) e valida contra o banco efetivo — compara `card.BankId != bank.BankId` quando `request.Bank` foi informado, ou carrega a conta ativa da transação via `UserBankModel.GetUserBankByIdAndUserIdAsync(existingTransaction.BankId.Value, user.Id)` e verifica `existingUserBank == null || card.BankId != existingUserBank.BankId`, retornando `404 Not Found` (`325` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK`) em caso de divergência ou conta inativa/ausente.
  - `amount` (`decimal?`): Quando informado, deve ser `>= 0.01` (`268`). Sempre que `amount` **ou** `transaction_situation` for alterado, o serviço usa `Math.Abs(request.Amount ?? existingTransaction.Amount)` e aplica sinal negativo (`* -1`) quando a situação efetiva for `Saida` ou sinal positivo quando for `Entrada`.
  - `name` (`string?`, opcional via `When(x => x.Name != null)`): Quando enviado, não pode ser vazio ou composto apenas de espaços (`269` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_NAME`) e deve ter no máximo 150 caracteres após `Trim()` (`270` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_NAME`).
  - `description` (`string?`, opcional via `When(x => x.Description != null)`): Quando enviada, bloqueia qualquer texto acima de 255 caracteres inclusive espaços em branco (`x.Length <= 255`, `271` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_DESCRIPTION`).
  - `category_name` (`string?`, opcional via `When(x => x.CategoryName != null)`): Quando enviado, rejeita vazio ou apenas espaços antes de qualquer I/O com `400 Bad Request` (`272` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_CATEGORY`) e limita a 150 caracteres após `Trim()` (`273` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CATEGORY`).
  - `pay_date` (`DateTime?`): Aceita `null` ou data válida posterior a `1900-01-01` (`274` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_PAYDATE`).
  - **Leitura Desconectada na Réplica:** `TransactionModel.GetPaymentTransactionByIdAndUserIdAsync`, `UserBankModel.GetUserBankByIdAndUserIdAsync` e `UserBankCardModel.GetUserBankCardByIdAndUserIdAsync` utilizam `.AsNoTracking()` ao consultar `CoreReplica`, evitando sobrecarga do change tracker antes do `ExecuteUpdateAsync` em `CoreOrigin`.
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `PatchPaymentTransactionResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 285,
      "message": "Payment transaction updated successfully."
    },
    "code": [285]
  }
  ```
- **Respostas:**
  - `200 OK`: Transação atualizada com sucesso (`285` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED`).
  - `400 Bad Request`: Violação de validação (`258`–`260`, `262`–`274`) ou erro ao atualizar registro (`284` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NOT_UPDATED`).
  - `404 Not Found`: Usuário (`275`), Transação do usuário (`276`), Banco do usuário (`277`), Cartão do usuário (`278`), Cartão salvo inativo/ausente ao trocar conta (`324` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANKCARD_NOT_FOUND`), Cartão incompatível com o banco efetivo ou conta da transação inativa (`325` — `PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK`), Tipo (`279`), Status (`280`), Agendador (`281`), Categoria (`282`) ou Situação (`283`) não encontrado.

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
        participant BankCardModels as UserBankModel / UserBankCardModel
        participant DomainModels as Models Auxiliares (Type, Status, Scheduler, Category, Situation)
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: PATCH /api/public/v1/Payment (Bearer Token + PatchPaymentTransactionRequest)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: PatchPaymentTransaction(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult (enums tipados, strings validadas antes de I/O)

    alt Payload Inválido (258..260, 262..274)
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
            TxModel ->>+ DB: SELECT AsNoTracking() FROM payment.transaction WHERE id = @id AND user_id = @userId
            DB -->>- TxModel: TransactionEntity / null
            TxModel -->>- Service: TransactionEntity / null

            alt Transação Não Encontrada para o Usuário (276)
                Service -->> Controller: 404 NotFound (PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Transação Encontrada
                opt request.Bank informado
                    Service ->>+ BankCardModels: GetUserBankByUserAndBankAsync(user.Id, request.Bank)
                    BankCardModels ->>+ DB: SELECT FROM accounts.user_bank WHERE user_id AND bank_id AND active = true
                    DB -->>- BankCardModels: UserBankEntity / null
                    BankCardModels -->>- Service: bank
                    opt request.Card ausente e existingTransaction.CardId preenchido
                        Service ->>+ BankCardModels: GetUserBankCardByIdAndUserIdAsync(existingTransaction.CardId, user.Id)
                        BankCardModels ->>+ DB: SELECT AsNoTracking() FROM accounts.user_bank_card WHERE id AND user_id AND active = true
                        DB -->>- BankCardModels: UserBankCardEntity / null
                        BankCardModels -->>- Service: existingCard (valida existingCard != null [324] e existingCard.BankId == bank.BankId [325])
                    end
                end

                opt request.Card informado (0 limpa card_id; positivo busca por PK e valida banco efetivo)
                    Service ->>+ BankCardModels: GetUserBankCardByIdAndUserIdAsync(request.Card, user.Id) e GetUserBankByIdAndUserIdAsync se request.Bank ausente
                    BankCardModels ->>+ DB: SELECT AsNoTracking() em accounts.user_bank_card / accounts.user_bank (CoreReplica)
                    DB -->>- BankCardModels: card / existingUserBank
                    BankCardModels -->>- Service: valida card != null [278] e card.BankId == effectiveBank.BankId [325]
                end

                alt Erro de Conta ou Compatibilidade Cartão ↔ Banco (277, 278, 324, 325)
                    Service -->> Controller: 404 NotFound (ResponseApiError)
                    Controller -->> Client: 404 NotFound
                else Conta e Cartão Consistentes
                    opt Demais Campos Informados (Type, Status, Scheduler, Category, Situation)
                        Service ->>+ DomainModels: Valida vínculos informados (scheduler=DEFAULT(0) limpa para null)
                        DomainModels ->>+ DB: SELECT nas tabelas goals / payment (CoreReplica)
                        DB -->>- DomainModels: Entidades / null
                        DomainModels -->>- Service: Entidades resolvidas ou ausência
                    end

                    alt Algum Vínculo Auxiliar Não Encontrado (279..283)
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
    end
```

---

### 23. `DELETE /api/public/v1/Payment`
Cancela uma transação financeira existente do usuário autenticado na tabela `payment.transaction` atualizando `transaction_status_id = 5` (`EnumTransactionStatus.CANCELADO`) e `updated_at = DateTime.Now` (sem remoção física e sem exigir coluna `active`). Transações já canceladas são rejeitadas com `400 Bad Request`, e a listagem `GET /api/public/v1/Payment` continua exibindo normalmente os registros com status `Cancelado`.

- **Headers:** `Authorization: Bearer <token_jwt>` (claim `email` extraída via `JsonWebTokenService`)
- **Parâmetros de Consulta (`DeletePaymentTransactionRequest` — `[FromQuery]`):**
  - `id` (`Guid`, obrigatório): UUID não vazio da transação financeira em `payment.transaction`.
- **Regras de Validação e Domínio (`DeletePaymentTransactionValidatorAsync` + `PaymentService.DeletePaymentTransaction`):**
  - `email` (JWT): Obrigatório (`315` — `DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL`) e válido (`316` — `DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL`).
  - `id`: UUID obrigatório diferente de `Guid.Empty` (`317` — `DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID`).
  - **Bloqueio de Duplo Cancelamento:** Se a transação encontrada já estiver com `transaction_status_id == (int)EnumTransactionStatus.CANCELADO` (`5`), retorna `400 Bad Request` (`320` — `DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_ALREADY_CANCELLED` — `"This payment transaction is already cancelled."`).
- **Exemplo de Resposta (`200 OK` — `ResponseApiSucess` + `DeletePaymentTransactionResponse`):**
  ```json
  {
    "success": true,
    "data": {
      "code": 322,
      "message": "Payment transaction cancelled successfully."
    },
    "code": [322]
  }
  ```
- **Respostas:**
  - `200 OK`: Transação cancelada com sucesso (`322` — `DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_200_DELETED`).
  - `400 Bad Request`: Erro de validação (`315`–`317`), transação já cancelada (`320` — `DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_ALREADY_CANCELLED`) ou falha ao atualizar status (`321` — `DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NOT_DELETED`).
  - `404 Not Found`: Usuário não encontrado (`318` — `DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND`) ou transação não encontrada para o usuário (`319` — `DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND`).

```mermaid
sequenceDiagram
    autonumber
    actor Client as Cliente (Frontend - Transactions)
    box Application Layer (Core)
        participant Controller as PaymentController
        participant JwtService as JsonWebTokenService
        participant Service as PaymentService
        participant Validator as DeletePaymentTransactionValidatorAsync
    end
    box Data Access Layer
        participant UserModel as UserModel
        participant TxModel as TransactionModel
        participant DB as PostgreSQL (AuthReplica / CoreReplica / CoreOrigin)
    end

    Client ->>+ Controller: DELETE /api/public/v1/Payment?id=UUID (Bearer Token)
    Controller ->>+ JwtService: GetClaimValue(authorization, "email")
    JwtService -->>- Controller: email
    Controller ->> Controller: request.SetEmail(email)
    Controller ->>+ Service: DeletePaymentTransaction(request)
    Service ->>+ Validator: ValidateAsync(request)
    Validator -->>- Service: ValidationResult

    alt Parâmetros ou Claim Inválidos (315..317)
        Service -->> Controller: 400 BadRequest (ResponseApiError)
        Controller -->> Client: 400 BadRequest
    else Parâmetros Válidos
        Service ->>+ UserModel: GetUserByEmailAsync(email)
        UserModel ->>+ DB: SELECT FROM user_details.user WHERE email = @email
        DB -->>- UserModel: UserEntity / null
        UserModel -->>- Service: UserEntity / null

        alt Usuário Não Encontrado (318)
            Service -->> Controller: 404 NotFound (DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND)
            Controller -->> Client: 404 NotFound
        else Usuário Encontrado
            Service ->>+ TxModel: GetPaymentTransactionByIdAndUserIdAsync(request.Id, user.Id)
            TxModel ->>+ DB: SELECT AsNoTracking() FROM payment.transaction WHERE id = @id AND user_id = @userId
            DB -->>- TxModel: TransactionEntity / null
            TxModel -->>- Service: TransactionEntity / null

            alt Transação Não Encontrada para o Usuário (319)
                Service -->> Controller: 404 NotFound (DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND)
                Controller -->> Client: 404 NotFound
            else Transação Encontrada
                alt Status já é CANCELADO (5) (320)
                    Service -->> Controller: 400 BadRequest (DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_ALREADY_CANCELLED)
                    Controller -->> Client: 400 BadRequest
                else Transação Não Cancelada
                    Service ->>+ TxModel: CancelPaymentTransactionAsync(existingTransaction.Id, user.Id)
                    TxModel ->>+ DB: UPDATE payment.transaction SET transaction_status_id = 5, updated_at WHERE id AND user_id AND status != 5
                    DB -->>- TxModel: rowsAffected
                    TxModel -->>- Service: bool (rowsAffected > 0)

                    alt Nenhuma Linha Atualizada (321)
                        Service -->> Controller: 400 BadRequest (DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NOT_DELETED)
                        Controller -->> Client: 400 BadRequest
                    else Transação Cancelada (322)
                        Note over Service,DB: GET /api/public/v1/Payment continua exibindo a transação com status Cancelado
                        Service -->>- Controller: 200 OK (DeletePaymentTransactionResponse code=322)
                        Controller -->>- Client: 200 OK (ResponseApiSucess)
                    end
                end
            end
        end
    end
```
