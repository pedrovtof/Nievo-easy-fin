# Banco de Dados e Esquemas (Persistência Poliglota)

O **Nievo EasyFin** utiliza a estratégia de **Persistência Poliglota (Polyglot Persistence)**. O banco relacional principal (PostgreSQL 16) possui seus esquemas e tabelas estritamente versionados via **Alembic** e consumidos via **EF Core / Dapper** no C#.

---

## 🗄️ 1. PostgreSQL (Relacional - OLTP)

A estrutura do PostgreSQL é organizada em 5 schemas principais divididos entre os serviços:
- **Serviço Auth (`NievoEasyFin.Auth`):** Schemas `user_details` e `journey`.
- **Serviço Core (`NievoEasyFin.Core`):** Schemas `accounts`, `goals` e `payment`.

---

### 👤 Schema `user_details` (Cadastro e Status do Usuário)

Armazena as informações cadastrais fundamentais dos usuários do sistema.

```mermaid
erDiagram
    user ||--o{ user_status : "status_id"

    user {
        int id PK "SERIAL"
        string name "VARCHAR(150)"
        string email "VARCHAR(100) UNIQUE"
        bigint phone "BIGINT UNIQUE"
        int status_id FK "DEFAULT 1"
        string password "TEXT (PBKDF2 Hash)"
        bool budget_warning "BOOLEAN DEFAULT false NOT NULL"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }

    user_status {
        int id PK "SERIAL"
        string name "VARCHAR(150) UNIQUE"
        string description "VARCHAR(255)"
        bool active "BOOLEAN DEFAULT 0"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }
```

```dbml
Enum user_status_enum {
  inactive [note: 'id = 1 (EnumUserStatus.INACTIVE) - Usuário inativo']
  active [note: 'id = 2 (EnumUserStatus.ACTIVE) - Usuário ativo']
  invalid [note: 'id = 3 (EnumUserStatus.INVALID) - Aguardando validação do token']
}

Table user_details.user {
  id serial [pk, increment]
  name varchar(150) [not null]
  email varchar(100) [not null, unique]
  phone bigint [unique]
  status_id integer [not null, default: 1]
  password text
  budget_warning boolean [not null, default: false]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp [not null, default: `now()`]

  Note: 'Authenticated users table with profile metadata and budget alert preference.'
}

Table user_details.user_status {
  id serial [pk, increment, note: 'IDs explícitos (1..3) alinhados ao EnumUserStatus']
  name varchar(150) [not null, unique]
  description varchar(255)
  active boolean [not null, default: false]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp [not null, default: `now()`]
}

Ref fk_user_status: user_details.user.status_id > user_details.user_status.id

TableGroup identity_user_details {
  user_details.user
  user_details.user_status
}
```

---

### 🗺️ Schema `journey` (Jornada, SSO e Aceite de Termos)

Armazena os registros de integração social (SSO) e o histórico de auditoria de aceite dos Termos de Uso.

```mermaid
erDiagram
    user_details_user ||--o{ user_provider_sso : "user_id"
    sso_provider ||--o{ user_provider_sso : "sso_provider_id"
    user_details_user ||--o{ users_accepted_terms : "user_id"
    accept_terms ||--o{ users_accepted_terms : "accept_id"

    sso_provider {
        int id PK "SERIAL"
        string name "VARCHAR(100)"
        string description "VARCHAR(250)"
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }

    user_provider_sso {
        int id PK "SERIAL"
        int sso_provider_id FK
        int user_id FK
        string sub "VARCHAR(250)"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }

    accept_terms {
        int id PK "SERIAL"
        string code "VARCHAR(50)"
        string name "VARCHAR(150)"
        string description "VARCHAR(250)"
        int version "INT"
        string content "TEXT"
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }

    users_accepted_terms {
        int id PK "SERIAL"
        int user_id FK
        int accept_id FK
        bool accepted "BOOLEAN"
        json request_details "JSON (Host, UserAgent)"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }
```

```dbml
Enum sso_provider_enum {
  google [note: 'id = 1 (EnumSsoProvider.GOOGLE) - Google login SSO']
}

Table journey.sso_provider {
  id serial [pk, increment, note: 'IDs explícitos alinhados ao EnumSsoProvider (1=google)']
  name varchar(100) [not null]
  description varchar(250)
  active boolean [not null, default: true]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp [not null, default: `now()`]

  Note: 'SSO identity providers seeded with deterministic IDs in Auth migration cfc9672516f6.'
}

Table journey.user_provider_sso {
  id serial [pk, increment]
  sso_provider_id integer [not null]
  user_id integer [not null]
  sub varchar(250) [not null]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp [not null, default: `now()`]
}

Ref fk_user_provider_sso_provider: journey.user_provider_sso.sso_provider_id > journey.sso_provider.id
Ref fk_user_provider_sso_user: journey.user_provider_sso.user_id > user_details.user.id

TableGroup identity_journey {
  journey.sso_provider
  journey.user_provider_sso
}
```

---

### 💳 Schema `accounts` (Contas Bancárias, Tipos e Cartões)

Armazena as instituições financeiras, os tipos de conta, o catálogo de cartões de banco e as preferências atreladas aos usuários.

```mermaid
erDiagram
    bank ||--o{ bank_type : "bank_type"
    user_bank ||--o{ bank : "bank_id"
    bank_card ||--o{ bank : "bank_id"
    bank_card ||--o{ bank_card_type : "card_type"
    bank_card ||--o{ bank_card_flag : "flag_id"
    user_bank_card ||--o{ bank : "bank_id"
    user_bank_card ||--o{ bank_card : "card_id"

    bank {
        int id PK "SERIAL"
        string name "VARCHAR(150)"
        int bank_type FK
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }

    bank_type {
        int id PK "SERIAL"
        string name "VARCHAR(150)"
        string description "VARCHAR(255)"
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }

    user_bank {
        int id PK "SERIAL"
        string nick_name "VARCHAR(150)"
        bool active "BOOLEAN DEFAULT true"
        int bank_id FK
        int user_id FK
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }

    bank_card {
        int id PK "SERIAL"
        int bank_id FK
        string name "VARCHAR(150)"
        int card_type FK
        int flag_id FK
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }

    bank_card_type {
        int id PK "SERIAL"
        string name "VARCHAR(150)"
        string description "VARCHAR(255)"
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }

    bank_card_flag {
        int id PK "SERIAL"
        string name "VARCHAR(150) UNIQUE"
        string description "VARCHAR(255)"
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }

    user_bank_card {
        int id PK "SERIAL"
        int bank_id FK
        string name "VARCHAR(150)"
        int card_id FK "UNIQUE (idx_unic_user_bank_card)"
        bool active "BOOLEAN DEFAULT true"
        int user_id FK "UNIQUE (idx_unic_user_bank_card)"
        datetime expired_at "TIMESTAMP"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }
```

#### 📌 Índices de Integridade e Migrações do Schema `accounts`:
- **`accounts.user_bank_card`:**
  - `idx_unic_user_bank_card`: Índice único composto sobre `(card_id, user_id)` para garantir que um usuário não vincule o mesmo cartão bancário em duplicidade. Validado na aplicação via `UserBankCardModel.GetUserBankCardByCardIdAndUserId` antes da persistência em `CoreUserService.PostUserCard`.
- **Seeds Determinísticos (IDs Explícitos) e Downgrade Seguro:**
  - As migrações `261ef0065a37_create_bank_type_accounts.py` (`accounts.bank_type`, IDs `1..6`), `9284eee391c3_create_cards_type_accounts.py` (`accounts.bank_card_type`, IDs `1..5`) e `ec155a6d740b_insert_flag_card_registers.py` (`accounts.bank_card_flag`, IDs `1..13`) inserem IDs explícitos alinhados respectivamente aos enumeradores `EnumBankType`, `EnumBankCardType` e `EnumBankCardFlag`.
  - A migração `b1de12c452e5_create_constrains_accounts.py` executa limpeza prévia (`DELETE FROM accounts.bank_card WHERE id IS NOT NULL`) em seu `downgrade()` antes de remover as chaves estrangeiras do schema `accounts`.

```dbml
Enum bank_type_enum {
  tradicional [note: 'id = 1 (EnumBankType.TRADICIONAL)']
  digital [note: 'id = 2 (EnumBankType.DIGITAL)']
  corretora [note: 'id = 3 (EnumBankType.CORRETORA)']
  carteira_digital [note: 'id = 4 (EnumBankType.CARTEIRA_DIGITAL)']
  conta_global [note: 'id = 5 (EnumBankType.CONTA_GLOBAL)']
  beneficios [note: 'id = 6 (EnumBankType.BENEFICIOS)']
}

Enum bank_card_type_enum {
  credito [note: 'id = 1 (EnumBankCardType.CREDITO)']
  debito [note: 'id = 2 (EnumBankCardType.DEBITO)']
  multiplo [note: 'id = 3 (EnumBankCardType.MULTIPLO)']
  pre_pago [note: 'id = 4 (EnumBankCardType.PRE_PAGO)']
  beneficios [note: 'id = 5 (EnumBankCardType.BENEFICIOS)']
}

Enum bank_card_flag_enum {
  visa [note: 'id = 1 (EnumBankCardFlag.VISA)']
  mastercard [note: 'id = 2 (EnumBankCardFlag.MASTERCARD)']
  american_express [note: 'id = 3 (EnumBankCardFlag.AMERICAN_EXPRESS)']
  elo [note: 'id = 4 (EnumBankCardFlag.ELO)']
  hipercard [note: 'id = 5 (EnumBankCardFlag.HIPERCARD)']
  diners_club [note: 'id = 6 (EnumBankCardFlag.DINERS_CLUB)']
  discover [note: 'id = 7 (EnumBankCardFlag.DISCOVER)']
  jcb [note: 'id = 8 (EnumBankCardFlag.JCB)']
  aura [note: 'id = 9 (EnumBankCardFlag.AURA)']
  cabal [note: 'id = 10 (EnumBankCardFlag.CABAL)']
  unionpay [note: 'id = 11 (EnumBankCardFlag.UNIONPAY)']
  sorocred [note: 'id = 12 (EnumBankCardFlag.SOROCRED)']
  banricompras [note: 'id = 13 (EnumBankCardFlag.BANRICOMPRAS)']
}

Table accounts.bank_type {
  id serial [pk, increment, note: 'IDs explícitos (1..6) alinhados ao EnumBankType']
  name varchar(150) [not null]
  description varchar(255)
  active boolean [not null, default: true]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp [not null, default: `now()`]
}

Table accounts.bank {
  id serial [pk, increment]
  name varchar(150) [not null]
  bank_type integer [not null]
  active boolean [not null, default: true]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp [not null, default: `now()`]
}

Table accounts.bank_card_type {
  id serial [pk, increment, note: 'IDs explícitos (1..5) alinhados ao EnumBankCardType']
  name varchar(150) [not null]
  description varchar(255)
  active boolean [not null, default: true]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp [not null, default: `now()`]
}

Table accounts.bank_card_flag {
  id serial [pk, increment, note: 'IDs explícitos (1..13) alinhados ao EnumBankCardFlag']
  name varchar(150) [not null, unique]
  description varchar(255)
  active boolean [not null, default: true]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp
}

Table accounts.bank_card {
  id serial [pk, increment]
  bank_id integer [not null]
  name varchar(150) [not null]
  card_type integer [not null]
  flag_id integer [not null]
  active boolean [not null, default: true]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp [not null, default: `now()`]
}

Table accounts.user_bank {
  id serial [pk, increment]
  nick_name varchar(150) [not null, note: 'Chave de busca em DELETE /api/public/v1/User/banks?bank_name=...']
  active boolean [not null, default: true, note: 'Remoção lógica via active = false (cascateia para user_bank_card e transaction)']
  bank_id integer [not null]
  user_id integer [not null]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp [not null, default: `now()`]

  Note: 'User linked bank accounts; soft-removed via active = false without altering accounts.bank.'
}

Table accounts.user_bank_card {
  id serial [pk, increment]
  bank_id integer [not null]
  name varchar(150) [not null]
  card_id integer [not null]
  active boolean [not null, default: true, note: 'Remoção lógica via active = false (cascateia cancelamento em payment.transaction)']
  user_id integer [not null]
  expired_at timestamp [not null]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp [not null, default: `now()`]

  indexes {
    (card_id, user_id) [unique, name: 'idx_unic_user_bank_card']
  }

  Note: 'User linked bank cards with composite uniqueness on (card_id, user_id).'
}

Ref fk_bank_bank_type: accounts.bank.bank_type > accounts.bank_type.id
Ref fk_user_bank_bank: accounts.user_bank.bank_id > accounts.bank.id
Ref fk_bank_card_bank: accounts.bank_card.bank_id > accounts.bank.id
Ref fk_bank_card_type: accounts.bank_card.card_type > accounts.bank_card_type.id
Ref fk_bank_card_flag: accounts.bank_card.flag_id > accounts.bank_card_flag.id
Ref fk_user_bank_card_bank: accounts.user_bank_card.bank_id > accounts.bank.id
Ref fk_user_bank_card_card: accounts.user_bank_card.card_id > accounts.bank_card.id

TableGroup core_accounts {
  accounts.bank_type
  accounts.bank
  accounts.user_bank
  accounts.bank_card_type
  accounts.bank_card_flag
  accounts.bank_card
  accounts.user_bank_card
}
```

---

### 🎯 Schema `goals` (Metas Financeiras e Categorias)

O schema `goals` armazena as metas de economia e tetos orçamentários definidos pelos usuários, assim como a árvore de categorias financeiras associadas.

```mermaid
erDiagram
    goals ||--o{ category : "goal_id"
    category ||--o{ category : "parent_category"

    goals {
        int id PK "SERIAL"
        string name "VARCHAR(150)"
        string description "VARCHAR(255)"
        bool active "BOOLEAN DEFAULT true"
        int user_id "INTEGER (idx_goals_user)"
        int amount "INTEGER"
        bool is_percent "BOOLEAN"
        date expire_at "DATE (idx_goals_expire_at)"
        datetime created_at "TIMESTAMP DEFAULT now()"
        datetime updated_at "TIMESTAMP"
    }

    category {
        int id PK "SERIAL"
        string name "VARCHAR(150)"
        string description "VARCHAR(255)"
        bool active "BOOLEAN DEFAULT true (idx_goals_category_active)"
        int user_id "INTEGER (idx_goals_category_user)"
        int goal_id FK "INTEGER (fk_goals_category)"
        int parent_category FK "INTEGER (idx_goals_category_parent)"
        datetime created_at "TIMESTAMP DEFAULT now()"
        datetime updated_at "TIMESTAMP"
    }
```

#### 📌 Índices e Otimizações de Performance:
- **`goals.goals`:**
  - `idx_goals_user`: Otimiza buscas e filtros por usuário (`user_id`).
  - `idx_goals_active`: Filtra metas ativas vs arquivadas (`active`).
  - `idx_goals_expire_at`: Otimiza ordenações e alertas de metas com prazo de expiração (`expire_at`).
- **`goals.category`:**
  - `idx_goals_category_parent`: Acelera a navegação hierárquica na árvore de subcategorias (`parent_category`).
  - `idx_goals_category_active`: Filtra categorias ativas (`active`).
  - `idx_goals_category_user`: Garante agilidade em listagens e validações de unicidade por usuário (`user_id`).

#### 🔒 Permissões e Segurança de Banco:
- O schema concede `USAGE` para o usuário `cross_database_user` e `app_core_service_efn`.
- Permissões de `SELECT, INSERT, UPDATE` concedidas para `app_core_service_efn` nas tabelas `goals.goals` e `goals.category`.
- Permissões de `SELECT, USAGE` em todas as *sequences* concedidas para `app_core_service_efn`.

---

### 💳 Schema `payment` (Transações e Fluxo de Caixa)

O schema `payment` armazena as transações financeiras dos usuários (`payment.transaction`) e as tabelas de domínio associadas: status (`payment.transaction_status`), tipo (`payment.transaction_type`), situação de fluxo de caixa (`payment.transaction_situation` — `Entrada` / `Saida`) e recorrência (`payment.scheduler_type`).

```mermaid
erDiagram
    transaction_status ||--o{ transaction : "transaction_status_id"
    transaction_type ||--o{ transaction : "transaction_type_id"
    transaction_situation ||--o{ transaction : "transaction_situation_id"
    scheduler_type ||--o{ transaction : "scheduler_id"

    transaction_situation {
        int id PK "SERIAL"
        string name "VARCHAR(150) (Entrada, Saida)"
        string description "VARCHAR(255)"
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP DEFAULT now()"
        datetime updated_at "TIMESTAMP"
    }

    transaction_status {
        int id PK "SERIAL"
        string name "VARCHAR(150)"
        string description "VARCHAR(255)"
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP DEFAULT now()"
        datetime updated_at "TIMESTAMP"
    }

    transaction_type {
        int id PK "SERIAL"
        string name "VARCHAR(150)"
        string description "VARCHAR(255)"
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP DEFAULT now()"
        datetime updated_at "TIMESTAMP"
    }

    scheduler_type {
        int id PK "SERIAL"
        string name "VARCHAR(150)"
        string description "VARCHAR(255)"
        string cron_tab "VARCHAR(100)"
        bool active "BOOLEAN DEFAULT true"
        datetime created_at "TIMESTAMP DEFAULT now()"
        datetime updated_at "TIMESTAMP"
    }

    transaction {
        uuid id PK "UUID"
        string name "VARCHAR(150)"
        string description "VARCHAR(255)"
        int user_id "INT"
        int transaction_status_id FK "INT"
        int transaction_type_id FK "INT"
        int transaction_situation_id FK "INT (fk_payment_transaction_situation)"
        int categorie_id FK "INT"
        datetime pay_date "TIMESTAMP"
        decimal amount "DECIMAL"
        int card_id FK "INT"
        int bank_id FK "INT"
        int scheduler_id FK "INT"
        datetime created_at "TIMESTAMP"
        datetime updated_at "TIMESTAMP"
    }
```

```dbml
Enum transaction_situation_enum {
  entrada [note: 'id = 1 (EnumTransactionSituation.ENTRADA)']
  saida [note: 'id = 2 (EnumTransactionSituation.SAIDA)']
}

Enum transaction_status_enum {
  efetivado [note: 'id = 1 (EnumTransactionStatus.EFETIVADO)']
  pendente [note: 'id = 2 (EnumTransactionStatus.PENDENTE)']
  agendado [note: 'id = 3 (EnumTransactionStatus.AGENDADO)']
  atrasado [note: 'id = 4 (EnumTransactionStatus.ATRASADO)']
  cancelado [note: 'id = 5 (EnumTransactionStatus.CANCELADO)']
  estornado [note: 'id = 6 (EnumTransactionStatus.ESTORNADO)']
}

Enum transaction_type_enum {
  pix [note: 'id = 1 (EnumTransactionType.PIX)']
  cartao_de_credito [note: 'id = 2 (EnumTransactionType.CARTAO_DE_CREDITO)']
  cartao_de_debito [note: 'id = 3 (EnumTransactionType.CARTAO_DE_DEBITO)']
  boleto [note: 'id = 4 (EnumTransactionType.BOLETO)']
  transferencia_bancaria [note: 'id = 5 (EnumTransactionType.TRANSFERENCIA_BANCARIA)']
  dinheiro [note: 'id = 6 (EnumTransactionType.DINHEIRO)']
  carteira_digital [note: 'id = 7 (EnumTransactionType.CARTEIRA_DIGITAL)']
  vale_beneficio [note: 'id = 8 (EnumTransactionType.VALE_BENEFICIO)']
  reembolso [note: 'id = 9 (EnumTransactionType.REEMBOLSO)']
  contestacao [note: 'id = 10 (EnumTransactionType.CONTESTACAO)']
  assinatura [note: 'id = 11 (EnumTransactionType.ASSINATURA)']
}

Enum scheduler_type_enum {
  diario [note: 'id = 1 (EnumSchedulerType.DIARIO) - 0 0 * * *']
  semanal [note: 'id = 2 (EnumSchedulerType.SEMANAL) - 0 0 * * 0']
  quinzenal [note: 'id = 3 (EnumSchedulerType.QUINZENAL) - 0 0 1,15 * *']
  mensal [note: 'id = 4 (EnumSchedulerType.MENSAL) - 0 0 1 * *']
  bimestral [note: 'id = 5 (EnumSchedulerType.BIMESTRAL) - 0 0 1 */2 *']
  trimestral [note: 'id = 6 (EnumSchedulerType.TRIMESTRAL) - 0 0 1 */3 *']
  semestral [note: 'id = 7 (EnumSchedulerType.SEMESTRAL) - 0 0 1 */6 *']
  anual [note: 'id = 8 (EnumSchedulerType.ANUAL) - 0 0 1 1 * (EnumSchedulerType.DEFAULT = 0 é sentinela de aplicação e grava scheduler_id = NULL)']
}

Table payment.transaction_situation {
  id serial [pk, increment, note: 'IDs explícitos (1..2) alinhados ao EnumTransactionSituation']
  name varchar(150) [not null, note: 'Entrada ou Saida']
  description varchar(255)
  active boolean [not null, default: true]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp

  Note: 'Transaction situation domain table (Entrada / Saida).'
}

Table payment.transaction_status {
  id serial [pk, increment, note: 'IDs explícitos (1..6) alinhados ao EnumTransactionStatus']
  name varchar(150) [not null]
  description varchar(255)
  active boolean [not null, default: true]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp
}

Table payment.transaction_type {
  id serial [pk, increment, note: 'IDs explícitos (1..11) alinhados ao EnumTransactionType']
  name varchar(150) [not null]
  description varchar(255)
  active boolean [not null, default: true]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp
}

Table payment.scheduler_type {
  id serial [pk, increment, note: 'IDs explícitos (1..8) alinhados ao EnumSchedulerType; 0 (DEFAULT) grava scheduler_id = NULL']
  name varchar(150) [not null]
  description varchar(255)
  cron_tab varchar(100) [not null]
  active boolean [not null, default: true]
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp
}

Table payment.transaction {
  id uuid [pk, default: `gen_random_uuid()`]
  name varchar(150) [not null]
  description varchar(255)
  user_id integer [not null]
  transaction_status_id integer [not null, note: 'Não possui coluna active; cancelamento grava status 5 (EnumTransactionStatus.CANCELADO)']
  transaction_type_id integer [not null]
  transaction_situation_id integer [not null]
  categorie_id integer
  pay_date timestamp [not null]
  amount decimal [not null]
  card_id integer
  bank_id integer
  scheduler_id integer [note: 'NULL quando omitido ou enviado como EnumSchedulerType.DEFAULT (0)']
  created_at timestamp [not null, default: `now()`]
  updated_at timestamp
}

Ref fk_payment_transaction_status: payment.transaction.transaction_status_id > payment.transaction_status.id
Ref fk_payment_transaction_type: payment.transaction.transaction_type_id > payment.transaction_type.id
Ref fk_payment_transaction_situation: payment.transaction.transaction_situation_id > payment.transaction_situation.id
Ref fk_payment_transaction_scheduler: payment.transaction.scheduler_id > payment.scheduler_type.id

TableGroup core_payment {
  payment.transaction_situation
  payment.transaction_status
  payment.transaction_type
  payment.scheduler_type
  payment.transaction
}
```

#### 📌 Seeds Determinísticos (IDs Explícitos) do Schema `payment` e `Auth`:
- **`payment.transaction_situation`** (`ee02405d95e2_insert_situation_values.py`): IDs explícitos `1..2` (`EnumTransactionSituation`).
- **`payment.transaction_status`** (`ce28e30461d9_insert_transaction_status.py`): IDs explícitos `1..6` (`EnumTransactionStatus`).
- **`payment.transaction_type`** (`a98361d60409_insert_transaction_type.py`): IDs explícitos `1..11` (`EnumTransactionType`).
- **`payment.scheduler_type`** (`130900e3dce0_insert_scheduler_type.py`): IDs explícitos `1..8` (`EnumSchedulerType`). O valor sentinela `EnumSchedulerType.DEFAULT = 0` existe exclusivamente na camada de aplicação para omitir ou limpar o vínculo (`scheduler_id = NULL`), sem linha correspondente no banco.
- **`journey.sso_provider` e `user_details.user_status`** (`cfc9672516f6_insert_basicos.py` no Auth): IDs explícitos `1` (`EnumSsoProvider.GOOGLE`) e `1..3` (`EnumUserStatus`).

---

## 🔍 2. Ligações e Queries dos Models C# (Dapper & EF Core)

Abaixo estão detalhadas as principais consultas executadas pelos Models da aplicação em `NievoEasyFin.Application/Models`:

### A. Consulta de Usuário SSO (`UserModel.cs`)
Realiza um JOIN cruzado entre os esquemas `user_details` e `journey`:

```sql
SELECT 
    u.id, u.name, u.email, u.phone, u.status_id, u.created_at, u.updated_at, u.password
FROM
    user_details."user" u
INNER JOIN journey.user_provider_sso ups 
    ON u.id = ups.user_id 
WHERE 1=1
    AND ups.sso_provider_id = @providerId
    AND ups.sub = @subId
    AND u.status_id = 2; -- EnumUserStatus.ACTIVE
```

### B. Consulta de Contas Bancárias do Usuário (`UserBankModel.cs`)
Realiza JOINs internos dentro do esquema `accounts`:

```sql
SELECT
    b.name AS Name,
    b.bank_type AS BankType,
    ub.nick_name AS NickName,
    bt.name AS BankTypeName
FROM accounts.user_bank ub
    INNER JOIN accounts.bank b ON ub.bank_id = b.id
    INNER JOIN accounts.bank_type bt ON b.bank_type = bt.id
WHERE
    ub.user_id = @userId
    AND ub.active = true
    AND b.active = true
    AND bt.active = true;
```

### C. Consulta de Cartões de Usuário (`UserBankCardModel.cs`)
Combina 5 tabelas do esquema `accounts` com paginação por *Window Function* (`count(*) over()`):

```sql
SELECT 
    ubc.id AS UserBankCardId,
    ubc.name AS UserBankCardName,
    ubc.active AS Active,
    ubc.expired_at AS ExpiredAt,
    b.name AS BankName,
    bc.name AS BankCardName,
    bct.name AS BankCardType,
    bcf.name AS BankCardFlag,
    COUNT(*) OVER() AS Records
FROM accounts.user_bank_card ubc
    INNER JOIN accounts.bank b ON ubc.bank_id = b.id 
    INNER JOIN accounts.bank_card bc ON ubc.card_id = bc.id AND ubc.bank_id = bc.bank_id
    INNER JOIN accounts.bank_card_type bct ON bc.card_type = bct.id 
    INNER JOIN accounts.bank_card_flag bcf ON bc.flag_id = bcf.id 
WHERE ubc.user_id = @userId
    AND ubc.active = @active
    AND b.active = true
    AND bc.active = true
    AND bct.active = true
    AND bcf.active = true
LIMIT @limit OFFSET @offset;
```

### D. Consulta Paginada de Metas do Usuário (`GoalModel.cs`)
Executa consulta direta via Dapper na tabela `goals.goals` calculando o total de registros com *Window Function*:

```sql
SELECT 
    g.id AS Id,
    g.name AS Name,
    g.description AS Description,
    g.active AS Active,
    g.amount AS Amount,
    g.is_percent AS IsPercent,
    g.expire_at AS ExpireAt,
    g.created_at AS CreatedAt,
    g.updated_at AS UpdatedAt,
    COUNT(*) OVER() AS Records
FROM goals.goals g
WHERE g.user_id = @userId
    AND g.active = @active
ORDER BY g.id
LIMIT @limit OFFSET @offset;
```

### E. Consulta Paginada de Categorias com Metas Associadas (`CategoryModel.cs`)
Realiza um `LEFT JOIN` entre `goals.category` e `goals.goals` para trazer o nome e a descrição da meta vinculada (quando houver), com contagem total de registros via *Window Function*:

```sql
SELECT 
    c.id AS Id,
    c.name AS Name,
    c.description AS Description,
    c.active AS Active,
    c.parent_category AS ParentCategory,
    g.name AS GoalName,
    g.description AS GoalDescription,
    c.created_at AS CreatedAt,
    c.updated_at AS UpdatedAt,
    COUNT(*) OVER() AS Records
FROM goals.category c
    LEFT JOIN goals.goals g ON c.goal_id = g.id
WHERE c.user_id = @userId
    AND c.active = @active
ORDER BY c.id
LIMIT @limit OFFSET @offset;
```

### F. Consulta Paginada de Situações de Transação (`TransactionSituationModel.cs`)
Consulta Dapper executada sobre a réplica de leitura (`CoreReplica`) na tabela de domínio `payment.transaction_situation` (`Entrada` / `Saida`):

```sql
SELECT
    ts.id AS Id,
    ts.name AS Name,
    ts.description AS Description,
    ts.active AS Active,
    COUNT(*) OVER() AS Records
FROM payment.transaction_situation ts
WHERE ts.active = @active
ORDER BY ts.id
LIMIT @limit OFFSET @offset;
```

### G. Consulta Paginada de Transações Financeiras (`TransactionModel.cs`)
Une `payment.transaction` com `payment.transaction_status`, `payment.transaction_type`, `payment.transaction_situation`, `goals.category`, `accounts.user_bank_card`, `accounts.user_bank` e `payment.scheduler_type`, permitindo filtros opcionais dinâmicos (incluindo `transaction_situation_id`):

```sql
SELECT
    t.id AS Id,
    t.name AS Name,
    t.description AS Description,
    ts.name AS Status,
    tt.name AS Type,
    tsi.name AS Situation,
    gc.name AS Categorie,
    t.pay_date AS PayDate,
    t.amount AS Amount,
    aubc.name AS Card,
    aub.nick_name AS Bank,
    pst.name AS Scheduler,
    CAST(t.created_at AS DATE) AS CreatedAt,
    COUNT(*) OVER() AS Records
FROM payment."transaction" t
    INNER JOIN payment.transaction_status ts ON ts.id = t.transaction_status_id
    INNER JOIN payment.transaction_type tt ON tt.id = t.transaction_type_id
    INNER JOIN payment.transaction_situation tsi ON tsi.id = t.transaction_situation_id
    INNER JOIN goals.category gc ON gc.id = t.categorie_id AND gc.user_id = t.user_id
    LEFT JOIN accounts.user_bank_card aubc ON aubc.id = t.card_id AND aubc.user_id = t.user_id
    LEFT JOIN accounts.user_bank aub ON aub.id = t.bank_id AND aub.user_id = t.user_id
    LEFT JOIN payment.scheduler_type pst ON pst.id = t.scheduler_id
WHERE t.user_id = @userId
ORDER BY t.created_at DESC
LIMIT @limit OFFSET @offset;
```

### H. Operações de Atualização de Entidades Core (EF Core `ExecuteUpdateAsync` — Sem Migrações)
As operações de atualização das 5 entidades do Core utilizam a estrutura existente no Alembic head `ee02405d95e2` (nenhuma migração ou alteração de schema/colunas/índices/grants foi necessária, pois todas as tabelas já possuem coluna `updated_at` e permissão `UPDATE` para `app_core_service_efn`). Todas as consultas de verificação rodam em `CoreReplica` e as atualizações executam no nó primário `CoreOrigin` preservando `active = true` (sem inativação):

- **`UserBankModel.GetUserBankByIdAndUserIdAsync` / `UpdateUserBankAsync` (`accounts.user_bank`):** Consulta conta ativa por `(id, user_id, active = true)` com `.AsNoTracking()` em `CoreReplica` (usada na validação cartão ↔ conta do `PATCH /api/public/v1/Payment`) e atualiza `nick_name` e `updated_at = DateTime.Now` filtrando por `user_id = @userId AND bank_id = @bankId AND active = true`.
- **`UserBankCardModel.GetUserBankCardByIdAndUserIdAsync` / `UpdateUserBankCardAsync` (`accounts.user_bank_card`):** Consulta estritamente pela chave primária `(id, user_id, active = true)` com `.AsNoTracking()` em `CoreReplica` e atualiza `name`, `expired_at` e `updated_at = DateTime.Now` filtrando por `id = @id AND user_id = @userId AND active = true` (sem alterar `accounts.bank_card` ou `accounts.bank`).
- **`GoalModel.GetGoalValidByIdAndUserIdAsync` / `GetGoalValidByUserAndNameExcludingIdAsync` / `UpdateGoalAsync` (`goals.goals`):** Atualiza `name`, `description`, `amount`, `is_percent`, `expire_at` e `updated_at = DateTime.Now` filtrando por `id = @goalId AND user_id = @userId AND active = true`.
- **`CategoryModel.GetCategoryValidByIdAndUserIdAsync` / `GetCategoryValidByNameAndUserIdExcludingIdAsync` / `GetActiveCategoryParentMapByUserIdAsync` / `UpdateCategoryAsync` (`goals.category`):** Carrega o mapa `(id -> parent_category)` em consulta única (`AsNoTracking`) para detecção de ciclos hierárquicos e atualiza `name`, `description`, `goal_id`, `parent_category` e `updated_at = DateTime.Now` filtrando por `id = @categoryId AND user_id = @userId AND active = true`.
- **`TransactionModel.GetPaymentTransactionByIdAndUserIdAsync` / `UpdatePaymentTransactionAsync` (`payment.transaction`):** Realiza leitura desconectada via `.AsNoTracking()` em `CoreReplica` (`GetPaymentTransactionByIdAndUserIdAsync`) e atualiza em `CoreOrigin` os campos `name`, `description`, `transaction_status_id`, `transaction_type_id`, `categorie_id`, `pay_date`, `amount`, `card_id`, `bank_id`, `scheduler_id`, `transaction_situation_id` e `updated_at = DateTime.Now` filtrando por `id = @id AND user_id = @userId` (gravando `card_id = NULL` quando `card = 0` e `scheduler_id = NULL` quando `scheduler = EnumSchedulerType.DEFAULT (0)`).

### I. Operações de Remoção Lógica e Cancelamento em Cascata (EF Core `ExecuteUpdateAsync` — Sem Migrações)
As operações de remoção (`DELETE`) das 5 entidades do Core também utilizam integralmente o schema existente no Alembic head `ee02405d95e2` — **nenhuma nova migração Alembic foi criada ou alterada**, pois `accounts.user_bank`, `accounts.user_bank_card`, `goals.goals` e `goals.category` já possuem as colunas `active` e `updated_at`, e `payment.transaction` intencionalmente não possui coluna `active`, adotando o status `transaction_status_id = 5` (`EnumTransactionStatus.CANCELADO`) + `updated_at`. Todas as leituras de pré-verificação e coleta de subárvore/cascata rodam com `.AsNoTracking()` em `CoreReplica` e todas as mutações em lote executam via `ExecuteUpdateAsync` no nó primário `CoreOrigin`:

- **`UserBankModel.GetActiveUserBanksByUserAndNickNameAsync` / `InactivateUserBanksByIdAsync` / `HasActiveUserBankByUserAndBankAsync` (`accounts.user_bank`):** Busca contas ativas por `(user_id, nick_name, active = true)` na réplica, seleciona deterministicamente uma única conta alvo (`OrderBy(x => x.Id).First()`), executa `UPDATE accounts.user_bank SET active = false, updated_at = @now WHERE user_id = @userId AND id = @userBankId AND active = true` em `CoreOrigin` e verifica em `CoreOrigin` (`HasActiveUserBankByUserAndBankAsync`) se o usuário ainda mantém outra conta ativa para o mesmo `bank_id` antes de cascatear para cartões (nunca altera `accounts.bank` ou `accounts.bank_card`).
- **`UserBankCardModel.InactivateUserBankCardAsync` / `GetActiveUserBankCardIdsByUserAndBankIdsAsync` / `InactivateUserBankCardsByIdsAsync` (`accounts.user_bank_card`):** Suporta tanto a inativação unitária por `(id, user_id, active = true)` (`DELETE /api/public/v1/User/bank-card`) quanto a coleta dos cartões ativos por `(user_id, bankId)` (executada apenas quando não há outra conta ativa no mesmo `bank_id`) seguida da inativação em lote `UPDATE accounts.user_bank_card SET active = false, updated_at = @now WHERE user_id = @userId AND id IN (@userBankCardIds) AND active = true` na cascata de remoção de banco.
- **`GoalModel.InactivateGoalAsync` (`goals.goals`):** Executa `UPDATE goals.goals SET active = false, updated_at = @now WHERE id = @goalId AND user_id = @userId AND active = true` em `CoreOrigin`.
- **`CategoryModel.GetActiveCategoryHierarchyNodesByUserIdAsync` / `InactivateCategoriesByIdsAsync` (`goals.category`):** Carrega todos os nós ativos `(id, goal_id, parent_category)` do usuário em consulta única desconectada na `CoreReplica` (evitando consultas N+1), permitindo à camada de serviço coletar toda a subárvore de descendentes via BFS segura contra ciclos (`CoreUserService.CollectCategorySubtreeIds`) e inativá-la em um único comando `UPDATE goals.category SET active = false, updated_at = @now WHERE user_id = @userId AND id IN (@categoryIds) AND active = true` em `CoreOrigin` (preservando integralmente `payment.transaction`).
- **`TransactionModel.CancelPaymentTransactionAsync` / `CancelTransactionsByUserAndCardIdAsync` / `CancelTransactionsByUserBankOrCardIdsAsync` (`payment.transaction`):** Atualiza em `CoreOrigin` `transaction_status_id = 5` (`CANCELADO`) e `updated_at = @now` filtrando estritamente `transaction_status_id != 5` para cancelamento individual por `(id, user_id)`, em lote por `(user_id, card_id)` na remoção de cartão, ou em lote por `(user_id, bank_id = @userBankId OR card_id IN @userBankCardIds)` na remoção de conta bancária (cobrindo transações diretas com `card_id = NULL` e transações dos cartões efetivamente inativados). Todas as transações canceladas permanecem visíveis em `GET /api/public/v1/Payment`.

---

## ⚡ 3. Redis 8.2 (Cache e Dados Voláteis)

- **Entidades Bancárias (`BankCacheEntity`):** Cache com a chave `bank:{name}:{type}` para evitar reconsultas no PostgreSQL.
- **Tipos de Banco (`BankTypeCacheEntity`):** Cache com a chave `bank_type:{id}`.
- **PINs de Ativação (`TokenSingupUserEntity`):** Chave `singup_token:{email}` (TTL de 15 min).
- **PINs de Redefinição (`TokenPasswordResetEntity`):** Chave `reset_password:{email}` (TTL curto).
- **Rate Limiting do Kong Gateway 3.7:** Contadores por IP armazenados no database `1` (`redis-main:6379`).

---

## 📊 4. Nota Histórica — Remoção do ClickHouse / Zookeeper

Os serviços legados **ClickHouse** (`clickhouse_nodea` / `clickhouse_nodeb`) e **Apache Zookeeper** foram descontinuados e removidos da infraestrutura Docker Compose e Kubernetes. Todas as agregações analíticas do produto são executadas pelo microsserviço `NievoEasyFin.Analytics` (`.NET 11`) em arquitetura **somente-réplica** diretamente sobre `AuthReplica` e `CoreReplica` no PostgreSQL 16.9 (`postgres-nodeb`).
