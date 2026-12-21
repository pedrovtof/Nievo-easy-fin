# Dashboard Analítico (Analytics)

A rota raiz `/` (`Dashboard`) do cliente web **Nievo EasyFin** (`frontend/web`) foi evoluída do antigo mock estático `/dashboard` para uma tela analítica modular integrada em modo somente-leitura aos endpoints `GET /api/public/v1/payment/summary-balance` e `GET /api/public/v1/payment/summary-goals` do microsserviço **`NievoEasyFin.Analytics`** (porta local padrão `5204`).

O layout visual segue o Design System **"The Silent Navigator"** derivado das telas de referência do Google Stitch no projeto **`Nievo-easy fin`** (*`Financial Control Dashboard`* e *`Goals & Budget Planning`*), oferecendo alternância nativa entre os temas **Ethos Clarity** (Light) e **Nocturnal Calm** (Dark), internacionalização bilíngue reativa (**`pt-br`** padrão e **`en-us`**), formatação monetária padronizada em Real Brasileiro (`BRL` / `R$`) com algarismos tabulares e suporte integral ao modo simulado (`VITE_USE_MOCK=true`).

---

## 1. Visão Geral da Arquitetura Modular

A implementação introduziu camadas compartilhadas em `frontend/web/src/core/` (tema dual, dicionário i18n, templates reutilizáveis e utilitários de teste UI) combinadas à composição modular por seção da página `Dashboard`:

```text
frontend/web/
├── .env-example                              # Inclui VITE_BASE_ANALYTICS_URL="http://localhost:5204"
├── vite.config.js                            # Configuração Vite 7 + Vitest 5 (jsdom, src/**/*.test.jsx)
└── src/
    ├── main.jsx                              # Injeta ThemeContextProvider + LanguageProvider na raiz
    ├── index.css                             # Importa fontes Manrope/Inter + ./core/theme/globals.css
    ├── services/
    │   ├── api.js                            # Expõe authApi (:5090), coreApi (:5203) e analyticsApi (:5204)
    │   └── mockData.js                       # Simulação fiel de summary-balance e summary-goals (paginação + validações)
    ├── core/
    │   ├── theme/
    │   │   ├── globals.css                   # Variáveis CSS sincronizadas ([data-theme='light'|'dark'])
    │   │   ├── lightTheme.js                 # Tema Ethos Clarity + lightAnalyticsTokens (palette.analytics)
    │   │   ├── darkTheme.js                  # Tema Nocturnal Calm + darkAnalyticsTokens (palette.analytics)
    │   │   └── index.jsx                     # Exports ThemeModeProvider, useThemeMode e tokens analíticos
    │   ├── global/
    │   │   ├── content/
    │   │   │   ├── index.json                # Dicionário bilíngue centralizado (107 chaves pt-br e 107 chaves en-us)
    │   │   │   └── index.js                  # DEFAULT_LOCALE ('pt-br'), SUPPORTED_LOCALES e getTranslationsByLocale()
    │   │   └── i18n/
    │   │       └── LanguageContext.jsx       # LanguageProvider e useLanguage() com localStorage e document.documentElement.lang
    │   ├── templates/
    │   │   ├── MetricSummaryGridTemplate.jsx # Grade responsiva parametrizada para cards de KPI
    │   │   ├── AnalyticsPanelTemplate.jsx    # Painel editorial com slots de header/toolbar/footer e estados loading/error/empty
    │   │   ├── PaginationBarTemplate.jsx     # Barra de paginação server-side com seletor de page_size
    │   │   └── Templates.test.jsx            # 3 testes Vitest + React Testing Library dos templates reutilizáveis
    │   └── test-utils/
    │       ├── vitest.setup.js               # Setup @testing-library/jest-dom/vitest + cleanup após cada teste
    │       └── renderWithProviders.jsx       # Wrapper determinístico com ThemeModeProvider + LanguageProvider
    └── pages/Dashboard/
        ├── index.jsx                         # Controller: estado independente de filtros/dados/loading/erro para balance e goals
        ├── View.jsx                          # Template puro compondo as 7 seções analíticas
        ├── api.js                            # getPaymentSummaryBalance(params) e getPaymentSummaryGoals(params) via analyticsApi
        ├── helpers.js                        # Presets de janela, validadores client-side, query builders estritos, normalizers e formatadores BRL/UTC
        ├── styles.js                         # Superfícies tonais MUI styled (DashboardContainer, FilterBarSurface, KpiCard, DailyRowCard, GoalAnalyticsCard, GoalProgressBar)
        ├── Dashboard.test.js                 # 6 testes node --test (contratos, helpers, i18n, temas e mockData)
        ├── Dashboard.test.jsx                # 7 testes Vitest + RTL (renderização, filtros, presets, paginação, erros/retry, i18n e tema)
        └── components/
            ├── DashboardHeaderBar/index.jsx      # Cabeçalho editorial, badge de janela ativa, seletor pt-br/en-us, toggle Light/Dark e refresh
            ├── BalanceFiltersBar/index.jsx       # Presets (7d/30d/90d/365d), date pickers from_date/to_date, page_size e alerta de validação
            ├── BalanceKpiSection/index.jsx       # 3 cards KPI em R$ (Saldo Líquido, Entradas Totais e Saídas Totais) com Skeleton em loading
            ├── BalanceEvolutionChart/index.jsx   # Gráfico SVG de linhas/áreas (entradas vs. saídas) com inspeção interativa por ponto
            ├── CategoryAllocationChart/index.jsx # Gráfico SVG Donut Ring de alocação por categoria derivado de summary-goals
            ├── DailyBalanceSection/index.jsx     # Lista diária paginada (YYYY-MM-DD, ordem decrescente) sem divisores opacos
            └── GoalsSummarySection/index.jsx     # Filtros mensais/status/situação, cards de metas paginados com progresso, OVER LIMIT e breakdown mensal por categoria
```

---

## 2. Casos de Uso do Dashboard Analítico

O diagrama abaixo modela as capacidades de negócio disponibilizadas ao usuário autenticado na rota `/`:

```mermaid
flowchart LR
    actor_user["👤 Usuário Autenticado"]
    actor_analytics["📊 NievoEasyFin.Analytics (:5204)"]
    actor_storage["💾 Armazenamento Local (localStorage)"]

    subgraph AnalyticsDashboardSystem ["Sistema: Frontend Web - Dashboard Analítico (/)"]
        uc_view_balance(["Consultar Resumo de Saldo e KPIs em BRL"])
        uc_apply_presets(["Selecionar Presets Rápidos ou Intervalo de Datas"])
        uc_inspect_evolution(["Inspecionar Evolução Diária de Entradas e Saídas"])
        uc_paginate_daily(["Paginar Detalhamento Diário de Caixa"])
        uc_view_goals(["Acompanhar Progresso de Metas Ativas e Alerta OVER LIMIT"])
        uc_filter_goals(["Filtrar Metas por Período Mensal, Status e Situação"])
        uc_view_allocation(["Visualizar Alocação Percentual por Categoria"])
        uc_switch_prefs(["Alternar Idioma (pt-br / en-us) e Tema (Light / Dark)"])
        uc_retry_panel(["Recarregar Painel Após Erro de Requisição"])

        uc_view_balance -.->|"<<include>>"| uc_inspect_evolution
        uc_view_balance -.->|"<<include>>"| uc_paginate_daily
        uc_apply_presets -.->|"<<extend>>"| uc_view_balance
        uc_view_goals -.->|"<<include>>"| uc_view_allocation
        uc_filter_goals -.->|"<<extend>>"| uc_view_goals
        uc_retry_panel -.->|"<<extend>>"| uc_view_balance
        uc_retry_panel -.->|"<<extend>>"| uc_view_goals
    end

    actor_user --- uc_view_balance
    actor_user --- uc_view_goals
    actor_user --- uc_switch_prefs
    uc_view_balance --> actor_analytics
    uc_view_goals --> actor_analytics
    uc_switch_prefs --> actor_storage
```

---

## 3. Fluxo de Sequência — Frontend Dashboard ↔ `NievoEasyFin.Analytics`

O controller `src/pages/Dashboard/index.jsx` dispara dois efeitos independentes (`useEffect`) — um para `summary-balance` e outro para `summary-goals` — de modo que paginação, filtros ou erros de um painel não bloqueiam a visualização nem o recarregamento do outro.

```mermaid
sequenceDiagram
    autonumber
    actor User as Usuário Autenticado
    box Frontend Web (React 19 / Vite 7)
        participant Controller as Dashboard (index.jsx)
        participant Helpers as Dashboard Helpers (helpers.js)
        participant ApiMod as Dashboard API (api.js)
        participant Client as analyticsApi (:5204 ou mockData)
        participant View as DashboardView e 7 Seções
    end
    box Backend Read-Replica Service
        participant Analytics as NievoEasyFin.Analytics
    end

    User ->>+ Controller: Acessa rota protegida / (ou aplica filtros / paginação)
    Controller ->>+ Helpers: validateSummaryBalanceParams / validateSummaryGoalsParams
    Helpers -->>- Controller: null (válido) ou chave de validação

    alt Validação Client-Side Inválida
        Controller ->> View: Exibe Alert inline (balanceValidationError / goalsValidationError)
        View -->> User: Orienta correção sem disparar chamada HTTP
    else Filtros Válidos
        par Consulta Independente de Saldo Diário
            Controller ->>+ Helpers: buildSummaryBalanceQuery(balanceFilters)
            Helpers -->>- Controller: page, page_size, from_date, to_date
            Controller ->>+ ApiMod: getPaymentSummaryBalance(query)
            ApiMod ->>+ Client: GET /api/public/v1/payment/summary-balance (Bearer JWT)
            Client ->>+ Analytics: HTTP GET (porta 5204)
            alt Erro HTTP (400 / 401 / 404 / 500) ou Falha de Rede
                Analytics -->> Client: ResponseApiError (messages, code)
                Client -->> ApiMod: Erro padronizado
                ApiMod -->> Controller: Rejeição / status >= 400
                Controller ->>+ Helpers: extractApiErrorMessage(err, fallback)
                Helpers -->>- Controller: Mensagem amigável
                Controller ->> View: Renderiza estado error com botão Retry (onRetryBalance)
            else Sucesso (200 OK - code [372])
                Analytics -->> Client: ResponseApiSucess (ResponsePaginationBase)
                Client -->> ApiMod: Payload JSON
                ApiMod -->> Controller: response
                Controller ->>+ Helpers: normalizeSummaryBalanceResponse(response)
                Helpers -->>- Controller: totalIncome, totalOutcome, total, dailyItems, chartSeries, pagination
                Controller ->> View: Atualiza BalanceKpiSection, BalanceEvolutionChart e DailyBalanceSection
            end
            deactivate Analytics
            deactivate Client
            deactivate ApiMod
        and Consulta Independente de Metas e Categorias
            Controller ->>+ Helpers: buildSummaryGoalsQuery(goalsFilters)
            Helpers -->>- Controller: page, page_size, start_period, end_period e filtros opcionais
            Controller ->>+ ApiMod: getPaymentSummaryGoals(query)
            ApiMod ->>+ Client: GET /api/public/v1/payment/summary-goals (Bearer JWT)
            Client ->>+ Analytics: HTTP GET (porta 5204)
            alt Erro HTTP (400 / 401 / 404 / 500) ou Falha de Rede
                Analytics -->> Client: ResponseApiError (messages, code)
                Client -->> ApiMod: Erro padronizado
                ApiMod -->> Controller: Rejeição / status >= 400
                Controller ->>+ Helpers: extractApiErrorMessage(err, fallback)
                Helpers -->>- Controller: Mensagem amigável
                Controller ->> View: Renderiza estado error com botão Retry (onRetryGoals)
            else Sucesso (200 OK - code [388])
                Analytics -->> Client: ResponseApiSucess (ResponsePaginationBase)
                Client -->> ApiMod: Payload JSON
                ApiMod -->> Controller: response
                Controller ->>+ Helpers: normalizeSummaryGoalsResponse(response)
                Helpers -->>- Controller: goals (progresso/OVER LIMIT), categoryAllocations e pagination
                Controller ->> View: Atualiza CategoryAllocationChart e GoalsSummarySection
            end
            deactivate Analytics
            deactivate Client
            deactivate ApiMod
        end
        View -->> User: Renderiza superfícies tonais em BRL (ou estado empty quando records = 0)
    end
    deactivate Controller
```

---

## 4. Fluxo de Decisão — Validação de Filtros e Classificação de Metas

Antes de qualquer requisição HTTP, `helpers.js` espelha integralmente as regras de validação de `NievoEasyFin.Analytics` (evitando erros `400 Bad Request` desnecessários) e classifica o estado visual de cada meta financeira retornada:

```mermaid
flowchart TD
    start_flow(["Início: Submissão de Filtros ou Normalização de Metas"]) --> flow_type{"Qual operação está em execução?"}

    flow_type -->|"Filtros summary-balance"| bal_page{"1 <= page_size <= 50?"}
    bal_page -->|"Não"| err_bal_ps(["Fim: Alerta invalidPageSize"])
    bal_page -->|"Sim"| bal_dates{"from_date e to_date válidos (YYYY-MM-DD)?"}
    bal_dates -->|"Não"| err_bal_dt(["Fim: Alerta missingBalanceDates"])
    bal_dates -->|"Sim"| bal_order{"from_date <= to_date?"}
    bal_order -->|"Não"| err_bal_ord(["Fim: Alerta invalidBalanceRange"])
    bal_order -->|"Sim"| bal_year{"to_date <= from_date + 1 ano?"}
    bal_year -->|"Não"| err_bal_yr(["Fim: Alerta balanceExceedsOneYear"])
    bal_year -->|"Sim"| ok_bal(["Fim: Executa GET summary-balance com 4 query params estritos"])

    flow_type -->|"Filtros summary-goals"| goal_page{"1 <= page_size <= 50?"}
    goal_page -->|"Não"| err_goal_ps(["Fim: Alerta invalidPageSize"])
    goal_page -->|"Sim"| goal_fmt{"start_period e end_period no formato YYYY-MM?"}
    goal_fmt -->|"Não"| err_goal_fmt(["Fim: Alerta missingGoalsPeriod ou invalidGoalsPeriodFormat"])
    goal_fmt -->|"Sim"| goal_ord{"start_period <= end_period?"}
    goal_ord -->|"Não"| err_goal_ord(["Fim: Alerta invalidGoalsRange"])
    goal_ord -->|"Sim"| goal_cap{"Meses agrupados inclusivos <= 12?"}
    goal_cap -->|"Não"| err_goal_cap(["Fim: Alerta goalsExceedsTwelveMonths"])
    goal_cap -->|"Sim"| goal_lookback{"start_period >= mês UTC atual - 2 anos?"}
    goal_lookback -->|"Não"| err_goal_lb(["Fim: Alerta goalsExceedsLookback"])
    goal_lookback -->|"Sim"| ok_goal(["Fim: Executa GET summary-goals omitindo filtros opcionais vazios"])

    flow_type -->|"Classificação de Card de Meta"| is_pct{"Meta é percentual (is_percent = true)?"}
    is_pct -->|"Sim"| tone_pct(["Fim: statusTone = percent (barra limitada a 0..100%)"])
    is_pct -->|"Não (valor fixo BRL)"| over_check{"absoluteVolume > goalAmount?"}
    over_check -->|"Sim"| tone_over(["Fim: statusTone = over (badge OVER LIMIT e valor excedido)"])
    over_check -->|"Não"| warn_check{"utilizationPercent >= 85%?"}
    warn_check -->|"Sim"| tone_warn(["Fim: statusTone = warning (alerta próximo ao limite)"])
    warn_check -->|"Não"| tone_ok(["Fim: statusTone = healthy (dentro do orçamento e saldo restante)"])
```

---

## 5. Especificações Técnicas e Contratos

### 5.1 Configuração de Ambiente (`frontend/web/.env-example`) e Cliente HTTP

- **Variável de Ambiente de Exemplo:** `VITE_BASE_ANALYTICS_URL="http://localhost:5204"` (com fallback legado para `VITE_API_ANALYTICS_URL` ou `'http://localhost:5204'` em [`frontend/web/src/services/api.js`](../../../../../frontend/web/src/services/api.js)).
- **Instância Axios `analyticsApi`:** Configurada com timeout (`VITE_TIMEOUT_API`, padrão `10000` ms), `Content-Type: application/json`, injeção automática do cabeçalho `Authorization: Bearer <token>` a partir de `localStorage.getItem('auth_token')` e registro do interceptador de mock quando `VITE_USE_MOCK=true`.

### 5.2 Contratos Consumidos (`src/pages/Dashboard/api.js` e `helpers.js`)

| Função | Endpoint (`NievoEasyFin.Analytics`) | Parâmetros Enviados (Allowlist Estrita) | Padrões Iniciais & Normalização |
| :--- | :--- | :--- | :--- |
| `getPaymentSummaryBalance(params)` | `GET /api/public/v1/payment/summary-balance` | `page` (`>= 1`), `page_size` (`1..50`), `from_date` (`YYYY-MM-DD`), `to_date` (`YYYY-MM-DD`, máx. 1 ano) | Janela padrão dos últimos **30 dias** (presets `7d`, `30d`, `90d`, `365d`), `page_size` padrão `15` (opções `7, 15, 30, 50`). Normaliza `dailyItems` (ordem decrescente) e `chartSeries` (ordem cronológica crescente). |
| `getPaymentSummaryGoals(params)` | `GET /api/public/v1/payment/summary-goals` | `page` (`>= 1`), `page_size` (`1..50`), `start_period` (`YYYY-MM`), `end_period` (`YYYY-MM`, máx. 12 meses / lookback 2 anos), opcionais `transaction_status_id` (`1..6`) e `transaction_situation_id` (`1..2`) | Janela padrão dos últimos **3 meses** (`YYYY-MM`), `page_size` padrão `6` (opções `3, 6, 12, 25`). Omite parâmetros opcionais vazios para evitar rejeição `400`. Calcula progresso, `isOverLimit`, `isWarning` (`>= 85%`) e `categoryAllocations` ordenadas por volume absoluto. |

> Para os detalhes de backend (SQL somente-réplica em `AuthReplica`/`CoreReplica` e códigos `EnumErrosApi` `362..388`), consulte [Endpoints de Saúde e Analytics](../ApiIntegracoes/analytics_endpoints.md).

### 5.3 Temas Duais Stitch (`src/core/theme/`)

O módulo `src/core/theme/` especializa os temas MUI **Ethos Clarity** (`lightTheme.js`) e **Nocturnal Calm** (`darkTheme.js`) adicionando o namespace semântico `theme.palette.analytics` e variáveis CSS sincronizadas em `globals.css` (`[data-theme='light']` e `[data-theme='dark']`), consumidos via `ThemeModeProvider` e `useThemeMode()`:

| Token (`palette.analytics.*`) | Ethos Clarity (Light) | Nocturnal Calm (Dark) | Uso Principal |
| :--- | :--- | :--- | :--- |
| `income` / `incomeSoft` | `#146c2e` / `rgba(20, 108, 46, 0.12)` | `#48bb78` / `rgba(72, 187, 120, 0.15)` | Entradas, saldo positivo, metas saudáveis e série de receitas no gráfico SVG |
| `essential` / `essentialSoft` | `#00639e` / `rgba(0, 99, 158, 0.12)` | `#4299e1` / `rgba(66, 153, 225, 0.16)` | Badge de período ativo, metas percentuais e fatia primária do Donut Ring |
| `discretionary` / `discretionarySoft` | `#c96414` / `rgba(201, 100, 20, 0.12)` | `#ed8936` / `rgba(237, 137, 54, 0.16)` | Alerta de atenção (`utilizationPercent >= 85%`) e fatia secundária de alocação |
| `overBudget` / `overBudgetSoft` | `#ba1a1a` / `rgba(186, 26, 26, 0.10)` | `#f56565` / `rgba(245, 101, 101, 0.15)` | Saídas, saldo negativo, badge `OVER LIMIT` e série de despesas no gráfico SVG |
| `cardElevated` / `surfaceSubtle` | `#ffffff` / `#f2f4f4` | `#1c2027` / `#181c23` | Superfícies tonais de painéis, estados vazios e resumo interativo do gráfico |
| `ghostBorder` / `ambientShadow` | `rgba(172, 179, 180, 0.22)` / `0px 24px 48px rgba(45, 52, 53, 0.06)` | `rgba(143, 160, 184, 0.14)` / `none` | Contorno sutil em Dark Mode e sombra ambiente suave em Light Mode |

### 5.4 Internacionalização Bilíngue (`src/core/global/`)

- **Dicionário Centralizado (`src/core/global/content/index.json` e `index.js`):** Mantém **107 chaves folha** em **`pt-br`** (idioma padrão, `DEFAULT_LOCALE = 'pt-br'`) com paridade 1:1 verificada por teste automatizado contra **107 chaves folha** em **`en-us`**, incluindo fallback seguro para `pt-br` em qualquer idioma não suportado.
- **Provedor Global (`LanguageProvider` e `useLanguage` em `src/core/global/i18n/LanguageContext.jsx`):** Registrado em `src/main.jsx`, persiste a preferência na chave `nievo_app_locale` do `localStorage` e sincroniza `document.documentElement.lang` a cada troca.
- **Compatibilidade Legada:** O hook `src/hooks/useText.js` e `src/locales/texts.json` permanecem preservados integralmente para as demais páginas da aplicação.

### 5.5 Templates Reutilizáveis (`src/core/templates/`)

- **`MetricSummaryGridTemplate`:** Grade responsiva parametrizável (`items`, `renderItem`, `columns`, `gap`, `ariaLabel`, `testId`) retornando `null` quando não há itens.
- **`AnalyticsPanelTemplate`:** Contêiner editorial com slots `headerAction`, `toolbar`, `footer` e gestão padronizada dos estados `loading` (`CircularProgress` + `aria-live="polite"`), `error` (`Alert` com botão `onRetry`), `empty` (superfície tonal) e conteúdo principal.
- **`PaginationBarTemplate`:** Controles de paginação server-side com resumo (`startItem-endItem` de `totalRecords`), seletor de tamanho de página (`pageSizeOptions` limitado a `50`) e botões `Anterior` / `Próxima` desabilitados automaticamente nos limites ou durante carregamento.

### 5.6 Cobertura de Testes do Dashboard e Templates

| Arquivo de Teste | Runner | Qtd. | Cenários Cobertos |
| :--- | :--- | :---: | :--- |
| `src/pages/Dashboard/Dashboard.test.js` | `node --test` | 6 | Configuração `analyticsApi` / `.env-example` (`:5204`), paridade 107/107 de `content/index.json` (`pt-br`/`en-us`), helpers de presets/validações/query builders, normalizers de `summary-balance` e `summary-goals`, formatadores BRL/UTC e simulação em `mockData.js`. |
| `src/pages/Dashboard/Dashboard.test.jsx` | `Vitest 5 + RTL (jsdom)` | 7 | Renderização das 7 seções em `pt-br` e Light Mode, alternância de idioma (`pt-br` ↔ `en-us`) e tema (`light` ↔ `dark`), presets e validação client-side de datas/períodos, filtros opcionais de metas + badge `OVER LIMIT`, paginação, estado vazio e estado de erro com ação `Retry`. |
| `src/core/templates/Templates.test.jsx` | `Vitest 5 + RTL (jsdom)` | 3 | `MetricSummaryGridTemplate` (slots e retorno `null`), `AnalyticsPanelTemplate` (loading/error+retry/empty/loaded em Dark e Light) e `PaginationBarTemplate` (limites de página e callbacks). |

---

## 6. Arquivos Relacionados

- Cliente HTTP e Mocks: [`frontend/web/src/services/api.js`](../../../../../frontend/web/src/services/api.js), [`frontend/web/src/services/mockData.js`](../../../../../frontend/web/src/services/mockData.js), [`frontend/web/.env-example`](../../../../../frontend/web/.env-example)
- Tema e i18n: [`frontend/web/src/core/theme/index.jsx`](../../../../../frontend/web/src/core/theme/index.jsx), [`frontend/web/src/core/global/i18n/LanguageContext.jsx`](../../../../../frontend/web/src/core/global/i18n/LanguageContext.jsx), [`frontend/web/src/core/global/content/index.json`](../../../../../frontend/web/src/core/global/content/index.json)
- Templates e Testes UI: [`frontend/web/src/core/templates/`](../../../../../frontend/web/src/core/templates/), [`frontend/web/src/core/test-utils/renderWithProviders.jsx`](../../../../../frontend/web/src/core/test-utils/renderWithProviders.jsx)
- Página Dashboard: [`frontend/web/src/pages/Dashboard/index.jsx`](../../../../../frontend/web/src/pages/Dashboard/index.jsx), [`frontend/web/src/pages/Dashboard/View.jsx`](../../../../../frontend/web/src/pages/Dashboard/View.jsx), [`frontend/web/src/pages/Dashboard/helpers.js`](../../../../../frontend/web/src/pages/Dashboard/helpers.js), [`frontend/web/src/pages/Dashboard/api.js`](../../../../../frontend/web/src/pages/Dashboard/api.js)
