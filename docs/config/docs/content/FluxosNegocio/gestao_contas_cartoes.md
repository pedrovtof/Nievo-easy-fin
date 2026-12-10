# Fluxo de Gestão de Contas Bancárias e Cartões

A gestão de contas e cartões no **Nievo EasyFin** é coordenada pelo Monólito `NievoEasyFin.Core` atuando sobre o esquema **`accounts`** do PostgreSQL, estruturada em controladores RESTful específicos (`UserController`, `BankController` e `CardController`).

---

## 🏦 1. Vínculo de Contas Bancárias (`accounts.user_bank`)

```mermaid
flowchart TD
    User["Usuário no Frontend"] --> SearchBank["Consulta Lista de Bancos (GET /api/public/v1/Bank)"]
    SearchBank --> SelectBank["Seleciona o Banco (accounts.bank) e digita Apelido"]
    SelectBank --> PostUserBank["POST /api/public/v1/User/banks (Bearer JWT + EnumBankType)"]
    
    PostUserBank --> CheckAuth{"Token JWT Válido?"}
    CheckAuth -->|Não| HTTP401["HTTP 401 Unauthorized"]
    CheckAuth -->|Sim| FindUser["Obtém E-mail da Claim e busca user_details.user"]

    FindUser --> FindBank{"Banco e Tipo de Banco existem no Redis / accounts.bank?"}
    FindBank -->|Não| HTTP404["HTTP 404 Not Found (Banco não encontrado)"]

    FindBank -->|Sim| CheckExists{"Vínculo (user_id, bank_id) já existe?"}
    CheckExists -->|Sim| HTTP400["HTTP 400 Bad Request (Conta bancária já vinculada)"]

    CheckExists -->|Não| SaveUserBank["Cria registro em accounts.user_bank (CreateUserBankAsync)"]
    SaveUserBank --> HTTP200["HTTP 200 OK (Conta bancária vinculada com sucesso)"]
```

### 1.1 Fluxo de Decisão — Atualização de Conta Bancária (`PUT /api/public/v1/User/banks`)

Atualiza o apelido (`nick_name`) de uma conta bancária ativa do usuário sem permitir inativação (`active` permanece `true`) e atualizando `updated_at`.

```mermaid
flowchart TD
    start_put_bank(["Início: Usuário solicita edição de conta bancária"]) --> input_put_bank[/Recebe PUT /api/public/v1/User/banks com Token JWT, bank_id e nickname/]
    input_put_bank --> val_put_bank{"Payload válido no PutUserBanksValidatorAsync? (email válido, bank_id > 0, nickname 1..150 chars)"}
    val_put_bank -->|"Não"| err_400_put_bank(["Fim: HTTP 400 Bad Request - Códigos 205..209"])
    val_put_bank -->|"Sim"| check_user_pb{"Usuário existe em user_details.user?"}

    check_user_pb -->|"Não"| err_404_user_pb(["Fim: HTTP 404 Not Found - 210 USER_NOT_FOUND"])
    check_user_pb -->|"Sim"| check_ub{"Conta ativa encontrada para user_id e bank_id em accounts.user_bank?"}

    check_ub -->|"Não"| err_404_ub(["Fim: HTTP 404 Not Found - 211 USER_BANK_NOT_FOUND"])
    check_ub -->|"Sim"| exec_upd_ub[(Executa UserBankModel.UpdateUserBankAsync preservando active = true e atualizando updated_at)]

    exec_upd_ub --> check_rows_ub{"rowsAffected > 0?"}
    check_rows_ub -->|"Não"| err_400_upd_ub(["Fim: HTTP 400 Bad Request - 212 NOT_UPDATED"])
    check_rows_ub -->|"Sim"| end_ok_pb(["Fim: HTTP 200 OK - PutUserBanksResponse code 213"])
```

### 1.2 Fluxo de Decisão — Remoção Lógica de Conta Bancária em Cascata (`DELETE /api/public/v1/User/banks`)

Seleciona deterministicamente **apenas 1 conta bancária ativa** do usuário pelo apelido (`bank_name` -> `accounts.user_bank.nick_name`, ordenada por `Id` ascendente) e a inativa via `UserBankModel.InactivateUserBanksByIdAsync(user.Id, userBankId)` — preservando demais contas ativas mesmo com `nick_name` duplicado e sem nunca tocar nas tabelas de catálogo (`accounts.bank`, `accounts.bank_card`). Em seguida, verifica em `CoreOrigin` (`HasActiveUserBankByUserAndBankAsync`) se o usuário ainda possui outra conta ativa para o mesmo `bank_id`: caso possua, preserva os cartões ativos daquele banco; caso contrário, inativa em lote os cartões ativos vinculados ao `bank_id`. Por fim, cancela em lote todas as transações não canceladas ligadas à conta inativada (`bank_id == userBankId`, incluindo transações diretas com `card_id = NULL`) ou aos cartões efetivamente inativados (`transaction_status_id = 5 / CANCELADO`).

```mermaid
flowchart TD
    start_del_bank(["Início: Usuário solicita remoção de conta bancária"]) --> input_del_bank[/"Recebe DELETE /api/public/v1/User/banks?bank_name=... com Token JWT"/]
    input_del_bank --> val_del_bank{"Parâmetros válidos no DeleteUserBanksValidatorAsync? (email válido, bank_name não vazio e <= 150 chars)"}
    val_del_bank -->|"Não"| err_400_del_bank(["Fim: HTTP 400 Bad Request - Códigos 286..289"])
    val_del_bank -->|"Sim"| check_user_db{"Usuário existe em user_details.user?"}

    check_user_db -->|"Não"| err_404_user_db(["Fim: HTTP 404 Not Found - 290 USER_NOT_FOUND"])
    check_user_db -->|"Sim"| find_ub[("Consulta contas ativas via GetActiveUserBanksByUserAndNickNameAsync em CoreReplica")]

    find_ub --> check_ub_found{"Existe ao menos uma conta ativa com o bank_name informado?"}
    check_ub_found -->|"Não"| err_404_ub_del(["Fim: HTTP 404 Not Found - 291 USER_BANK_NOT_FOUND"])
    check_ub_found -->|"Sim"| pick_one["Seleciona 1 conta alvo determinística (OrderBy Id asc, First)"]

    pick_one --> inact_ub[("Inativa apenas userBankId em CoreOrigin via InactivateUserBanksByIdAsync (active = false, updated_at)")]
    inact_ub --> check_ub_rows{"rowsAffected > 0?"}
    check_ub_rows -->|"Não"| err_400_ub_del(["Fim: HTTP 400 Bad Request - 292 NOT_DELETED"])
    check_ub_rows -->|"Sim"| check_other_acc{"HasActiveUserBankByUserAndBankAsync(user.Id, bankId) em CoreOrigin?"}

    check_other_acc -->|"Sim (outra conta ativa no mesmo banco)"| keep_cards["Preserva cartões ativos do banco (inactivatedCardIds = [])"]
    check_other_acc -->|"Não (última conta ativa do banco)"| find_cards[("Coleta IDs de cartões ativos via GetActiveUserBankCardIdsByUserAndBankIdsAsync(user.Id, bankId)")]

    find_cards --> check_has_cards{"Existem cartões ativos vinculados ao bankId?"}
    check_has_cards -->|"Sim"| inact_cards[("Inativa cartões em lote via InactivateUserBankCardsByIdsAsync (active = false, updated_at)")]
    check_has_cards -->|"Não"| cancel_tx_bank
    keep_cards --> cancel_tx_bank
    inact_cards --> cancel_tx_bank[("Cancela em lote transações do usuário com bank_id == userBankId ou card_id em inactivatedCardIds (status = 5)")]

    cancel_tx_bank --> end_ok_del_bank(["Fim: HTTP 200 OK - DeleteUserBanksResponse code 293 (accounts.bank e accounts.bank_card intactos)"])
```

---

## 💳 2. Cadastro e Vínculo de Cartões (`accounts.user_bank_card`)

### 2.1 Fluxo de Decisão (Decision Flow - `POST /api/public/v1/User/bank-card`)

```mermaid
flowchart TD
    start_node(["([Início: Usuário solicita vínculo de cartão])"]) --> input_data[/Recebe POST /api/public/v1/User/bank-card com Token JWT/]
    input_data --> validate_dto{Payload válido no PostUserCardValidatorAsync?}
    validate_dto -->|Não| err_400_dto(["([Fim: HTTP 400 Bad Request - Erro de Validação])"])
    validate_dto -->|Sim| check_bank{Banco existe e está ativo em accounts.bank?}

    check_bank -->|Não| err_404_bank(["([Fim: HTTP 404 Not Found - BANK_NOT_FOUND])"])
    check_bank -->|Sim| check_card{Cartão pertence ao Banco e está ativo em accounts.bank_card?}

    check_card -->|Não| err_404_card(["([Fim: HTTP 404 Not Found - BANKCARD_NOT_FOUND])"])
    check_card -->|Sim| check_user{Usuário existe em user_details.user?}

    check_user -->|Não| err_404_user(["([Fim: HTTP 404 Not Found - USER_NOT_FOUND])"])
    check_user -->|Sim| check_unique{Já existe cartão ativo para card_id + user_id?}

    check_unique -->|Sim| err_400_exists(["([Fim: HTTP 400 Bad Request - USER_CARD_ALREADY_EXISTS])"])
    check_unique -->|Não| persist_card[(Insere registro em accounts.user_bank_card)]

    persist_card --> check_created{Registro persistido com sucesso?}
    check_created -->|Não| err_not_created(["([Fim: Erro ao criar cartão - CARD_NOT_CREATED])"])
    check_created -->|Sim| end_ok(["([Fim: HTTP 200 OK - CARD_CREATED])"])
```

### 2.1.1 Fluxo de Decisão — Atualização de Cartão (`PUT /api/public/v1/User/bank-card`)

Atualiza o apelido (`name`) e a data de expiração futura (`expired_at`) de um cartão ativo pertencente ao usuário autenticado localizado estritamente pela chave primária `accounts.user_bank_card.id` (`GetUserBankCardByIdAndUserIdAsync` com `.AsNoTracking()`, sem fallback para `card_id` e sem alterar `accounts.bank_card` ou `accounts.bank`), preservando `active = true`.

```mermaid
flowchart TD
    start_put_card(["Início: Usuário solicita edição de cartão"]) --> input_put_card[/Recebe PUT /api/public/v1/User/bank-card com Token JWT, id, nickname e expire_at/]
    input_put_card --> val_put_card{"Payload válido no PutUserCardValidatorAsync? (email, id > 0, nickname 1..150, expire_at > hoje)"}
    val_put_card -->|"Não"| err_400_put_card(["Fim: HTTP 400 Bad Request - Códigos 214..219"])
    val_put_card -->|"Sim"| check_user_pc{"Usuário existe em user_details.user?"}

    check_user_pc -->|"Não"| err_404_user_pc(["Fim: HTTP 404 Not Found - 220 USER_NOT_FOUND"])
    check_user_pc -->|"Sim"| check_card_pc{"Cartão ativo encontrado por id e user_id em accounts.user_bank_card?"}

    check_card_pc -->|"Não"| err_404_card_pc(["Fim: HTTP 404 Not Found - 221 USER_CARD_NOT_FOUND"])
    check_card_pc -->|"Sim"| exec_upd_card[(Executa UserBankCardModel.UpdateUserBankCardAsync preservando active = true e atualizando updated_at)]

    exec_upd_card --> check_rows_pc{"rowsAffected > 0?"}
    check_rows_pc -->|"Não"| err_400_upd_pc(["Fim: HTTP 400 Bad Request - 222 NOT_UPDATED"])
    check_rows_pc -->|"Sim"| end_ok_pc(["Fim: HTTP 200 OK - PutUserCardResponse code 223"])
```

### 2.1.2 Fluxo de Decisão — Remoção Lógica de Cartão e Cancelamento de Transações (`DELETE /api/public/v1/User/bank-card`)

Inativa um cartão ativo da carteira do usuário (`accounts.user_bank_card.active = false`) localizado estritamente pela chave primária `accounts.user_bank_card.id` (`GetUserBankCardByIdAndUserIdAsync` com `.AsNoTracking()`, evitando remoção do cartão errado quando `id != card_id` e mantendo `accounts.bank_card`/`accounts.bank` intactos) e cancela automaticamente todas as transações não canceladas do usuário vinculadas a este `card_id` (`payment.transaction.transaction_status_id = 5 / CANCELADO`).

```mermaid
flowchart TD
    start_del_card(["Início: Usuário solicita remoção de cartão"]) --> input_del_card[/"Recebe DELETE /api/public/v1/User/bank-card?user_bank_card_id=... com Token JWT"/]
    input_del_card --> val_del_card{"Parâmetros válidos no DeleteUserCardValidatorAsync? (email válido e user_bank_card_id > 0)"}
    val_del_card -->|"Não"| err_400_del_card(["Fim: HTTP 400 Bad Request - Códigos 294..296"])
    val_del_card -->|"Sim"| check_user_dc{"Usuário existe em user_details.user?"}

    check_user_dc -->|"Não"| err_404_user_dc(["Fim: HTTP 404 Not Found - 297 USER_NOT_FOUND"])
    check_user_dc -->|"Sim"| check_card_dc{"Cartão ativo encontrado para id e user_id em accounts.user_bank_card?"}

    check_card_dc -->|"Não"| err_404_card_dc(["Fim: HTTP 404 Not Found - 298 USER_CARD_NOT_FOUND"])
    check_card_dc -->|"Sim"| inact_card[("Executa UserBankCardModel.InactivateUserBankCardAsync em CoreOrigin (active = false, updated_at)")]

    inact_card --> check_rows_dc{"rowsAffected > 0?"}
    check_rows_dc -->|"Não"| err_400_dc(["Fim: HTTP 400 Bad Request - 299 NOT_DELETED"])
    check_rows_dc -->|"Sim"| cancel_tx_card[("Cancela em lote transações do usuário com card_id = existingCard.Id (transaction_status_id = 5)")]

    cancel_tx_card --> end_ok_del_card(["Fim: HTTP 200 OK - DeleteUserCardResponse code 300"])
```

### 2.2 Casos de Uso (Use Case Diagram - Gestão de Contas, Cartões e Perfil do Usuário)

```mermaid
flowchart LR
    actor_user["👤 Usuário Autenticado"]
    actor_admin["👤 Administrador"]

    subgraph CoreAccountsSystem ["Sistema: Nievo EasyFin Core (Módulos User & Accounts)"]
        uc_get_user_details(["Consultar Detalhes do Perfil do Usuário"])
        uc_list_banks(["Consultar Catálogo de Bancos"])
        uc_link_bank(["Vincular Conta Bancária"])
        uc_update_user_bank(["Atualizar Apelido da Conta Bancária"])
        uc_delete_user_bank(["Remover Conta Bancária do Usuário"])
        uc_list_user_banks(["Listar Contas do Usuário"])
        uc_list_bank_cards(["Consultar Cartões do Banco"])
        uc_link_user_card(["Vincular Cartão à Carteira do Usuário"])
        uc_update_user_card(["Atualizar Apelido e Validade do Cartão"])
        uc_delete_user_card(["Remover Cartão da Carteira"])
        uc_validate_unique_card(["Validar Unicidade Cartão + Usuário (idx_unic_user_bank_card)"])
        uc_preserve_active(["Preservar Estado Ativo na Edição"])
        uc_cascade_inactivate_cards(["Inativar Cartões do Banco quando Última Conta Ativa"])
        uc_cascade_cancel_tx(["Cancelar Transações Relacionadas (Status Cancelado)"])
        uc_list_user_cards(["Listar Cartões da Carteira"])
        uc_create_catalog_card(["Cadastrar Cartão no Catálogo Global"])

        uc_link_user_card -.->|"<<include>>"| uc_validate_unique_card
        uc_link_user_card -.->|"<<include>>"| uc_list_bank_cards
        uc_update_user_bank -.->|"<<include>>"| uc_preserve_active
        uc_update_user_card -.->|"<<include>>"| uc_preserve_active
        uc_delete_user_bank -.->|"<<include>>"| uc_cascade_inactivate_cards
        uc_delete_user_bank -.->|"<<include>>"| uc_cascade_cancel_tx
        uc_delete_user_card -.->|"<<include>>"| uc_cascade_cancel_tx
    end

    actor_user --- uc_get_user_details
    actor_user --- uc_list_banks
    actor_user --- uc_link_bank
    actor_user --- uc_update_user_bank
    actor_user --- uc_delete_user_bank
    actor_user --- uc_list_user_banks
    actor_user --- uc_list_bank_cards
    actor_user --- uc_link_user_card
    actor_user --- uc_update_user_card
    actor_user --- uc_delete_user_card
    actor_user --- uc_list_user_cards
    actor_admin --- uc_create_catalog_card
```

### 2.3 Fluxo de Decisão (Decision Flow - `GET /api/public/v1/User/details`)

```mermaid
flowchart TD
    start_node(["([Início: Frontend solicita detalhes do usuário])"]) --> input_req[/Recebe GET /api/public/v1/User/details com Header Authorization JWT/]
    input_req --> extract_claim[Extrai claim 'email' via JsonWebTokenService]
    extract_claim --> validate_dto{Claim 'email' preenchida e com formato válido no GetUserDetailsValidatorAsync?}

    validate_dto -->|Não| err_400_dto(["([Fim: HTTP 400 Bad Request - EMPTY_EMAIL / INVALID_EMAIL])"])
    validate_dto -->|Sim| query_db[(Consulta UserModel.GetUserDetailsByEmail em user_details.user INNER JOIN user_status)]

    query_db --> check_user{Usuário encontrado com status ACTIVE?}
    check_user -->|Não| err_404_user(["([Fim: HTTP 404 Not Found - GETUSERDETAILSYASYNC_CORESERVICE_404_USER_NOT_FOUND])"])
    check_user -->|Sim| map_response[Mapeia UserDetailsViews para GetUserDetailsResponse]
    map_response --> end_ok(["([Fim: HTTP 200 OK - Retorna email, name, phone, status])"])
```

### 2.4 Diagrama de Classes (`CoreUserService`, `UserModel` e `UserBankCardModel`)

```mermaid
classDiagram
    direction TB

    class UserController {
        <<controller>>
        -ICoreUserService _userService
        -JsonWebTokenService _jsonWebTokenService
        +PostUserBanks(authorization: string, request: PostUserBanksRequest) Task~IActionResult~
        +PutUserBanks(authorization: string, request: PutUserBanksRequest) Task~IActionResult~
        +DeleteUserBanks(authorization: string, request: DeleteUserBanksRequest) Task~IActionResult~
        +GetUserBanks(authorization: string, request: GetUserBanksRequest) Task~IActionResult~
        +GetUserCard(authorization: string, request: GetUserCardRequest) Task~IActionResult~
        +PostUserCard(authorization: string, request: PostUserCardRequest) Task~IActionResult~
        +PutUserCard(authorization: string, request: PutUserCardRequest) Task~IActionResult~
        +DeleteUserCard(authorization: string, request: DeleteUserCardRequest) Task~IActionResult~
        +GetUserDetails(authorization: string, request: GetUserDetailsRequest) Task~IActionResult~
    }

    class ICoreUserService {
        <<interface>>
        +PostUserBanks(request: PostUserBanksRequest) Task~IActionResult~
        +PutUserBanks(request: PutUserBanksRequest) Task~IActionResult~
        +DeleteUserBanks(request: DeleteUserBanksRequest) Task~IActionResult~
        +GetUserBanks(request: GetUserBanksRequest) Task~IActionResult~
        +GetUserCard(request: GetUserCardRequest) Task~IActionResult~
        +PostUserCard(request: PostUserCardRequest) Task~IActionResult~
        +PutUserCard(request: PutUserCardRequest) Task~IActionResult~
        +DeleteUserCard(request: DeleteUserCardRequest) Task~IActionResult~
        +PostUserGoal(request: PostUserGoalRequest) Task~IActionResult~
        +PatchUserGoal(request: PatchUserGoalRequest) Task~IActionResult~
        +DeleteUserGoal(request: DeleteUserGoalRequest) Task~IActionResult~
        +GetUserGoal(request: GetUserGoalRequest) Task~IActionResult~
        +PostUserCategory(request: PostUserCategoryRequest) Task~IActionResult~
        +PatchUserCategory(request: PatchUserCategoryRequest) Task~IActionResult~
        +DeleteUserCategory(request: DeleteUserCategoryRequest) Task~IActionResult~
        +GetUserCategory(request: GetUserCategoryRequest) Task~IActionResult~
        +GetUserDetails(request: GetUserDetailsRequest) Task~IActionResult~
    }

    class CoreUserService {
        <<service>>
        -UserModel _userModel
        -UserBankModel _userBankModel
        -UserBankCardModel _userBankCardModel
        -BankModel _bankModel
        -BankCardModel _bankCardModel
        -TransactionModel _transactionModel
        +PutUserBanks(request: PutUserBanksRequest) Task~IActionResult~
        +DeleteUserBanks(request: DeleteUserBanksRequest) Task~IActionResult~
        +PostUserCard(request: PostUserCardRequest) Task~IActionResult~
        +PutUserCard(request: PutUserCardRequest) Task~IActionResult~
        +DeleteUserCard(request: DeleteUserCardRequest) Task~IActionResult~
        +GetUserCard(request: GetUserCardRequest) Task~IActionResult~
        +GetUserDetails(request: GetUserDetailsRequest) Task~IActionResult~
    }

    class UserBankModel {
        <<repository>>
        -CoreOrigin _CoreMainNodeDatabase
        -CoreReplica _CoreReplicaNodeDatabase
        +GetUserBankByUserAndBankAsync(userId: int, bankId: int) Task~UserBankEntity?~
        +GetUserBankByIdAndUserIdAsync(id: int, userId: int) Task~UserBankEntity?~
        +HasActiveUserBankByUserAndBankAsync(userId: int, bankId: int) Task~bool~
        +UpdateUserBankAsync(userId: int, bankId: int, nickName: string) Task~bool~
        +GetActiveUserBanksByUserAndNickNameAsync(userId: int, nickName: string) Task~List~UserBankEntity~~
        +InactivateUserBanksByIdAsync(userId: int, userBankId: int) Task~bool~
    }

    class UserBankEntity {
        <<entity>>
        +int Id
        +int BankId
        +int UserId
        +string NickName
        +bool Active
        +DateTime CreatedAt
        +DateTime? UpdatedAt
    }

    class PutUserBanksRequest {
        <<dto>>
        +int BankId
        +string NickName
    }

    class PutUserBanksValidatorAsync {
        <<validator>>
        +ValidateAsync(request: PutUserBanksRequest) Task~ValidationResult~
    }

    class PutUserBanksResponse {
        <<dto>>
        +int Code
        +string Message
    }

    class UserModel {
        <<repository>>
        -AuthOrigin _AuthMainNodeDatabase
        -AuthReplica _AuthReplicaNodeDatabase
        +GetUserByEmailAsync(email: string, statusId: int) Task~UserEntity~
        +GetUserDetailsByEmail(email: string, userStatus: EnumUserStatus) Task~UserDetailsViews~
    }

    class UserDetailsViews {
        <<value_object>>
        +string Email
        +string Name
        +int? Phone
        +string UserStatus
    }

    class GetUserDetailsRequest {
        +GetEmail() string
        +SetEmail(email: string) void
    }

    class GetUserDetailsResponse {
        +string Email
        +string Name
        +int? Phone
        +string UserStatus
    }

    class GetUserDetailsValidatorAsync {
        +ValidateAsync(request: GetUserDetailsRequest) Task~ValidationResult~
    }

    class UserBankCardModel {
        <<repository>>
        -CoreOrigin _CoreMainNodeDatabase
        -CoreReplica _CoreReplicaNodeDatabase
        +CreateUserBankCard(bankId: int, cardId: int, userId: int, cardUserName: string, expireAt: DateTime) Task~UserBankCardEntity~
        +GetUserBankCardByCardIdAndUserId(card_id: int, user_id: int) Task~UserBankCardEntity~
        +GetUserBankCardByIdAndUserIdAsync(id: int, userId: int) Task~UserBankCardEntity?~
        +UpdateUserBankCardAsync(id: int, userId: int, cardUserName: string, expireAt: DateTime) Task~bool~
        +InactivateUserBankCardAsync(id: int, userId: int) Task~bool~
        +GetActiveUserBankCardIdsByUserAndBankIdsAsync(userId: int, bankId: int) Task~List~int~~
        +InactivateUserBankCardsByIdsAsync(userId: int, userBankCardIds: List~int~) Task~int~
        +GetUserBankCard(page: int, pageSize: int, bankId: int?, userId: int, active: bool, flag: string?) Task~Tuple~
    }

    class TransactionModel {
        <<repository>>
        -CoreOrigin _CoreMainNodeDatabase
        -CoreReplica _CoreReplicaNodeDatabase
        +CancelTransactionsByUserAndCardIdAsync(userId: int, cardId: int) Task~int~
        +CancelTransactionsByUserBankOrCardIdsAsync(userId: int, userBankId: int, userBankCardIds: List~int~) Task~int~
    }

    class UserBankCardEntity {
        <<entity>>
        +int Id
        +int BankId
        +string Name
        +int CardId
        +bool Active
        +int UserId
        +DateTime ExpiredAt
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }

    class PostUserCardRequest {
        +int BankId
        +string CardUserName
        +int CardId
        +DateTime ExpireAt
    }

    class PostUserCardValidatorAsync {
        +ValidateAsync(request: PostUserCardRequest) Task~ValidationResult~
        -ValidateExpiredAt(x: DateTime) bool
    }

    class PutUserCardRequest {
        <<dto>>
        +int Id
        +string CardUserName
        +DateTime ExpireAt
    }

    class PutUserCardValidatorAsync {
        <<validator>>
        +ValidateAsync(request: PutUserCardRequest) Task~ValidationResult~
        -ValidateExpireAt(expireAt: DateTime) bool
    }

    class PutUserCardResponse {
        <<dto>>
        +int Code
        +string Message
    }

    class DeleteUserBanksRequest {
        <<dto>>
        +string BankName
    }

    class DeleteUserBanksValidatorAsync {
        <<validator>>
        +ValidateAsync(request: DeleteUserBanksRequest) Task~ValidationResult~
    }

    class DeleteUserBanksResponse {
        <<dto>>
        +int Code
        +string Message
    }

    class DeleteUserCardRequest {
        <<dto>>
        +int UserBankCardId
    }

    class DeleteUserCardValidatorAsync {
        <<validator>>
        +ValidateAsync(request: DeleteUserCardRequest) Task~ValidationResult~
    }

    class DeleteUserCardResponse {
        <<dto>>
        +int Code
        +string Message
    }

    class EnumErrosApi {
        <<enumeration>>
        +PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL = 205
        +PUTUSERBANKSASYNC_CORESERVICE_200_UPDATED = 213
        +PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL = 214
        +PUTUSERCARDASYNC_CORESERVICE_200_UPDATED = 223
        +DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL = 286
        +DELETEUSERBANKSASYNC_CORESERVICE_200_DELETED = 293
        +DELETEUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL = 294
        +DELETEUSERCARDASYNC_CORESERVICE_200_DELETED = 300
        +GETBANKSASYNC_CORESERVICE_200_SUCCESS = 329
        +GETBANKCARDASYNC_CORESERVICE_200_SUCCESS = 330
        +GETCARDTYPEASYNC_CORESERVICE_200_SUCCESS = 331
        +GETCARDFLAGASYNC_CORESERVICE_200_SUCCESS = 332
        +GETUSERBANKSASYNC_CORESERVICE_200_SUCCESS = 333
        +GETUSERCARDASYNC_CORESERVICE_200_SUCCESS = 334
        +GETUSERDETAILSASYNC_CORESERVICE_200_SUCCESS = 337
    }

    UserController --> ICoreUserService : delegates
    CoreUserService ..|> ICoreUserService : implements
    CoreUserService --> UserModel : uses
    CoreUserService --> UserBankModel : uses
    CoreUserService --> UserBankCardModel : uses
    CoreUserService --> TransactionModel : cancels cascade
    CoreUserService ..> PutUserBanksRequest : receives
    CoreUserService ..> PutUserBanksValidatorAsync : validates with
    CoreUserService ..> PutUserBanksResponse : returns
    CoreUserService ..> DeleteUserBanksRequest : receives
    CoreUserService ..> DeleteUserBanksValidatorAsync : validates with
    CoreUserService ..> DeleteUserBanksResponse : returns
    CoreUserService ..> PutUserCardRequest : receives
    CoreUserService ..> PutUserCardValidatorAsync : validates with
    CoreUserService ..> PutUserCardResponse : returns
    CoreUserService ..> DeleteUserCardRequest : receives
    CoreUserService ..> DeleteUserCardValidatorAsync : validates with
    CoreUserService ..> DeleteUserCardResponse : returns
    CoreUserService ..> EnumErrosApi : maps codes
    CoreUserService ..> GetUserDetailsRequest : receives
    CoreUserService ..> GetUserDetailsValidatorAsync : validates with
    CoreUserService ..> GetUserDetailsResponse : returns
    UserModel ..> UserDetailsViews : projects
    GetUserDetailsResponse ..> UserDetailsViews : maps from
    CoreUserService ..> PostUserCardRequest : receives
    CoreUserService ..> PostUserCardValidatorAsync : validates with
    UserBankEntity <|-- UserBankModel : inherits
    UserBankCardEntity <|-- UserBankCardModel : inherits
```

### 📌 Tabelas, Enumeradores e Índices do Esquema `accounts` Utilizados:
- `accounts.bank`: Instituições bancárias cadastradas (`id`, `name`, `bank_type`, `active`).
- `accounts.bank_type` (`EnumBankType`): Classificação de bancos semeada com IDs explícitos `1..6` (`1=TRADICIONAL`, `2=DIGITAL`, `3=CORRETORA`, `4=CARTEIRA_DIGITAL`, `5=CONTA_GLOBAL`, `6=BENEFICIOS`).
- `accounts.user_bank`: Vínculo entre usuário e banco (`id`, `user_id`, `bank_id`, `nick_name`, `active`).
- `accounts.bank_card`: Catálogo de cartões (`id`, `bank_id`, `name`, `card_type`, `flag_id`, `active`).
- `accounts.bank_card_type` (`EnumBankCardType`): Tipos de cartão semeados com IDs explícitos `1..5` (`1=CREDITO`, `2=DEBITO`, `3=MULTIPLO`, `4=PRE_PAGO`, `5=BENEFICIOS`).
- `accounts.bank_card_flag` (`EnumBankCardFlag`): Bandeiras semeadas com IDs explícitos `1..13` (`1=VISA`, `2=MASTERCARD`, `3=AMERICAN_EXPRESS`, `4=ELO`, `5=HIPERCARD`, `6=DINERS_CLUB`, `7=DISCOVER`, `8=JCB`, `9=AURA`, `10=CABAL`, `11=UNIONPAY`, `12=SOROCRED`, `13=BANRICOMPRAS`).
- `accounts.user_bank_card`: Cartões do usuário (`id`, `bank_id`, `card_id`, `user_id`, `name`, `expired_at`, `active`), protegido pelo índice único `idx_unic_user_bank_card` sobre `(card_id, user_id)`.

---

## 🛡️ 3. Catálogo Bancário, Consulta Tipada e Operações Administrativas (`/api/public/v1/Bank` & `/api/private/v1/Bank`)

- **`GET /api/public/v1/Bank/card`:** Consulta paginada do catálogo de cartões (`BankCardModel.GetBankCardsAsync`) com filtro opcional tipado `card_type` (`EnumBankCardType?`), validado em `GetBankCardValidatorAsync` por meio de `Valid((int?)x)` (aceita `null` ou inteiro `> 0`, retornando `GETBANKCARDASYNC_CORESERVICE_400_INVALID_CARD_TYPE` quando `<= 0`).
- **`POST /api/private/v1/Bank`:** Insere instituições financeiras na tabela `accounts.bank` recebendo `bank_type` como `EnumBankType` (`PostAccountsBanksRequest` / `PostAccountsBanksValidatorAsync`).
- **`POST /api/private/v1/Bank/card`:** Insere novos produtos no catálogo de cartões `accounts.bank_card` recebendo `card_type` como `EnumBankCardType` (`PostBankCardRequest` / `PostBankCardValidatorAsync`).

### 3.1 Fluxo de Decisão — Consulta de Cartões do Catálogo (`GET /api/public/v1/Bank/card`)

```mermaid
flowchart TD
    start_gbc(["Início: Cliente consulta catálogo de cartões"]) --> input_gbc[/"Recebe GET /api/public/v1/Bank/card com JWT, page, page_size e filtros opcionais bank, card_type, flag"/]
    input_gbc --> val_gbc{"Parâmetros válidos no GetBankCardValidatorAsync? (page > 0, page_size 1..100, email válido, bank/card_type null ou > 0 via Valid((int?)x), flag null ou não vazio)"}
    val_gbc -->|"Não"| err_400_gbc(["Fim: HTTP 400 Bad Request - Códigos 108..114"])
    val_gbc -->|"Sim"| query_gbc[("Consulta BankCardModel.GetBankCardsAsync via Dapper em CoreReplica")]
    query_gbc --> check_items{"Existem itens retornados?"}
    check_items -->|"Não"| ok_empty_gbc(["Fim: HTTP 200 OK - ResponsePaginationBase vazia"])
    check_items -->|"Sim"| ok_list_gbc(["Fim: HTTP 200 OK - GetBankCardResponse paginada"])
```

### 3.2 Diagrama de Classes — Catálogo Bancário e Enumeradores do Domínio `accounts`

```mermaid
classDiagram
    direction TB

    class BankControllerPublic {
        <<controller>>
        -IPublicBankService _bankService
        -JsonWebTokenService _jsonWebTokenService
        +GetBanks(request: GetBanksRequest) Task~IActionResult~
        +GetBankCard(authorization: string, request: GetBankCardRequest) Task~IActionResult~
    }

    class BankControllerPrivate {
        <<controller>>
        -IPrivateBankService _bankService
        +PostAccountsBanks(request: PostAccountsBanksRequest) Task~IActionResult~
        +PostBankCard(request: PostBankCardRequest) Task~IActionResult~
    }

    class BankService {
        <<service>>
        -BankModel _bankModel
        -AuthDbCacheService _authDbCacheService
        -BankTypeModel _bankTypeModel
        -BankCardModel _bankCardModel
        -BankCardTypeModel _bankCardTypeModel
        -BankCardFlagModel _bankCardFlagModel
        +PostAccountsBanks(request: PostAccountsBanksRequest) Task~IActionResult~
        +GetBanks(request: GetBanksRequest) Task~IActionResult~
        +PostBankCard(request: PostBankCardRequest) Task~IActionResult~
        +GetBankCard(request: GetBankCardRequest) Task~IActionResult~
    }

    class BankCardModel {
        <<repository>>
        -CoreOrigin _CoreMainNodeDatabase
        -CoreReplica? _CoreReplicaNodeDatabase
        +GetBankCardsAsync(page: int, pageSize: int, bankId: int?, cardTypeId: EnumBankCardType?, flag: string?) Task~Tuple~
        +CreateBankCardAsync(bankId: int, cardTypeId: int, name: string, flagId: int) Task~BankCardEntity~
    }

    class PostAccountsBanksRequest {
        <<dto>>
        +string Name
        +EnumBankType BankType
    }

    class PostUserBanksRequest {
        <<dto>>
        +string? NickName
        +EnumBankType BankType
        +string BankName
    }

    class PostBankCardRequest {
        <<dto>>
        +string Name
        +int BankId
        +EnumBankCardType CardType
        +string Flag
    }

    class GetBankCardRequest {
        <<dto>>
        +int? BankId
        +EnumBankCardType? CardType
        +string? Flag
    }

    class GetBankCardValidatorAsync {
        <<validator>>
        +ValidateAsync(request: GetBankCardRequest) Task~ValidationResult~
        -Valid(value: int?) bool
        -Valid(value: string?) bool
    }

    class EnumBankType {
        <<enumeration>>
        +TRADICIONAL = 1
        +DIGITAL = 2
        +CORRETORA = 3
        +CARTEIRA_DIGITAL = 4
        +CONTA_GLOBAL = 5
        +BENEFICIOS = 6
    }

    class EnumBankCardType {
        <<enumeration>>
        +CREDITO = 1
        +DEBITO = 2
        +MULTIPLO = 3
        +PRE_PAGO = 4
        +BENEFICIOS = 5
    }

    class EnumBankCardFlag {
        <<enumeration>>
        +VISA = 1
        +MASTERCARD = 2
        +AMERICAN_EXPRESS = 3
        +ELO = 4
        +HIPERCARD = 5
        +DINERS_CLUB = 6
        +DISCOVER = 7
        +JCB = 8
        +AURA = 9
        +CABAL = 10
        +UNIONPAY = 11
        +SOROCRED = 12
        +BANRICOMPRAS = 13
    }

    BankControllerPublic --> BankService : delegates
    BankControllerPrivate --> BankService : delegates
    BankService --> BankCardModel : queries & persists
    BankService ..> PostAccountsBanksRequest : receives
    BankService ..> PostBankCardRequest : receives
    BankService ..> GetBankCardRequest : receives
    BankService ..> GetBankCardValidatorAsync : validates with
    PostAccountsBanksRequest --> EnumBankType : uses
    PostUserBanksRequest --> EnumBankType : uses
    PostBankCardRequest --> EnumBankCardType : uses
    GetBankCardRequest --> EnumBankCardType : filters by
    BankCardModel ..> EnumBankCardType : filters by
```
