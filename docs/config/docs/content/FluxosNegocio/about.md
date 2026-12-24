# Sobre o Produto e Casos de Uso

---

## 🎯 Objetivo

Plataforma PaaS para controle financeiro pessoal e de pequenos empreendedores, criada para substituir planilhas manuais propensas a erros de cálculo e de manutenção anual.

---

## 👥 Público-Alvo

Famílias e pequenos empreendedores com necessidade de centralizar a gestão de caixa, prever custos mensais, categorizar despesas e monitorar o atingimento de metas financeiras.

---

## 💡 Funcionalidades do Produto

### 1. Funcionalidades Principais (Core e Auth)
- **Autenticação:** Cadastro tradicional por e-mail/senha e login social via SSO Google.
- **Validação e Segurança:** Confirmação de e-mail por PIN temporário e redefinição de senha com envio por SMTP.
- **Auditoria de Termos:** Obrigatoriedade de aceite dos Termos de Uso com registro de IP/Host e User-Agent.
- **Contas Bancárias:** Vínculo de contas do usuário a instituições financeiras cadastradas (`UserBank`).
- **Cartões de Crédito/Débito:** Gestão de cartões por banco, tipo de cartão e bandeira (`UserBankCard`).
- **Gestão Financeira:** Registro de receitas e despesas com categorização e tags.
- **Metas e Orçamentos:** Definição de limites orçamentários por categoria com acompanhamento em tempo real.
- **Analytics e Dashboards:** Visualização de gráficos dinâmicos de consumo, resumo analítico diário de saldo (`GET /api/public/v1/payment/summary-balance` com granularidade `YYYY-MM-DD`), resumo analítico mensal por metas ativas e categorias (`GET /api/public/v1/payment/summary-goals` com granularidade `YYYY-MM`, filtros opcionais de status/situação e resolução de subcategorias em memória em `NievoEasyFin.Analytics` via réplicas somente-leitura `AuthReplica`/`CoreReplica`, detalhado em [Endpoints de Saúde e Analytics](../ApiIntegracoes/analytics_endpoints.md)) e previsões históricas.

### 2. Funcionalidades Opcionais e Futuras
- Notificações e alertas por e-mail de metas excedidas.
- Integração com Open Finance (PIX e conciliação bancária automática).
- Cotação de moedas e valorização cambial (BRL / USD / EUR).
- Monitoramento de inflação e rendimento de investimentos.

---

## 🖼️ Diagramas do Sistema

### 1. Casos de Uso

#### Serviço de Autenticação (Auth)
![Caso de Uso Login](../../images/caso_uso_login.png)

#### Serviço Core (Contas e Transações)
![Caso de Uso Core](../../images/caso_uso_core.png)

#### Serviço de Dados (Analytics)
![Caso de Uso Data](../../images/caso_uso_data.png)

---

### 2. Diagramas de Sequência

#### Fluxo de Autenticação e SSO

```mermaid
sequenceDiagram
    participant Usuario as Usuário
    participant Frontend as Frontend (React / Vite)
    participant GoogleSSO as Google OAuth2
    participant Kong as Kong API Gateway
    participant Auth as AuthService (C#)
    participant DB as Postgres (journey)

    Usuario->>Frontend: Clica em "Entrar com Google"
    Frontend->>GoogleSSO: Solicita autenticação OAuth
    GoogleSSO-->>Frontend: Retorna access_token
    Frontend->>Kong: POST /api/public/v1/Authenticator/singin-sso (token)
    Kong->>Auth: Encaminha requisição
    Auth->>GoogleSSO: Valida token e verifica client_id (aud)
    GoogleSSO-->>Auth: Retorna dados do usuário (email, sub, name)
    Auth->>DB: Consulta vínculo na tabela journey.user_provider_sso
    alt Usuário cadastrado
        DB-->>Auth: Retorna entidade do usuário
    else Usuário novo
        Auth->>DB: Registra usuário e vínculo SSO
        DB-->>Auth: Confirmação de persistência
    end
    Auth->>Auth: Emite JWT assinado (HS256)
    Auth-->>Frontend: Retorna Token JWT e status 200 OK
    Frontend-->>Usuario: Acesso liberado ao Dashboard
```

#### Fluxo de Cadastro de Conta Bancária e Cartão

```mermaid
sequenceDiagram
    participant Usuario as Usuário
    participant Frontend as Frontend (React / Vite)
    participant Kong as Kong API Gateway
    participant Core as CoreService (C#)
    participant DB as Postgres (accounts)

    Usuario->>Frontend: Seleciona Banco e insere apelido da conta
    Frontend->>Kong: POST /api/public/v1/User/banks (Bearer JWT)
    Kong->>Kong: Valida JWT token
    Kong->>Core: Encaminha DTO + claim email
    Core->>DB: Verifica existência do banco e usuário
    alt Banco e Usuário válidos
        Core->>DB: Insere registro em accounts.user_bank
        DB-->>Core: Confirmação de criação
        Core-->>Frontend: Retorna HTTP 200 OK (Criado com Sucesso)
        Frontend-->>Usuario: Exibe confirmação na tela
    else Erro de validação ou item duplicado
        Core-->>Frontend: Retorna HTTP 400 Bad Request
        Frontend-->>Usuario: Exibe mensagem de erro
    end
```

#### Fluxo de Criação de Metas e Categorias Financeiras

```mermaid
sequenceDiagram
    participant Usuario as Usuário
    participant Frontend as Frontend (React / Vite)
    participant Kong as Kong API Gateway
    participant Core as CoreService (C#)
    participant DB as Postgres (goals)

    Usuario->>Frontend: Cadastra Meta de Economia (nome, valor, prazo)
    Frontend->>Kong: POST /api/public/v1/User/goal (Bearer JWT)
    Kong->>Core: Encaminha requisição autenticada
    Core->>DB: Valida regras e insere em goals.goals (GoalModel)
    DB-->>Core: Confirmação de persistência
    Core-->>Frontend: Retorna HTTP 200 OK (Meta Criada)

    Usuario->>Frontend: Cria Categoria vinculando à Meta recém-criada
    Frontend->>Kong: POST /api/public/v1/User/category (goal_id, name)
    Kong->>Core: Encaminha requisição autenticada
    Core->>DB: Valida exclusividade mútua e insere em goals.category (CategoryModel)
    DB-->>Core: Confirmação de persistência
    Core-->>Frontend: Retorna HTTP 200 OK (Categoria Criada)
    Frontend-->>Usuario: Atualiza árvore orçamentária no Dashboard
```

#### Fluxo de Consulta Analítica de Gastos

```mermaid
sequenceDiagram
    autonumber
    actor Usuario as Usuario
    participant Frontend as Frontend (React 19 / Vite 7)
    participant Kong as Kong API Gateway 3.7
    participant Analytics as NievoEasyFin.Analytics (.NET 11)
    participant PgReplica as PostgreSQL Read-Replica (AuthReplica / CoreReplica)

    Usuario ->>+ Frontend: Acessa Dashboard Analitico (/)
    Frontend ->>+ Kong: GET /analytics/api/public/v1/payment/summary-balance (Bearer JWT)
    Kong ->>+ Analytics: Reescreve URI para /api/public/v1/payment/summary-balance
    alt Token JWT ausente ou invalido
        Analytics -->> Kong: 401 Unauthorized (ResponseApiError code [358])
        Kong -->> Frontend: 401 Unauthorized
        Frontend -->> Usuario: Redireciona para login / exibe alerta
    else Token valido
        Analytics ->>+ PgReplica: Valida usuario ativo (AuthReplica) e agrega saldos diarios (CoreReplica)
        PgReplica -->>- Analytics: Serie diaria agregada (YYYY-MM-DD)
        Analytics -->>- Kong: 200 OK (ResponseApiSucess paginado)
        Kong -->>- Frontend: Retorna JSON com resumo diario
        Frontend -->>- Usuario: Renderiza KPIs e grafico dinamico no Dashboard
    end
```

---

### 3. Diagrama de Componentes

```mermaid
flowchart TD
    subgraph ClientLayer["Camada de Apresentacao"]
        ReactApp["React 19 / Vite 7 / MUI (Nginx 1.27 + window.__ENV__)"]
    end

    subgraph GatewayLayer["Camada de Entrada & Seguranca"]
        KongGW["Kong API Gateway 3.7 (DB-less - 36 rotas / 52 endpoints)"]
        RedisLimit[("Redis 8.2 (Rate Limiting DB 1 & Cache)")]
        KongGW --> RedisLimit
    end

    subgraph ServiceLayer["Camada de Servicos (Backend .NET 11 + Runners Alembic)"]
        AuthApp["NievoEasyFin.Auth (C# .NET 11)"]
        CoreApp["NievoEasyFin.Core (C# .NET 11)"]
        AnalyticsApp["NievoEasyFin.Analytics (C# .NET 11)"]
        AlembicApp["Alembic Runners (Python 3.15 - Auth & Core)"]
    end

    subgraph StorageLayer["Camada de Dados (Persistencia Poliglota)"]
        PostgresPrimary[("PostgreSQL 16.9 Primary (postgres-nodea)")]
        PostgresReplica[("PostgreSQL 16.9 Read-Replica (postgres-nodeb)")]
    end

    ReactApp -->|"HTTP REST"| KongGW
    KongGW -->|"/auth/api/..."| AuthApp
    KongGW -->|"/core/api/..."| CoreApp
    KongGW -->|"/analytics/api/..."| AnalyticsApp

    AuthApp -->|"EF Core / Npgsql (Escrita)"| PostgresPrimary
    AuthApp -->|"Read-Replica"| PostgresReplica
    AuthApp -->|"Cache / PINs"| RedisLimit

    CoreApp -->|"EF Core / Dapper (Escrita)"| PostgresPrimary
    CoreApp -->|"Read-Replica"| PostgresReplica
    CoreApp -->|"Cache Bancos"| RedisLimit

    AnalyticsApp -->|"Somente Replica: AuthReplica / CoreReplica"| PostgresReplica
    AlembicApp -->|"alembic upgrade / downgrade"| PostgresPrimary
    PostgresPrimary -.->|"Streaming Replication"| PostgresReplica
```

---

### 4. Diagrama de Implantação (Deployment Diagram)

```mermaid
flowchart TD
    subgraph RuntimeCluster["Docker Compose / Kubernetes (Namespace nievo-easy-fin)"]
        Ingress["NGINX Ingress (*.nievo.br) / LoadBalancers"]

        subgraph InfraContainers["Containers de Infraestrutura"]
            PostgresMasterC[("postgres-nodea (PostgreSQL 16.9 Master :5432)")]
            PostgresReplicaC[("postgres-nodeb (PostgreSQL 16.9 Replica :5433)")]
            RedisC[("redis-main (Redis 8.2 :6379)")]
            KongC["kong (Kong Gateway 3.7 DB-less :8000)"]
        end

        subgraph AppContainers["Containers de Aplicacao e Migracao (docker-bake.hcl - 8 targets)"]
            AuthC["nievo-auth (.NET 11 - :8080)"]
            CoreC["nievo-core (.NET 11 - :8080)"]
            AnalyticsC["nievo-analytics (.NET 11 - :8080)"]
            AlembicC["runner-alembic-auth/core (upgrade & downgrade)"]
            WebC["nievo-web (Nginx 1.27 + React/Vite :8080 -> :80)"]
            DocsC["MkDocs Material (:6030 - Local)"]
        end
    end

    Ingress --> WebC
    Ingress --> KongC
    WebC --> KongC
    KongC --> AuthC
    KongC --> CoreC
    KongC --> AnalyticsC
    KongC --> RedisC

    AuthC --> PostgresMasterC
    AuthC --> PostgresReplicaC
    AuthC --> RedisC
    CoreC --> PostgresMasterC
    CoreC --> PostgresReplicaC
    CoreC --> RedisC
    AnalyticsC --> PostgresReplicaC
    AlembicC --> PostgresMasterC

    PostgresMasterC -.->|"Streaming Replication"| PostgresReplicaC
```

---

### 5. Diagramas de Banco de Dados (SGBD)

#### PostgreSQL - Schema Core e Bank
![Database Core](../../images/db_diagram_core.png)

#### PostgreSQL - Schema Journey e Auth
![Database Signup](../../images/db_diagram_signup.png)

---

## 🥊 Concorrentes Analisados

- [Kinvo](https://kinvo.com.br/) - Foco em consolidação de investimentos.
- [Minhas Economias](https://minhaseconomias.com.br/) - Controle de orçamento doméstico simples.
- [Meu Dinheiro Web](https://www.meudinheiroweb.com.br/) - Gestão financeira pessoal e de microempresas.
- [Organizze](https://www.organizze.com.br/#recursos) - Interface minimalista para gestão de contas e cartões.
- [Wisecash Web](https://www.wisecashapp.com.br/#/site) - Aplicativo leve para controle de gastos diários.
