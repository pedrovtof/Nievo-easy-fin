# Fluxo de Transações Financeiras e Situação de Caixa (`payment`)

O gerenciamento de lançamentos financeiros e fluxo de caixa no **Nievo EasyFin** é coordenado pelo Monólito `NievoEasyFin.Core` através do controlador RESTful `PaymentController` (`/api/public/v1/Payment`) e do serviço `PaymentService`, operando sobre o esquema **`payment`** do PostgreSQL.

---

## 💸 1. Enumeradores de Domínio e Situação da Transação (`payment`)

As tabelas de domínio do esquema `payment` são semeadas com IDs determinísticos explícitos e mapeadas no backend (`NievoEasyFin.Application/Interfaces/Enum/`) por enumeradores fortemente tipados consumidos nos contratos de requisição (`PostPaymentTransactionRequest`, `GetPaymentTransactionRequest` e `PatchPaymentTransactionRequest`):

- **Situação da Transação (`payment.transaction_situation` — `EnumTransactionSituation`):**
  - **`Entrada` (`EnumTransactionSituation.ENTRADA = 1`)**: Receitas, créditos, salários, reembolsos ou aportes recebidos pelo usuário (mantém `amount` positivo).
  - **`Saida` (`EnumTransactionSituation.SAIDA = 2`)**: Despesas, débitos, pagamentos de faturas ou transferências enviadas pelo usuário (no `POST`, `PaymentService` compara `situation.Id == (int)EnumTransactionSituation.SAIDA` e converte `request.Amount = request.Amount * -1`; no `PATCH`, recalcula o sinal com `Math.Abs(...)` sempre que `amount` ou `transaction_situation` for alterado).
- **Status da Transação (`payment.transaction_status` — `EnumTransactionStatus`):** `1=EFETIVADO`, `2=PENDENTE`, `3=AGENDADO`, `4=ATRASADO`, `5=CANCELADO`, `6=ESTORNADO`.
- **Tipo de Transação (`payment.transaction_type` — `EnumTransactionType`):** `1=PIX`, `2=CARTAO_DE_CREDITO`, `3=CARTAO_DE_DEBITO`, `4=BOLETO`, `5=TRANSFERENCIA_BANCARIA`, `6=DINHEIRO`, `7=CARTEIRA_DIGITAL`, `8=VALE_BENEFICIO`, `9=REEMBOLSO`, `10=CONTESTACAO`, `11=ASSINATURA`.
- **Recorrência / Agendador (`payment.scheduler_type` — `EnumSchedulerType`):** `0=DEFAULT` (**valor sentinela** com `[Description("Default")]` usado para omitir no `POST` ou limpar no `PATCH` o vínculo de agendamento, gravando `scheduler_id = NULL` sem consulta ao banco), `1=DIARIO`, `2=SEMANAL`, `3=QUINZENAL`, `4=MENSAL`, `5=BIMESTRAL`, `6=TRIMESTRAL`, `7=SEMESTRAL`, `8=ANUAL`.

### 1.1 Fluxo de Decisão — Consulta de Situações (`GET /api/public/v1/Payment/situation`)

```mermaid
flowchart TD
    start_sit(["([Início: Cliente solicita situações de transação])"]) --> input_sit[/Recebe GET /api/public/v1/Payment/situation com page, page_size e active/]
    input_sit --> val_sit{Parâmetros válidos no GetPaymentTransactionSituationValidatorAsync?<br/>page > 0 e page_size entre 1..100}
    val_sit -->|Não| err_400_sit(["([Fim: HTTP 400 Bad Request - INVALID_REQUEST])"])
    val_sit -->|Sim| query_sit[(Consulta CoreReplica via TransactionSituationModel.GetTransactionSituationAsync)]
    query_sit --> check_records{Total de registros > 0?}
    check_records -->|Não| err_404_sit(["([Fim: HTTP 404 Not Found - SITUATIONS_NOT_FOUND])"])
    check_records -->|Sim| map_sit[Mapeia TransactionSituationView para GetPaymentTransactionSituationAsyncResponse]
    map_sit --> ok_200_sit(["([Fim: HTTP 200 OK - ResponsePaginationBase])"])
```

---

## 🧾 2. Registro e Consulta de Transações (`payment.transaction`)

### 2.1 Fluxo de Decisão — Criação de Transação (`POST /api/public/v1/Payment`)

```mermaid
flowchart TD
    start_tx(["Início: Usuário registra nova transação"]) --> input_tx[/"Recebe POST /api/public/v1/Payment com Token JWT + PostPaymentTransactionRequest"/]
    input_tx --> val_dto{"Payload válido no PostPaymentTransactionValidatorAsync? (Name/Desc/Category não vazios, Amount > 0.00m, Status/Type > 0, Situation >= 1, Bank/Card >= 0, Scheduler null ou >= 0)"}
    val_dto -->|"Não"| err_400_tx(["Fim: HTTP 400 Bad Request - Erro de Validação (inclui 165 INVALID_SCHEDULER)"])
    val_dto -->|"Sim"| check_user{"Usuário existe em user_details.user?"}

    check_user -->|"Não"| err_404_user(["Fim: HTTP 404 Not Found - 176 USER_NOT_FOUND"])
    check_user -->|"Sim"| check_bank{"Banco pertence ao usuário em accounts.user_bank?"}

    check_bank -->|"Não"| err_404_bank(["Fim: HTTP 404 Not Found - 177 BANK_NOT_FOUND"])
    check_bank -->|"Sim"| check_card_opt{"Card > 0 informado?"}

    check_card_opt -->|"Não (Card == 0)"| check_type_status
    check_card_opt -->|"Sim (Card > 0)"| lookup_card{"Card encontrado pela PK user_bank_card.id via GetUserBankCardByIdAndUserIdAsync?"}
    lookup_card -->|"Não"| err_404_card(["Fim: HTTP 404 Not Found - 178 USER_CARD_NOT_FOUND"])
    lookup_card -->|"Sim"| check_card_bank{"card.BankId == bank.BankId?"}
    check_card_bank -->|"Não"| err_404_card_bank(["Fim: HTTP 404 Not Found - 323 USER_CARD_NOT_FOUND_FOR_THIS_BANK"])
    check_card_bank -->|"Sim"| check_type_status{"Tipo e Status existem em payment.transaction_type e payment.transaction_status?"}

    check_type_status -->|"Não"| err_404_ts(["Fim: HTTP 404 Not Found - 179 TYPE ou 180 STATUS_NOT_FOUND"])
    check_type_status -->|"Sim"| check_sched{"Scheduler informado e diferente de EnumSchedulerType.DEFAULT (0)?"}

    check_sched -->|"Não (null ou 0)"| keep_null_sched["Mantém scheduler = null (grava scheduler_id = NULL)"]
    check_sched -->|"Sim (> 0)"| lookup_sched{"Scheduler existe em payment.scheduler_type?"}
    lookup_sched -->|"Não"| err_404_sched(["Fim: HTTP 404 Not Found - 181 SCHEDULER_NOT_FOUND"])
    lookup_sched -->|"Sim"| set_sched["Associa scheduler.Id"]

    keep_null_sched --> check_cat_sit
    set_sched --> check_cat_sit

    check_cat_sit{"Categoria do usuário e Situação existem em goals.category e payment.transaction_situation?"}
    check_cat_sit -->|"Não"| err_404_cs(["Fim: HTTP 404 Not Found - 182 CATEGORY ou 183 SITUATION_NOT_FOUND"])
    check_cat_sit -->|"Sim"| check_is_saida{"situation.Id == (int)EnumTransactionSituation.SAIDA (2)?"}

    check_is_saida -->|"Sim"| negate_amount["Inverte sinal contábil: request.Amount = request.Amount * -1"]
    check_is_saida -->|"Não (Entrada)"| insert_tx[("Persiste em payment.transaction via TransactionModel.CreatePaymentTransaction")]
    negate_amount --> insert_tx

    insert_tx --> end_201_tx(["Fim: HTTP 201 Created - 184 POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS"])
```

### 2.2 Fluxo de Decisão — Atualização Parcial de Transação (`PATCH /api/public/v1/Payment`)

Permite editar seletivamente qualquer subconjunto dos 11 campos opcionais de uma transação pertencente ao usuário autenticado (sem exigir `NO_FIELDS_TO_UPDATE` no validator; o símbolo `261` permanece em `EnumErrosApi` apenas para preservar a estabilidade numérica até `285`), oferecendo validação antecipada de strings (`name` opcional não vazio/espaços até 150 chars, `category_name` rejeitando vazio/espaços antes de I/O com `272`, `description` bloqueando `> 255` chars inclusive espaços em branco com `271`), leitura desconectada na `CoreReplica` via `.AsNoTracking()`, limpeza explícita de cartão (`card: 0`, permitindo trocar conta e remover cartão simultaneamente) e recorrência (`scheduler: 0` / `EnumSchedulerType.DEFAULT`), busca estrita de cartão pela chave primária `accounts.user_bank_card.id` (`GetUserBankCardByIdAndUserIdAsync`), validação rigorosa de pertencimento cartão ↔ conta bancária (`324` e `325`), e recalibração automática do sinal contábil (`Saida` negativo / `Entrada` positivo).

```mermaid
flowchart TD
    start_pt(["Início: Usuário solicita atualização parcial de transação"]) --> input_pt[/"Recebe PATCH /api/public/v1/Payment com Token JWT, id UUID e campos opcionais tipados"/]
    input_pt --> val_pt{"Payload válido no PatchPaymentTransactionValidatorAsync? (UUID válido; enums/campos quando enviados: scheduler >= 0, amount >= 0.01, name/category_name não vazios <= 150, description <= 255, pay_date > 1900-01-01)"}
    val_pt -->|"Não"| err_400_val_pt(["Fim: HTTP 400 Bad Request - Códigos 258..260 e 262..274"])
    val_pt -->|"Sim"| check_user_pt{"Usuário existe em user_details.user?"}

    check_user_pt -->|"Não"| err_404_user_pt(["Fim: HTTP 404 Not Found - 275 USER_NOT_FOUND"])
    check_user_pt -->|"Sim"| check_tx_own{"Transação encontrada via AsNoTracking() em payment.transaction (CoreReplica)?"}

    check_tx_own -->|"Não"| err_404_tx_pt(["Fim: HTTP 404 Not Found - 276 TRANSACTION_NOT_FOUND"])
    check_tx_own -->|"Sim"| check_bank_opt{"Campo bank foi informado?"}

    check_bank_opt -->|"Não"| check_card_opt
    check_bank_opt -->|"Sim"| lookup_bank{"Conta ativa encontrada em UserBankModel.GetUserBankByUserAndBankAsync?"}
    lookup_bank -->|"Não"| err_404_bank_pt(["Fim: HTTP 404 Not Found - 277 BANK_NOT_FOUND"])
    lookup_bank -->|"Sim"| check_existing_card{"request.Card ausente e existingTransaction.CardId preenchido?"}

    check_existing_card -->|"Não"| check_card_opt
    check_existing_card -->|"Sim"| lookup_exist_card{"existingCard ativo encontrado via GetUserBankCardByIdAndUserIdAsync?"}
    lookup_exist_card -->|"Não"| err_404_exist_card(["Fim: HTTP 404 Not Found - 324 BANKCARD_NOT_FOUND"])
    lookup_exist_card -->|"Sim"| check_exist_card_bank{"existingCard.BankId == bank.BankId?"}
    check_exist_card_bank -->|"Não"| err_404_card_bank_pt(["Fim: HTTP 404 Not Found - 325 USER_CARD_NOT_FOUND_WITH_THIS_BANK"])
    check_exist_card_bank -->|"Sim"| check_card_opt

    check_card_opt{"Campo card foi informado?"}
    check_card_opt -->|"card == 0"| clear_card["Define effectiveCardId = null (desvincula cartão)"]
    check_card_opt -->|"card > 0"| lookup_card{"Cartão ativo encontrado pela PK user_bank_card.id via GetUserBankCardByIdAndUserIdAsync?"}
    lookup_card -->|"Não"| err_404_card_pt(["Fim: HTTP 404 Not Found - 278 USER_CARD_NOT_FOUND"])
    lookup_card -->|"Sim"| check_new_card_bank{"card.BankId corresponde ao banco efetivo (bank.BankId ou GetUserBankByIdAndUserIdAsync)?"}
    check_new_card_bank -->|"Não ou conta inativa"| err_404_card_bank_pt
    check_new_card_bank -->|"Sim"| set_card["Define effectiveCardId = card.Id"]
    check_card_opt -->|"Não informado"| keep_card["Mantém existingTransaction.CardId"]

    clear_card --> check_sched_opt
    set_card --> check_sched_opt
    keep_card --> check_sched_opt

    check_sched_opt{"Campo scheduler (EnumSchedulerType?) foi informado?"}
    check_sched_opt -->|"scheduler == DEFAULT (0)"| clear_sched["Define effectiveSchedulerId = null (remove recorrência)"]
    check_sched_opt -->|"scheduler > 0"| lookup_sched{"Scheduler existe e está ativo em payment.scheduler_type?"}
    lookup_sched -->|"Não"| err_404_sched_pt(["Fim: HTTP 404 Not Found - 281 SCHEDULER_NOT_FOUND"])
    lookup_sched -->|"Sim"| set_sched["Define effectiveSchedulerId = scheduler.Id"]
    check_sched_opt -->|"Não informado"| keep_sched["Mantém existingTransaction.SchedulerId"]

    clear_sched --> check_other_fk
    set_sched --> check_other_fk
    keep_sched --> check_other_fk

    check_other_fk{"Demais vínculos informados (type, status, category_name, situation) existem e são válidos?"}
    check_other_fk -->|"Não"| err_404_fk_pt(["Fim: HTTP 404 Not Found - Códigos 279, 280, 282, 283"])
    check_other_fk -->|"Sim"| check_recalc{"amount ou transaction_situation foram alterados?"}

    check_recalc -->|"Sim"| eval_sit{"Situação efetiva é Saida (EnumTransactionSituation.SAIDA)?"}
    eval_sit -->|"Sim"| apply_neg["effectiveAmount = Math.Abs(request.Amount ?? existing.Amount) * -1"]
    eval_sit -->|"Não (Entrada)"| apply_pos["effectiveAmount = Math.Abs(request.Amount ?? existing.Amount)"]
    check_recalc -->|"Não"| keep_amt["Mantém existingTransaction.Amount"]

    apply_neg --> exec_upd_pt
    apply_pos --> exec_upd_pt
    keep_amt --> exec_upd_pt[("Executa TransactionModel.UpdatePaymentTransactionAsync em CoreOrigin")]

    exec_upd_pt --> check_rows_pt{"rowsAffected > 0?"}
    check_rows_pt -->|"Não"| err_400_upd_pt(["Fim: HTTP 400 Bad Request - 284 NOT_UPDATED"])
    check_rows_pt -->|"Sim"| end_ok_pt(["Fim: HTTP 200 OK - PatchPaymentTransactionResponse code 285"])
```

### 2.3 Fluxo de Decisão — Cancelamento de Transação (`DELETE /api/public/v1/Payment`)

Como a tabela `payment.transaction` não possui coluna `active` (decisão de modelagem para preservar histórico contábil sem migração adicional), a remoção lógica de uma transação é realizada alterando `transaction_status_id` para `5` (`EnumTransactionStatus.CANCELADO`) e atualizando `updated_at`. Transações já canceladas são bloqueadas com `400 Bad Request`, e `GET /api/public/v1/Payment` continua exibindo transações `Cancelado` com destaque visual.

```mermaid
flowchart TD
    start_del_tx(["Início: Usuário solicita cancelamento de transação"]) --> input_del_tx[/"Recebe DELETE /api/public/v1/Payment?id=UUID com Token JWT"/]
    input_del_tx --> val_del_tx{"Parâmetros válidos no DeletePaymentTransactionValidatorAsync? (email válido e id != Guid.Empty)"}
    val_del_tx -->|"Não"| err_400_del_tx(["Fim: HTTP 400 Bad Request - Códigos 315..317"])
    val_del_tx -->|"Sim"| check_user_dt{"Usuário existe em user_details.user?"}

    check_user_dt -->|"Não"| err_404_user_dt(["Fim: HTTP 404 Not Found - 318 USER_NOT_FOUND"])
    check_user_dt -->|"Sim"| check_tx_dt{"Transação encontrada via AsNoTracking() para id e user_id em payment.transaction?"}

    check_tx_dt -->|"Não"| err_404_tx_dt(["Fim: HTTP 404 Not Found - 319 TRANSACTION_NOT_FOUND"])
    check_tx_dt -->|"Sim"| check_already_can{"existingTransaction.TransactionStatusId == EnumTransactionStatus.CANCELADO (5)?"}

    check_already_can -->|"Sim"| err_400_can(["Fim: HTTP 400 Bad Request - 320 ALREADY_CANCELLED"])
    check_already_can -->|"Não"| exec_cancel[("Executa TransactionModel.CancelPaymentTransactionAsync em CoreOrigin (transaction_status_id = 5, updated_at)")]

    exec_cancel --> check_rows_dt{"rowsAffected > 0?"}
    check_rows_dt -->|"Não"| err_400_dt(["Fim: HTTP 400 Bad Request - 321 NOT_DELETED"])
    check_rows_dt -->|"Sim"| end_ok_del_tx(["Fim: HTTP 200 OK - DeletePaymentTransactionResponse code 322 (visível no GET como Cancelado)"])
```

---

## 🎯 3. Casos de Uso (Use Case Diagram — Módulo Payment)

```mermaid
flowchart LR
    actor_user["👤 Usuário Autenticado"]

    subgraph CorePaymentSystem ["Sistema: Nievo EasyFin Core (Módulo Payment)"]
        uc_list_situations(["Consultar Situações de Transação (Entrada / Saída)"])
        uc_list_metadata(["Consultar Status, Tipos e Recorrências"])
        uc_list_transactions(["Listar Transações Paginadas"])
        uc_filter_situation(["Filtrar Transações por Situação (transaction_situation_id)"])
        uc_create_transaction(["Registrar Nova Transação Financeira"])
        uc_update_transaction(["Atualizar Transação Financeira (PATCH Parcial)"])
        uc_delete_transaction(["Cancelar Transação Financeira"])
        uc_block_double_cancel(["Bloquear Cancelamento Duplicado (Status Cancelado)"])
        uc_keep_cancelled_history(["Preservar Transações Canceladas no Histórico GET"])
        uc_clear_card_scheduler(["Omitir ou Remover Vínculo de Cartão ou Recorrência (EnumSchedulerType.DEFAULT = 0)"])
        uc_validate_card_bank(["Validar Pertencimento Cartão ↔ Conta Bancária"])
        uc_validate_situation(["Validar Situação da Transação (payment.transaction_situation)"])
        uc_apply_sign(["Aplicar Sinal Contábil por Situação (+ Entrada / - Saída)"])

        uc_filter_situation -.->|"<<extend>>"| uc_list_transactions
        uc_clear_card_scheduler -.->|"<<extend>>"| uc_create_transaction
        uc_clear_card_scheduler -.->|"<<extend>>"| uc_update_transaction
        uc_create_transaction -.->|"<<include>>"| uc_validate_card_bank
        uc_create_transaction -.->|"<<include>>"| uc_validate_situation
        uc_create_transaction -.->|"<<include>>"| uc_apply_sign
        uc_create_transaction -.->|"<<include>>"| uc_list_situations
        uc_create_transaction -.->|"<<include>>"| uc_list_metadata
        uc_update_transaction -.->|"<<include>>"| uc_validate_card_bank
        uc_update_transaction -.->|"<<include>>"| uc_validate_situation
        uc_update_transaction -.->|"<<include>>"| uc_apply_sign
        uc_delete_transaction -.->|"<<include>>"| uc_block_double_cancel
        uc_delete_transaction -.->|"<<include>>"| uc_keep_cancelled_history
    end

    actor_user --- uc_list_situations
    actor_user --- uc_list_metadata
    actor_user --- uc_list_transactions
    actor_user --- uc_create_transaction
    actor_user --- uc_update_transaction
    actor_user --- uc_delete_transaction
```

---

## 🏗️ 4. Diagrama de Classes (`PaymentController`, `PaymentService` e `Models`)

```mermaid
classDiagram
    direction TB

    class PaymentController {
        <<controller>>
        -IPaymentService _paymentService
        -JsonWebTokenService _jsonWebTokenService
        +PostPaymentTransaction(authorization: string, request: PostPaymentTransactionRequest) Task~IActionResult~
        +PatchPaymentTransaction(authorization: string, request: PatchPaymentTransactionRequest) Task~IActionResult~
        +DeletePaymentTransaction(authorization: string, request: DeletePaymentTransactionRequest) Task~IActionResult~
        +GetPaymentTransaction(authorization: string, request: GetPaymentTransactionRequest) Task~IActionResult~
        +GetPaymentTransactionStatus(authorization: string, request: GetPaymentTransactionStatusRequest) Task~IActionResult~
        +GetPaymentTransactionType(authorization: string, request: GetPaymentTransactionTypeRequest) Task~IActionResult~
        +GetPaymentTransactionScheduler(authorization: string, request: GetPaymentTransactionSchedulerRequest) Task~IActionResult~
        +GetPaymentTransactionSituation(authorization: string, request: GetPaymentTransactionSituationRequest) Task~IActionResult~
    }

    class IPaymentService {
        <<interface>>
        +PostPaymentTransaction(request: PostPaymentTransactionRequest) Task~IActionResult~
        +PatchPaymentTransaction(request: PatchPaymentTransactionRequest) Task~IActionResult~
        +DeletePaymentTransaction(request: DeletePaymentTransactionRequest) Task~IActionResult~
        +GetPaymentTransaction(request: GetPaymentTransactionRequest) Task~IActionResult~
        +GetPaymentTransactionStatus(request: GetPaymentTransactionStatusRequest) Task~IActionResult~
        +GetPaymentTransactionType(request: GetPaymentTransactionTypeRequest) Task~IActionResult~
        +GetPaymentTransactionScheduler(request: GetPaymentTransactionSchedulerRequest) Task~IActionResult~
        +GetPaymentTransactionSituation(request: GetPaymentTransactionSituationRequest) Task~IActionResult~
    }

    class PaymentService {
        <<service>>
        -UserModel _userModel
        -CategoryModel _categoryModel
        -UserBankModel _userBankModel
        -UserBankCardModel _userBankCardModel
        -TransactionStatusModel _transactionStatusModel
        -TransactionTypeModel _transactionTypeModel
        -SchedulerTypeModel _schedulerTypeModel
        -TransactionModel _transactionModel
        -TransactionSituationModel _transactionSituationModel
        +PostPaymentTransaction(request: PostPaymentTransactionRequest) Task~IActionResult~
        +PatchPaymentTransaction(request: PatchPaymentTransactionRequest) Task~IActionResult~
        +DeletePaymentTransaction(request: DeletePaymentTransactionRequest) Task~IActionResult~
        +GetPaymentTransaction(request: GetPaymentTransactionRequest) Task~IActionResult~
        +GetPaymentTransactionSituation(request: GetPaymentTransactionSituationRequest) Task~IActionResult~
    }

    class TransactionModel {
        <<repository>>
        -CoreOrigin _coreOrigin
        -CoreReplica _coreReplica
        +CreatePaymentTransaction(name: string, description: string, user_id: int, transaction_status: int, transaction_type: int, category: int, pay_date: DateTime, amount: decimal, card: int?, bank: int, scheduler: int?, transaction_situation: int) Task~TransactionEntity~
        +GetPaymentTransactionByIdAndUserIdAsync(id: Guid, userId: int) Task~TransactionEntity?~
        +UpdatePaymentTransactionAsync(id: Guid, userId: int, name: string, description: string?, transactionStatusId: int, transactionTypeId: int, categoryId: int?, payDate: DateTime, amount: decimal, cardId: int?, bankId: int?, schedulerId: int?, transactionSituationId: int) Task~bool~
        +CancelPaymentTransactionAsync(id: Guid, userId: int) Task~bool~
        +CancelTransactionsByUserAndCardIdAsync(userId: int, cardId: int) Task~int~
        +CancelTransactionsByUserBankOrCardIdsAsync(userId: int, userBankId: int, userBankCardIds: List~int~) Task~int~
        +GetPaymentTransactionAsync(page: int, pageSize: int, userId: int, userBankCard: int?, scheduler: bool?, transactionStatus: EnumTransactionStatus?, transactionType: EnumTransactionType?, category: int?, payDateStart: DateTime?, payDateEnd: DateTime?, situationId: EnumTransactionSituation?) Task~Tuple~
    }

    class UserBankModel {
        <<repository>>
        -CoreOrigin _CoreMainNodeDatabase
        -CoreReplica _CoreReplicaNodeDatabase
        +GetUserBankByUserAndBankAsync(userId: int, bankId: int) Task~UserBankEntity?~
        +GetUserBankByIdAndUserIdAsync(id: int, userId: int) Task~UserBankEntity?~
    }

    class UserBankCardModel {
        <<repository>>
        -CoreOrigin _CoreMainNodeDatabase
        -CoreReplica _CoreReplicaNodeDatabase
        +GetUserBankCardByIdAndUserIdAsync(id: int, userId: int) Task~UserBankCardEntity?~
    }

    class TransactionEntity {
        <<entity>>
        +Guid Id
        +string Name
        +string? Description
        +int UserId
        +int TransactionStatusId
        +int TransactionTypeId
        +int TransactionSituationId
        +int? CategorieId
        +DateTime PayDate
        +decimal Amount
        +int? CardId
        +int? BankId
        +int? SchedulerId
        +DateTime CreatedAt
        +DateTime? UpdatedAt
    }

    class TransactionView {
        <<view>>
        +Guid Id
        +string Name
        +string? Description
        +string Status
        +string Type
        +string Situation
        +string? Categorie
        +DateTime PayDate
        +decimal Amount
        +string? Card
        +string? Bank
        +string? Scheduler
        +DateTime CreatedAt
        +int Records
    }

    class TransactionSituationModel {
        <<repository>>
        -CoreReplica _coreReplica
        +GetTransactionSituationById(id: int, active: bool) Task~TransactionSituationEntity?~
        +GetTransactionSituationAsync(page: int, pageSize: int, active: bool) Task~Tuple~
    }

    class TransactionSituationEntity {
        <<entity>>
        +int Id
        +string Name
        +string? Description
        +bool Active
        +DateTime CreatedAt
        +DateTime? UpdatedAt
    }

    class TransactionSituationView {
        <<view>>
        +int Id
        +string Name
        +string? Description
        +bool Active
        +int Records
    }

    class PostPaymentTransactionRequest {
        <<dto>>
        +string Name
        +string Description
        +EnumTransactionStatus TransactionStatus
        +EnumTransactionType TransactionType
        +EnumTransactionSituation TransactionSituation
        +string CategoryName
        +DateTime PayDate
        +decimal Amount
        +int Card
        +int Bank
        +EnumSchedulerType? Scheduler
    }

    class PostPaymentTransactionValidatorAsync {
        <<validator>>
        +ValidateAsync(request: PostPaymentTransactionRequest) Task~ValidationResult~
    }

    class GetPaymentTransactionRequest {
        <<dto>>
        +int? UserBankCard
        +bool? SchedulerExists
        +EnumTransactionStatus? TransactionStatusId
        +EnumTransactionType? TransactionTypeId
        +int? Category
        +EnumTransactionSituation? TransactionSituationId
        +DateTime? PayDateStart
        +DateTime? PayDateEnd
    }

    class GetPaymentTransactionValidatorAsync {
        <<validator>>
        +ValidateAsync(request: GetPaymentTransactionRequest) Task~ValidationResult~
    }

    class GetPaymentTransactionSituationRequest {
        +bool Active
        +int Page
        +int PageSize
    }

    class GetPaymentTransactionSituationAsyncResponse {
        +int Id
        +string Name
        +string? Description
        +bool Active
    }

    class GetPaymentTransactionSituationValidatorAsync {
        +ValidateAsync(request: GetPaymentTransactionSituationRequest) Task~ValidationResult~
    }

    class EnumTransactionSituation {
        <<enumeration>>
        +ENTRADA = 1
        +SAIDA = 2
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

    class EnumTransactionType {
        <<enumeration>>
        +PIX = 1
        +CARTAO_DE_CREDITO = 2
        +CARTAO_DE_DEBITO = 3
        +BOLETO = 4
        +TRANSFERENCIA_BANCARIA = 5
        +DINHEIRO = 6
        +CARTEIRA_DIGITAL = 7
        +VALE_BENEFICIO = 8
        +REEMBOLSO = 9
        +CONTESTACAO = 10
        +ASSINATURA = 11
    }

    class EnumSchedulerType {
        <<enumeration>>
        +DEFAULT = 0
        +DIARIO = 1
        +SEMANAL = 2
        +QUINZENAL = 3
        +MENSAL = 4
        +BIMESTRAL = 5
        +TRIMESTRAL = 6
        +SEMESTRAL = 7
        +ANUAL = 8
    }

    class PatchPaymentTransactionRequest {
        <<dto>>
        +Guid Id
        +EnumTransactionStatus? TransactionStatus
        +EnumTransactionSituation? TransactionSituation
        +string? CategoryName
        +DateTime? PayDate
        +decimal? Amount
        +int? Bank
        +int? Card
        +EnumTransactionType? TransactionType
        +EnumSchedulerType? Scheduler
        +string? Name
        +string? Description
    }

    class PatchPaymentTransactionValidatorAsync {
        <<validator>>
        +ValidateAsync(request: PatchPaymentTransactionRequest) Task~ValidationResult~
        -ValidatePayDate(payDate: DateTime?) bool
    }

    class PatchPaymentTransactionResponse {
        <<dto>>
        +int Code
        +string Message
    }

    class DeletePaymentTransactionRequest {
        <<dto>>
        +Guid Id
    }

    class DeletePaymentTransactionValidatorAsync {
        <<validator>>
        +ValidateAsync(request: DeletePaymentTransactionRequest) Task~ValidationResult~
    }

    class DeletePaymentTransactionResponse {
        <<dto>>
        +int Code
        +string Message
    }

    class EnumErrosApi {
        <<enumeration>>
        +POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER = 165
        +PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL = 258
        +PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER = 267
        +PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_CATEGORY = 272
        +PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED = 285
        +DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL = 315
        +DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_ALREADY_CANCELLED = 320
        +DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_200_DELETED = 322
        +POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_FOR_THIS_BANK = 323
        +PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANKCARD_NOT_FOUND = 324
        +PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK = 325
        +GETPAYMENTTRANSACTIONSTATUS_CORESERVICE_200_SUCCESS = 338
        +GETPAYMENTTRANSACTIONTYPE_CORESERVICE_200_SUCCESS = 339
        +GETPAYMENTSCHEDULER_CORESERVICE_200_SUCCESS = 340
        +GETPAYMENTTRANSACTION_CORESERVICE_200_SUCCESS = 341
        +GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_200_SUCCESS = 342
    }

    PaymentController --> IPaymentService : delegates
    PaymentService ..|> IPaymentService : implements
    PaymentService --> TransactionModel : uses
    PaymentService --> TransactionSituationModel : uses
    PaymentService --> UserBankModel : validates bank
    PaymentService --> UserBankCardModel : validates card ownership
    PaymentService ..> EnumTransactionSituation : evaluates
    PaymentService ..> EnumTransactionStatus : maps
    PaymentService ..> EnumTransactionType : maps
    PaymentService ..> EnumSchedulerType : evaluates DEFAULT
    PaymentService ..> EnumErrosApi : maps codes
    TransactionEntity <|-- TransactionModel : inherits
    TransactionSituationEntity <|-- TransactionSituationModel : inherits
    TransactionModel ..> TransactionView : queries
    TransactionSituationModel ..> TransactionSituationView : queries
    PaymentService ..> PostPaymentTransactionRequest : receives
    PaymentService ..> PostPaymentTransactionValidatorAsync : validates with
    PaymentService ..> GetPaymentTransactionRequest : receives
    PaymentService ..> GetPaymentTransactionValidatorAsync : validates with
    PaymentService ..> PatchPaymentTransactionRequest : receives
    PaymentService ..> PatchPaymentTransactionValidatorAsync : validates with
    PaymentService ..> PatchPaymentTransactionResponse : returns
    PaymentService ..> DeletePaymentTransactionRequest : receives
    PaymentService ..> DeletePaymentTransactionValidatorAsync : validates with
    PaymentService ..> DeletePaymentTransactionResponse : returns
    PaymentService ..> GetPaymentTransactionSituationRequest : receives
    PaymentService ..> GetPaymentTransactionSituationValidatorAsync : validates with
    PaymentService ..> GetPaymentTransactionSituationAsyncResponse : returns
    PostPaymentTransactionRequest --> EnumTransactionStatus : uses
    PostPaymentTransactionRequest --> EnumTransactionType : uses
    PostPaymentTransactionRequest --> EnumTransactionSituation : uses
    PostPaymentTransactionRequest --> EnumSchedulerType : uses
    GetPaymentTransactionRequest --> EnumTransactionStatus : filters by
    GetPaymentTransactionRequest --> EnumTransactionType : filters by
    GetPaymentTransactionRequest --> EnumTransactionSituation : filters by
    PatchPaymentTransactionRequest --> EnumTransactionStatus : uses
    PatchPaymentTransactionRequest --> EnumTransactionType : uses
    PatchPaymentTransactionRequest --> EnumTransactionSituation : uses
    PatchPaymentTransactionRequest --> EnumSchedulerType : uses
```
