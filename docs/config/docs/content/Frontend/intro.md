# Arquitetura e Componentes do Frontend

O cliente web do **Nievo EasyFin** é uma Single Page Application (SPA) moderna, acessível e responsiva construída em **React 19** com o bundler de alta performance **Vite 7** e estilização visual com **Material UI (MUI)**, seguindo o Design System **"The Intentional Calm / The Silent Navigator"**.

---

## 🚀 1. Tecnologias e Decisões de Arquitetura

- **React 19 + Vite 7:** Escolhido pela inicialização instantânea do servidor de desenvolvimento (HMR), compilação ultrarrápida e footprint reduzido no bundle final de produção.
- **Material UI (MUI) & Design System "The Silent Navigator":** Utilizado como biblioteca padronizada de componentes com abordagem *tonal-first* (sem divisores de `1px`, priorizando camadas de superfície `surface.main`, `surface.high`, `surface.highest` e tipografia editorial `Manrope` + `Inter`).
- **React Router DOM (v7):** Gerenciamento de rotas do lado do cliente com suporte a rotas públicas, rotas protegidas e redirecionamentos automáticos.

---

## 📁 2. Padrão de Estrutura de Arquivos Modular

Cada página e componente modular no diretório `frontend/web/src/` segue rigorosamente a separação de responsabilidades no padrão MVC, podendo incorporar `helpers.js`, subcomponentes por seção em `components/` e suítes de teste (`*.test.js` / `*.test.jsx`), além de consumir a infraestrutura compartilhada em `src/core/`:

```text
src/
├── core/
│   ├── theme/          # Temas duais Stitch (Ethos Clarity Light & Nocturnal Calm Dark) + globals.css
│   ├── global/         # Dicionário bilíngue content/index.json (pt-br / en-us) + LanguageContext.jsx
│   ├── templates/      # Templates reutilizáveis (MetricSummaryGridTemplate, AnalyticsPanelTemplate, PaginationBarTemplate)
│   └── test-utils/     # vitest.setup.js e renderWithProviders.jsx para testes UI com Vitest + RTL
└── pages/<Pagina>/
    ├── index.jsx       # Controller: gerencia estado, efeitos e regras de negócio
    ├── View.jsx        # Template: apresentação pura JSX e componentes MUI
    ├── styles.js       # Estilização customizada (MUI styled consumindo tokens do tema)
    ├── api.js          # Chamadas HTTP REST para os endpoints do backend via Axios
    ├── helpers.js      # Funções puras de validação, normalização e formatação (quando aplicável)
    └── components/     # Seções modulares da página (ex.: 7 seções do Dashboard Analítico)
```

---

## 🛡️ 3. Gerenciamento de Rotas e Proteção de Sessão (`App.jsx`)

As rotas são classificadas entre **Rotas Públicas** e **Rotas Protegidas**:

```mermaid
flowchart TD
    RequestRoute["Navegação para URL"] --> GuardCheck{"Tipo de Rota"}
    
    GuardCheck -->|"Pública (ex: /login)"| PublicGuard{"Usuário Autenticado?"}
    PublicGuard -->|"Sim"| RedirDash["Redireciona para Dashboard (/)"]
    PublicGuard -->|"Não"| RenderPubPage["Renderiza Página Pública"]

    GuardCheck -->|"Protegida (ex: /transactions)"| PrivateGuard{"Possui Token JWT Válido no localStorage?"}
    PrivateGuard -->|"Não"| RedirLogin["Redireciona para /login"]
    PrivateGuard -->|"Sim"| RenderLayout["Renderiza Layout (Sidebar + Header + Conteúdo)"]
```

### 🗺️ Tabela de Rotas da Aplicação:

| Rota | Componente | Tipo | Proteção | Endpoints Integrados | Descrição |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `/login` | `Login` | Pública | `PublicRoute` | `POST /api/public/v1/Authenticator/singin`<br>`POST /api/public/v1/Authenticator/singin-sso` | Autenticação por e-mail/senha e login SSO Google. |
| `/register` | `Register` | Pública | `PublicRoute` | `POST /api/public/v1/User/singup`<br>`POST /api/public/v1/User/singup-sso` | Criação de conta com validação de termos. |
| `/forgot-password`| `ForgotPassword`| Pública | `PublicRoute` | `POST /api/public/v1/User/password-reset`<br>`PATCH /api/public/v1/User/password-reset` | Solicitação e confirmação de PIN de redefinição de senha. |
| `/confirm-email` | `ConfirmEmail` | Pública | `PublicRoute` | `POST /api/public/v1/Authenticator/validate:email` | Validação de PIN de ativação de conta. |
| `/terms` | `Terms` | Pública | Livre | `GET /api/public/v1/Authenticator/accept-terms:singup` | Exibição pública dos Termos de Uso vigentes no sistema. |
| `/` | `Dashboard` | Protegida| `ProtectedRoute` | `GET /api/public/v1/payment/summary-balance`<br>`GET /api/public/v1/payment/summary-goals` | Dashboard Analítico integrado ao serviço `NievoEasyFin.Analytics` (`analyticsApi`, porta `5204`), com presets de período (`7d`/`30d`/`90d`/`365d`), KPIs em Real Brasileiro (`R$`), gráfico SVG de evolução diária, detalhamento diário paginado, alocação por categoria (Donut Ring), cards de metas mensais paginados com indicador `OVER LIMIT`, alternância bilíngue (`pt-br`/`en-us`) e tema dual Light/Dark. Consulte [Dashboard Analítico (Analytics)](dashboard_analitico.md). |
| `/transactions` | `Transactions` | Protegida| `ProtectedRoute` | `GET / POST / PATCH / DELETE /api/public/v1/Payment`<br>`GET /api/public/v1/Payment/status`<br>`GET /api/public/v1/Payment/type`<br>`GET /api/public/v1/Payment/scheduler`<br>`GET /api/public/v1/Payment/situation` | Listagem paginada com filtros (incluindo situação Entrada/Saída), formatação monetária em Real Brasileiro (`R$`), criação com validação de até 2 casas decimais (`step="0.01"`), edição parcial via `EntityEditModal` (`PATCH`) nos 11 campos mutáveis e cancelamento via `EntityDeleteModal` (`DELETE`, ocultando ícone de lixeira em registros já `Cancelado`, que permanecem visíveis com badge destacado). |
| `/banks` | `Banks` | Protegida| `ProtectedRoute` | `GET / POST / PUT / DELETE /api/public/v1/User/banks`<br>`GET /api/public/v1/Bank` | Gestão de contas bancárias vinculadas ao usuário, catálogo de bancos, edição de apelido via `EntityEditModal` (`PUT`) sem inativação e remoção lógica em cascata via `EntityDeleteModal` (`DELETE`, inativando cartões vinculados e cancelando transações relacionadas). |
| `/cards` | `Cards` | Protegida| `ProtectedRoute` | `GET / POST / PUT / DELETE /api/public/v1/User/bank-card`<br>`GET /api/public/v1/Bank/card`<br>`GET /api/public/v1/Card/type`<br>`GET /api/public/v1/Card/flag` | Carteira de cartões do usuário, filtros por bandeira/banco, catálogo de cartões, edição de apelido e validade futura via `EntityEditModal` (`PUT`) e remoção lógica via `EntityDeleteModal` (`DELETE`, disponível apenas para cartões ativos, cancelando transações vinculadas). |
| `/budget` | `Budget` | Protegida| `ProtectedRoute` | `GET / POST / PATCH / DELETE /api/public/v1/User/goal` | Planejamento, criação, atualização parcial de metas financeiras (valor fixo em `R$` ou percentual limitado a `1..100%`) via `EntityEditModal` com `EntityEditToggleCard` e remoção lógica em cascata via `EntityDeleteModal` (`DELETE`, inativando categorias e subcategorias vinculadas sem alterar transações). |
| `/categories` | `Categories` | Protegida| `ProtectedRoute` | `GET / POST / PATCH / DELETE /api/public/v1/User/category`<br>`GET /api/public/v1/User/goal` | Hierarquia de categorias com vínculo exclusivo (XOR) a Metas (exibidas em `R$` ou `%`) ou Categoria Pai, criação, atualização parcial via `EntityEditModal` com prevenção de autorreferência e remoção lógica recursiva via `EntityDeleteModal` (`DELETE`, inativando subcategorias filhas sem alterar transações). |
| `/settings` | `Settings` | Protegida| `ProtectedRoute` | `GET /api/public/v1/User/details`<br>`PATCH /api/public/v1/User`<br>`POST /auth/change-password` | Exibição enxuta em layout vertical empilhado dos detalhes principais do usuário autenticado (`name`, `email` bloqueado para edição, `phone`), atualização cadastral e de alertas de orçamento via `PATCH /api/public/v1/User` (`full_name`, `phone`, `budget_alert`) com feedback visual pelo componente reutilizável `NotificationPopup` (`Snackbar` no topo da tela com timeout padrão de `3500` ms / 3.5 segundos), moeda padrão fixada em Real Brasileiro (`BRL`), alternância de tema e troca de senha. |

---

## 🔄 4. Fluxo de Integração Frontend ↔ Auth API (`5090`), Core API (`5203`) & Analytics API (`5204`)

O módulo [`src/services/api.js`](../../../../../frontend/web/src/services/api.js) resolve todas as URLs e flags com precedência **runtime-first** por meio de [`src/config/env.js`](../../../../../frontend/web/src/config/env.js) (`getEnv` / `isMockEnabled`), lendo primeiro `window.__ENV__` (carregado via [`public/env-config.js`](../../../../../frontend/web/public/env-config.js) e gerado dinamicamente no startup do container Nginx por `infraestrutura/docker/web/40-env-config.sh`) antes de recorrer a `import.meta.env` ou aos fallbacks locais. Isso permite apontar a mesma imagem Docker `nievo-web:latest` para o Kong (`http://localhost:8000/{auth,core,analytics}` ou `http://api.nievo.br/{auth,core,analytics}`) sem rebuild. O módulo expõe três instâncias Axios pré-configuradas com interceptors de JWT (`Authorization: Bearer`) e suporte a Mock (`VITE_USE_MOCK=true`):
- **`authApi` (`VITE_BASE_AUTH_URL`, fallback local `http://localhost:5090`, via Kong `http://localhost:8000/auth`):** Utilizada pelas páginas `Login`, `Register`, `ForgotPassword`, `ConfirmEmail`, `Terms` e `Settings` (troca de senha) para comunicação com o serviço `NievoEasyFin.Auth`.
- **`coreApi` (`VITE_BASE_CORE_URL`, fallback local `http://localhost:5203`, via Kong `http://localhost:8000/core`):** Utilizada pelo `Header` e pelas páginas `Settings` (`GET /api/public/v1/User/details` e `PATCH /api/public/v1/User`), `Transactions`, `Banks`, `Cards`, `Budget` e `Categories` para comunicação com o serviço `NievoEasyFin.Core`.
- **`analyticsApi` (`VITE_BASE_ANALYTICS_URL`, fallback local `http://localhost:5204`, via Kong `http://localhost:8000/analytics`):** Utilizada pela página `Dashboard` (`/`) para consultas analíticas somente-leitura (`GET /api/public/v1/payment/summary-balance` e `GET /api/public/v1/payment/summary-goals`) junto ao serviço `NievoEasyFin.Analytics`.

```mermaid
sequenceDiagram
    autonumber
    actor User as Usuário
    participant View as React View/Controller
    participant AuthAxios as authApi (VITE_BASE_AUTH_URL :5090)
    participant CoreAxios as coreApi (VITE_BASE_CORE_URL :5203)
    participant AnalyticsAxios as analyticsApi (VITE_BASE_ANALYTICS_URL :5204)
    participant Auth as NievoEasyFin.Auth
    participant Core as NievoEasyFin.Core
    participant Analytics as NievoEasyFin.Analytics

    User ->>+ View: Realiza login ou validação de conta
    View ->>+ AuthAxios: POST /api/public/v1/Authenticator/singin
    AuthAxios ->>+ Auth: HTTP POST (porta 5090)
    alt Credenciais Inválidas
        Auth -->> AuthAxios: 400 / 401 ResponseApiError
        AuthAxios -->> View: Erro de autenticação
        View -->> User: Exibe alerta inline na tela de login
    else Autenticação Bem-Sucedida
        Auth -->> AuthAxios: 200 OK (Token JWT)
        AuthAxios -->> View: Armazena auth_token no localStorage

        User ->> View: Acessa Dashboard (/)
        View ->>+ AnalyticsAxios: GET /api/public/v1/payment/summary-balance e summary-goals
        AnalyticsAxios ->>+ Analytics: HTTP GET (porta 5204) + Authorization Bearer JWT
        alt Token Expirado ou Parâmetros Inválidos (400 / 401 / 404)
            Analytics -->> AnalyticsAxios: ResponseApiError (messages, code)
            AnalyticsAxios -->> View: Propaga erro padronizado
            View -->> User: Exibe estado de erro no painel com botão Retry
        else Sucesso Analítico (200 OK)
            Analytics -->> AnalyticsAxios: 200 OK ResponseApiSucess (paginado)
            AnalyticsAxios -->> View: Payloads normalizados de saldo e metas
            View -->> User: Renderiza KPIs, gráficos SVG e cards de metas em BRL
        end
        deactivate Analytics
        deactivate AnalyticsAxios

        User ->> View: Navega na Sidebar (/transactions, /banks, /cards, /budget, /categories)
        View ->>+ CoreAxios: Dispara chamadas GET/POST/PUT/PATCH/DELETE
        CoreAxios ->>+ Core: HTTP REST (porta 5203) + Authorization Bearer JWT
        Core -->>- CoreAxios: 200 OK ResponseApiSucess (items, records)
        CoreAxios -->>- View: Retorna payload padronizado
        View -->> User: Renderiza superfícies tonais e listas sem divisores
    end
    deactivate Auth
    deactivate AuthAxios
    deactivate View
```

---

## 🎨 5. Tema Dual Stitch, Internacionalização (`i18n`), Templates e Suporte a Dados Simulados (`mockData.js`)

- **Contexto de Tema Dual Stitch (`ThemeContext.jsx`, `src/core/theme/` e `index.css`):** Permite a alternância dinâmica entre modo claro (**Ethos Clarity** / Light Mode) e modo escuro (**Nocturnal Calm** / Dark Mode) persistida em `localStorage`, com suporte a `setMode`, `toggleColorMode` / `toggleMode` e `initialMode` para testes determinísticos. O diretório [`src/core/theme/`](../../../../../frontend/web/src/core/theme/) encapsula `lightTheme.js`, `darkTheme.js` (estendendo `getDesignTokens` de `theme/theme.js` com o namespace semântico `palette.analytics` derivado das telas Stitch `Financial Control Dashboard` e `Goals & Budget Planning`), `globals.css` (variáveis CSS sincronizadas para `[data-theme='light']` e `[data-theme='dark']` importadas em [`src/index.css`](../../../../../frontend/web/src/index.css)) e `index.jsx` (`ThemeModeProvider` e `useThemeMode`). O provedor sincroniza automaticamente `document.documentElement.setAttribute('data-theme', mode)` com `--app-background-default` (`#f4f6f8` em `:root` e `#1a1c1e` em `:root[data-theme='dark']`), eliminando qualquer vazamento de fundo claro (*white bleed-through*) atrás de superfícies translúcidas no modo escuro.
- **Internacionalização Bilíngue (`src/core/global/`) e Compatibilidade com `useText()`:** O módulo [`src/core/global/content/index.json`](../../../../../frontend/web/src/core/global/content/index.json) (exposto por [`index.js`](../../../../../frontend/web/src/core/global/content/index.js)) centraliza **107 chaves folha** em **`pt-br`** (idioma padrão) com paridade 1:1 contra **`en-us`**, orquestradas pelo [`LanguageProvider`](../../../../../frontend/web/src/core/global/i18n/LanguageContext.jsx) registrado em [`src/main.jsx`](../../../../../frontend/web/src/main.jsx) (`localStorage` chave `nievo_app_locale` + sincronização de `document.documentElement.lang`). O mapeamento legado em `locales/texts.json` e o hook [`src/hooks/useText.js`](../../../../../frontend/web/src/hooks/useText.js) (`const TEXT_HOOK_RESULT = Object.freeze({ t: translateText })`) permanecem totalmente compatíveis e referencialmente estáveis para as demais páginas e modais (`EntityEditModal.*` e `EntityDeleteModal.*`).
- **Templates Reutilizáveis (`src/core/templates/`):** Padronizam a construção de interfaces analíticas sob o Design System *The Silent Navigator*: `MetricSummaryGridTemplate.jsx` (grade responsiva de KPIs), `AnalyticsPanelTemplate.jsx` (painel editorial com estados `loading`, `error` + `onRetry`, `empty` e slots de cabeçalho/toolbar/rodapé) e `PaginationBarTemplate.jsx` (barra de paginação server-side com seletor de `page_size`).
- **Modo Demonstrativo 100% Funcional (`VITE_USE_MOCK=true`):** O interceptador em `src/services/mockData.js` simula em memória todos os endpoints de Autenticação, do Core (`Payment`, `User/banks`, `User/bank-card`, `User/goal`, `User/category`, `Bank`, `Card`), incluindo os **5 handlers de atualização em memória** (`PUT`/`PATCH`) e os **5 handlers de remoção/cancelamento em memória** (`DELETE`) com reprodução fiel de cascatas, além dos **2 endpoints de Analytics** (`GET /api/public/v1/payment/summary-balance` e `GET /api/public/v1/payment/summary-goals`, reproduzindo validações de parâmetros/período, exclusão de transações `Cancelado`/`Estornado`, paginação e agregação por metas e categorias), com resumo exposto no `MockGuidePopup`.

> Para diagramas de casos de uso, sequência, fluxo de decisão e especificação detalhada das 7 seções do Dashboard Analítico, consulte [Dashboard Analítico (Analytics)](dashboard_analitico.md).

---

## ✏️ 6. Componente Reutilizável `EntityEditModal` e Edição das Entidades Core

O componente modular [`src/components/EntityEditModal/`](../../../../../frontend/web/src/components/EntityEditModal/) implementa fielmente o template Stitch **`Entity Edit Modal Template`** seguindo o padrão MVC do projeto:

```text
src/components/EntityEditModal/
├── index.jsx              # Controller (React.memo): normaliza labels i18n, memoiza handlers (useCallback), retorna null quando fechado (if (!open) return null), bloqueia fechamento durante envio e omite Delete por padrão
├── View.jsx               # Template puro MUI (React.memo) com paperProps memoizado, disableScrollLock, MODAL_TRANSITION_DURATION ({ enter: 120, exit: 90 }), EntitySwitcherTrack centralizado (role="note") e EntityEditToggleCard (React.memo)
├── styles.js              # Estilos MUI styled para Ethos Clarity (Light) e Nocturnal Calm (Dark) com scrim translúcido rápido (sem backdropFilter) e contain: 'layout paint style'
└── EntityEditModal.test.js # Testes automatizados (node --test) cobrindo scrim sem blur, faixa de contexto única, guardas de performance, isolamento nas 5 páginas Core, estabilidade de useText() e ausência de Delete
```

### Principais Características Visuais e Funcionais
- **Suporte Dual de Tema (`Ethos Clarity` Light & `Nocturnal Calm` Dark) com Scrim Rápido:** Substitui o `backdropFilter: blur` em tela cheia por um *scrim* translúcido leve (`rgba(15, 20, 26, 0.72)` no modo escuro; `rgba(15, 23, 42, 0.45)` no modo claro), evitando múltiplas passagens custosas de composição GPU sobre o `Header` *frosted glass*. O papel do diálogo aplica `contain: 'layout paint style'`, superfícies elevadas sem divisores opacos (`#ffffff` no modo claro; `#283140` no modo escuro), inputs tonais (`#f2f4f4` / `#181D26`), `disableScrollLock` e transição ágil (`MODAL_TRANSITION_DURATION = { enter: 120, exit: 90 }`).
- **Faixa Única de Contexto Centralizada (`EntitySwitcherTrack`):** Exibe o nome da entidade ativa centralizado em um único contêiner tonal (`role="note"`, `aria-label={entityTypeAriaLabel}`, layout flex centralizado com fundo `#f2f4f4` / texto `#2d3435` no modo claro e `#181D26` / `#dfe2ec` no modo escuro) diretamente abaixo do cabeçalho editorial (`Manrope` + `Inter`), sem div interna de pílula (`EntitySwitcherPill` removido) nem semântica de abas (`tablist`/`tab`).
- **Blocos Auxiliares Exportados:** `EntityEditFieldRow` (grid responsivo de 2 colunas), `EntityEditContextBanner` (faixa tonal somente leitura para metadados não editáveis como nome da instituição ou bandeira) e `EntityEditToggleCard` (card tonal envolto em `React.memo` com `TertiarySwitch` no padrão Stitch).
- **Guardas de Performance e Desmontagem Antecipada:** Envolto em `React.memo`, retorna `null` imediatamente enquanto `open === false` (evitando montar a árvore/portal do MUI `Dialog` em repouso), recebe formulários filhos construídos sob demanda (`{editModalOpen && (...)}`) e isola a re-renderização das listas de fundo das 5 páginas Core (`*MainContent` em `React.memo`).
- **Política Sem Inativação / Sem Exclusão:** O botão destrutivo `DeleteButton` só é renderizado quando a prop opcional `onDelete` é explicitamente fornecida. Como a edição das 5 entidades Core não realiza inativação, todas as 5 páginas omitem `onDelete`, exibindo apenas **Cancel** e **Save Changes**.
- **Feedback Padronizado:** Todas as 5 telas disparam feedback de sucesso/erro via `NotificationPopup` após a conclusão do `PUT`/`PATCH` e recarregam os dados atualizados.

### Integração de Edição por Página (`api.js` + `helpers.js`)

| Página | Endpoint & Método | Função `api.js` | Helpers de Payload e Validação (`helpers.js`) | Regra de Envio |
| :--- | :--- | :--- | :--- | :--- |
| **`Banks`** | `PUT /api/public/v1/User/banks` | `updateUserBank` | `resolveUserBankId`, `validateBankNickname`, `buildPutUserBankPayload` | Envia `{ bank_id, nickname }` (1..150 caracteres). |
| **`Cards`** | `PUT /api/public/v1/User/bank-card` | `updateUserCard` | `formatCardDateForInput`, `isFutureCardDate`, `validateEditCardForm`, `buildPutUserCardPayload` | Envia `{ id, nickname, expire_at }` exigindo data estritamente futura. |
| **`Budget`** | `PATCH /api/public/v1/User/goal` | `updateUserGoal` | `formatGoalDateForInput`, `isFutureGoalDate`, `buildPatchUserGoalPayload`, `validateEditGoalForm` | PATCH parcial real (apenas campos alterados + `id`), com teto `1..100` quando `is_percent = true` via `EntityEditToggleCard`. |
| **`Categories`** | `PATCH /api/public/v1/User/category` | `updateUserCategory` | `resolveCategoryOriginalGoalId`, `mapCategoryToEditForm`, `buildPatchUserCategoryPayload`, `validateEditCategoryForm` | PATCH parcial real com pré-preenchimento XOR (`goal` vs `parent_category`) e bloqueio de autorreferência. |
| **`Transactions`** | `PATCH /api/public/v1/Payment` | `updatePaymentTransaction` | `mapTransactionToEditForm`, `buildPatchTransactionPayload`, `validateEditTransactionForm`, `isValidAmountInput`, `parseAmountInput` | PATCH parcial real nos 11 campos mutáveis, enviando valor absoluto (`>= 0.01`, até 2 casas decimais) e `card: 0` / `scheduler: 0` ao limpar vínculos. |

```mermaid
sequenceDiagram
    autonumber
    actor User as Usuário
    participant Page as Página CRUD (Banks / Cards / Budget / Categories / Transactions)
    participant Modal as EntityEditModal (Stitch Template)
    participant Helpers as Page Helpers (helpers.js)
    participant Api as coreApi (Axios / mockData.js)
    participant Core as NievoEasyFin.Core
    participant Toast as NotificationPopup

    User ->>+ Page: Clica em Editar em um registro ativo (handleOpenEditModal via useCallback)
    Page ->>+ Helpers: Mapeia registro atual para estado inicial do formulário
    Helpers -->>- Page: initialForm
    Page ->>+ Modal: Monta EntityEditModal (open = true, filhos condicionais editModalOpen, sem onDelete)
    Note over Page,Modal: *MainContent (React.memo) permanece isolado sem re-renderizar durante abertura ou digitação
    User ->> Modal: Altera campos (handleEditFormChange) e clica em Save Changes
    Modal ->> Page: onSubmit()
    Page ->>+ Helpers: Monta payload (PUT ou PATCH parcial) e executa validação client-side
    Helpers -->>- Page: payload / erro de validação

    alt Validação Client-Side Falha (ex: sem alterações ou campo inválido)
        Page ->> Modal: Exibe Alert inline (feedback)
    else Payload Válido
        Page ->>+ Api: PUT / PATCH (/api/public/v1/User/* ou /api/public/v1/Payment)
        Api ->>+ Core: Requisição HTTP autenticada (Bearer Token)
        Core -->>- Api: 200 OK (code + message) ou 400/404 (ResponseApiError)
        Api -->>- Page: Resposta padronizada

        alt Erro Retornado pela API (400 / 404)
            Page ->> Modal: Exibe mensagem de erro inline
            Page ->> Toast: Notifica falha da atualização
        else Sucesso (200 OK)
            Page ->>- Modal: Fecha modal (open = false, desmonta retornando null)
            Page ->>+ Toast: Exibe confirmação de sucesso (3500 ms)
            Toast -->>- User: Feedback visual no topo da tela
            Page ->> Api: Recarrega listagem atualizada
        end
    end
    deactivate Page
```

---

## 🗑️ 7. Componente Reutilizável `EntityDeleteModal` e Remoção das Entidades Core

O componente modular [`src/components/EntityDeleteModal/`](../../../../../frontend/web/src/components/EntityDeleteModal/) implementa o fluxo padronizado de confirmação de remoção lógica e cancelamento de transações sob o Design System **"The Silent Navigator"** no padrão MVC do projeto:

```text
src/components/EntityDeleteModal/
├── index.jsx                # Controller (React.memo): normaliza rótulos i18n, memoiza handlers (useCallback), retorna null quando fechado (if (!open) return null), gera IDs ARIA e bloqueia fechamento durante envio
├── View.jsx                 # Template puro MUI (React.memo) com paperProps memoizado, disableScrollLock, MODAL_TRANSITION_DURATION ({ enter: 120, exit: 90 }), resumo do alvo, caixa de consequências e ações CANCEL / CONFIRM
├── styles.js                # Estilos MUI styled para Ethos Clarity (Light) e Nocturnal Calm (Dark) com scrim translúcido rápido (sem backdropFilter) e contain: 'layout paint style'
└── EntityDeleteModal.test.js # Testes automatizados cobrindo scrim sem blur, guardas de performance, renderização, acessibilidade, temas e callbacks
```

### Principais Características Visuais e Funcionais
- **Separação Estrita de Fluxos (`EntityEditModal` intacto):** O modal de edição (`EntityEditModal`) permanece estritamente sem botão de exclusão; a remoção/cancelamento é acionada exclusivamente pelo ícone de lixeira (`DeleteOutlineIcon`) nos cards das 5 telas Core.
- **Explicação de Consequências Acima das Ações (`ImpactNoticeBox`):** Exibe o título do impacto e a explicação específica da cascata da entidade diretamente acima do rodapé com os botões **`CANCEL`** e **`CONFIRM`**, além de banner resumido do registro selecionado (`TargetEntityBanner`) e alerta inline para erros de API.
- **Regras Visuais de Elegibilidade:**
  - **`Cards`:** O ícone de lixeira é exibido apenas para cartões ativos (`canDeleteUserCard`).
  - **`Transactions`:** Transações já com status `Cancelado` (`isTransactionCancelled`) permanecem visíveis na listagem com badge destacado e ocultam o ícone de lixeira para evitar tentativas duplicadas.
- **Acessibilidade, Performance e Temas Dual Light/Dark:** Atributos `aria-labelledby`, `aria-describedby` e `aria-modal="true"`, *scrim* translúcido rápido sem `backdropFilter: blur` (`rgba(15, 20, 26, 0.72)` no modo escuro; `rgba(15, 23, 42, 0.45)` no modo claro), contenção CSS `contain: 'layout paint style'`, `disableScrollLock`, transição ágil (`{ enter: 120, exit: 90 }`), desmontagem antecipada `if (!open) return null` com `React.memo`, superfícies tonais para **Ethos Clarity** (Light) e **Nocturnal Calm** (Dark) e bloqueio de fechamento enquanto `submitting = true`.

### Integração de Remoção por Página (`api.js` + `helpers.js`)

| Página | Endpoint & Método | Função `api.js` | Helpers (`helpers.js`) | Efeito Explicado no Modal |
| :--- | :--- | :--- | :--- | :--- |
| **`Banks`** | `DELETE /api/public/v1/User/banks?bank_name=...` | `deleteUserBank` | `resolveDeleteBankName`, `buildDeleteUserBankParams` | Inativa a conta bancária do usuário, inativa todos os cartões vinculados ao mesmo banco e cancela as transações associadas (sem alterar `accounts.bank`). |
| **`Cards`** | `DELETE /api/public/v1/User/bank-card?user_bank_card_id=...` | `deleteUserCard` | `canDeleteUserCard`, `buildDeleteUserCardParams` | Inativa o cartão ativo da carteira e cancela todas as transações vinculadas a ele. |
| **`Budget`** | `DELETE /api/public/v1/User/goal?id=...` | `deleteUserGoal` | `buildDeleteUserGoalParams` | Inativa a meta financeira e, em cascata, todas as categorias e subcategorias vinculadas, preservando as transações financeiras. |
| **`Categories`** | `DELETE /api/public/v1/User/category?id=...` | `deleteUserCategory` | `buildDeleteUserCategoryParams` | Inativa a categoria e recursivamente todas as subcategorias descendentes, preservando as transações financeiras. |
| **`Transactions`** | `DELETE /api/public/v1/Payment?id=...` | `deletePaymentTransaction` | `isTransactionCancelled`, `buildDeleteTransactionParams` | Altera o status da transação para `Cancelado` mantendo o registro visível no histórico. |

```mermaid
sequenceDiagram
    autonumber
    actor User as Usuário
    participant Page as Página Core (Banks / Cards / Budget / Categories / Transactions)
    participant Modal as EntityDeleteModal
    participant Helpers as Page Helpers (helpers.js)
    participant Api as coreApi (Axios / mockData.js)
    participant Core as NievoEasyFin.Core
    participant Toast as NotificationPopup

    User ->>+ Page: Clica no ícone de lixeira (DeleteOutlineIcon) em um card elegível (handleOpenDeleteModal)
    Page ->>+ Modal: Monta EntityDeleteModal (open = true) com resumo do alvo e impacto acima de CANCEL / CONFIRM
    Note over Page,Modal: *MainContent (React.memo) permanece isolado sem re-renderizar ao abrir ou fechar o modal

    alt Usuário clica em CANCEL ou fecha o diálogo
        User ->> Modal: CANCEL
        Modal -->> Page: onClose()
        Page ->> Modal: Fecha diálogo (open = false, desmonta retornando null) sem efetuar chamadas
    else Usuário clica em CONFIRM
        User ->> Modal: CONFIRM
        Modal ->> Page: onConfirm()
        Page ->>+ Helpers: Monta parâmetros de consulta (bank_name / user_bank_card_id / id)
        Helpers -->>- Page: queryParams
        Page ->>+ Api: DELETE (/api/public/v1/User/* ou /api/public/v1/Payment)
        Api ->>+ Core: Requisição HTTP autenticada (Bearer Token + Query Params)
        Core -->>- Api: 200 OK (code + message) ou 400/404 (ResponseApiError)
        Api -->>- Page: Resposta padronizada

        alt Erro Retornado pela API (400 / 404)
            Page ->> Modal: Exibe Alert inline de erro e reabilita botões
            Page ->> Toast: Notifica falha na remoção
        else Sucesso (200 OK)
            Page ->>- Modal: Fecha modal (open = false, desmonta retornando null)
            Page ->>+ Toast: Exibe confirmação de sucesso (3500 ms)
            Toast -->>- User: Feedback visual no topo da tela
            Page ->> Api: Recarrega listagem atualizada (mantendo transações Cancelado visíveis)
        end
    end
    deactivate Page
```

---

## 🧭 8. Componente Modular `Header` (Superfície Frosted Glass e Contraste WCAG AA+)

O componente modular [`src/components/Header/`](../../../../../frontend/web/src/components/Header/) implementa a barra superior fixa (*sticky frosted glass*) da aplicação sob o Design System **"The Silent Navigator"**, garantindo adaptação tonal determinística entre **Ethos Clarity** (Light) e **Nocturnal Calm** (Dark) com contraste **WCAG 2.1 AA+ (`>= 4.5:1`)** em todos os elementos interativos e tipográficos:

```text
src/components/Header/
├── index.jsx       # Controller: carrega dados do usuário via Core API e gerencia ações rápidas (nova transação, notificações, logout)
├── View.jsx        # Template puro MUI com HeaderContainer (elevation={0}), exports temáticos e atributos aria-label / title
├── styles.js       # Componentes MUI styled consumindo resolveHeaderThemeStyles (HeaderContainer, GreetingTitle, GreetingSubtitle, StatusChip, NotificationIconButton, NotificationBadge)
├── helpers.js      # Funções puras hexToRgba(hexColor, alpha) e resolveHeaderThemeStyles(theme) para resolução de tokens Light/Dark
├── api.js          # Chamada GET /api/public/v1/User/details via coreApi
└── Header.test.js  # 6 testes automatizados (node --test) validando tokens, contraste WCAG 2.1 AA+ e sincronização data-theme
```

### Principais Características Visuais, Semânticas e de Acessibilidade
- **Superfície Frosted Glass Adaptativa (`HeaderContainer`):** Em vez de fundo claro fixo, deriva dinamicamente sua transparência de `palette.background.paper` via `hexToRgba` (`rgba(35, 37, 39, 0.85)` a partir de `#232527` no modo escuro; `rgba(255, 255, 255, 0.8)` no modo claro), mantendo `backdropFilter: 'blur(20px)'`, `elevation={0}`, `backgroundImage: 'none'` (eliminando o overlay claro de elevação padrão do `MuiPaper` no modo escuro) e separação tonal inferior sutil (`1px solid rgba(190, 198, 220, 0.08)` no modo escuro; `none` no modo claro).
- **Exports Estilizados com Contraste WCAG 2.1 AA+ (`styles.js` + `helpers.js`):** Os estilos inline da `View.jsx` foram substituídos por componentes `styled` dedicados (`GreetingTitle`, `GreetingSubtitle`, `StatusChip`, `NotificationIconButton` e `NotificationBadge`) guiados por `resolveHeaderThemeStyles(theme)`. No modo escuro, o indicador `NotificationBadge` utiliza um anel (`boxShadow`) casado ao `paperColor` (`#232527`), e `NotificationIconButton` oferece feedback tonal no estado `:hover`.
- **Acessibilidade e Semântica (`View.jsx`):** Define `elevation={0}` explicitamente no `HeaderContainer` e atribui `aria-label` e `title` descritivos aos botões de ação rápida (`Notifications` e `Logout`).
- **Sincronização Global `data-theme` (`ThemeContext.jsx` ↔ `index.css`):** Ao inicializar ou alternar o tema, `ThemeContextProvider` atualiza `document.documentElement.setAttribute('data-theme', mode)`, ativando `:root[data-theme='dark']` em `index.css` (`--app-background-default: #1a1c1e` vs `#f4f6f8` no modo claro) para impedir qualquer vazamento branco do `body` sob o cabeçalho translúcido.
- **Verificação Automatizada (`Header.test.js`):** 6 testes unitários e de contrato executados via `node --test` validando a conversão `hexToRgba` (3 e 6 dígitos + fallback seguro), os tokens resolvidos de **Nocturnal Calm** e **Ethos Clarity**, o cálculo matemático de luminância relativa e razão de contraste WCAG 2.1 (`>= 4.5:1`) sobre o fundo composto, a ausência de fundos claros fixos ou bordas hex opacas em `styles.js`/`View.jsx` e a sincronização `data-theme` entre `ThemeContext.jsx` e `index.css`.

### Matriz de Tokens Resolvidos (`resolveHeaderThemeStyles`)

| Token / Elemento | Ethos Clarity (Light) | Nocturnal Calm (Dark) | Componente / Camada |
| :--- | :--- | :--- | :--- |
| **Fundo Frosted (`backgroundColor`)** | `rgba(255, 255, 255, 0.8)` (`#ffffff` @ `0.8`) | `rgba(35, 37, 39, 0.85)` (`#232527` @ `0.85`) | `HeaderContainer` (`blur(20px)`, `backgroundImage: none`) |
| **Borda Inferior (`borderBottom`)** | `none` | `1px solid rgba(190, 198, 220, 0.08)` | `HeaderContainer` |
| **Saudação (`greetingColor`)** | `#1a1c1e` | `#e3e2e6` | `GreetingTitle` |
| **Subtítulo (`subtitleColor`)** | `#43474e` | `#c3c6cf` | `GreetingSubtitle` |
| **Chip de Status (`chipBackground` / `chipColor` / `chipBorder`)** | `#eef0f4` / `#00639e` / `none` | `#35373a` / `#86cbff` / `1px solid rgba(134, 203, 255, 0.24)` | `StatusChip` |
| **Botão de Notificações (`notificationIconColor` / hover)** | `#43474e` / `rgba(85, 95, 113, 0.08)` | `#c3c6cf` / `rgba(190, 198, 220, 0.12)` | `NotificationIconButton` |
| **Anel do Indicador (`badgeRingColor`)** | `#ffffff` | `#232527` | `NotificationBadge` |
| **Ícone de Logout (`logoutIconColor`)** | `#ba1a1a` | `#ffb4ab` | `IconButton` (`color="error"`) |
| **Fundo Global (`--app-background-default`)** | `#f4f6f8` (`:root`) | `#1a1c1e` (`:root[data-theme='dark']`) | `body` (`index.css` + `ThemeContext.jsx`) |

### Fluxo de Resolução de Tema e Sincronização do `Header`

```mermaid
flowchart TD
    start_theme(["Início: Carga da Aplicação ou Alternância de Tema"]) --> read_mode[/"Lê themeMode no localStorage ou dispara toggleColorMode"/]
    read_mode --> sync_dom["ThemeContextProvider atualiza atributo data-theme em document.documentElement"]
    sync_dom --> check_mode{"Modo de tema selecionado?"}

    check_mode -->|"dark (Nocturnal Calm)"| dark_css["index.css aplica --app-background-default #1a1c1e no body"]
    dark_css --> dark_mui[["createTheme executa getDesignTokens para modo dark"]]
    dark_mui --> dark_tokens["resolveHeaderThemeStyles gera rgba(35, 37, 39, 0.85), backgroundImage none, textos #e3e2e6 / #c3c6cf e StatusChip #35373a / #86cbff"]
    dark_tokens --> end_dark(["Fim: Header Frosted Dark e Body sincronizados com contraste WCAG AA+"])

    check_mode -->|"light (Ethos Clarity)"| light_css["index.css aplica --app-background-default #f4f6f8 no body"]
    light_css --> light_mui[["createTheme executa getDesignTokens para modo light"]]
    light_mui --> light_tokens["resolveHeaderThemeStyles gera rgba(255, 255, 255, 0.8), backgroundImage none, textos #1a1c1e / #43474e e StatusChip #eef0f4 / #00639e"]
    light_tokens --> end_light(["Fim: Header Frosted Light preservado com contraste WCAG AA+"])
```

---

## ⚡ 9. Otimização de Performance e Isolamento de Renderização dos Modais

Para eliminar travamentos de abertura e latência durante a digitação nos modais de criação, edição e remoção sobre o `Header` *frosted glass*, toda a camada de diálogos e as 5 telas Core (`Banks`, `Budget`, `Cards`, `Categories` e `Transactions`) adotam uma arquitetura combinada de **isolamento de composição GPU**, **montagem preguiçosa** e **estabilidade referencial em React**:

### Camadas de Otimização Aplicadas

1. **Composição GPU e Layout (`EntityEditModal/styles.js`, `EntityDeleteModal/styles.js` e `View.jsx`):**
   - **Scrim Translúcido Rápido (sem `backdropFilter` em tela cheia):** Remoção de `backdropFilter: blur(...)` no `.MuiBackdrop-root` de `StyledEntityDialog` e `StyledDeleteDialog`, substituído por `rgba(15, 20, 26, 0.72)` (Dark) e `rgba(15, 23, 42, 0.45)` (Light), evitando múltiplas passagens custosas de composição sobre o `Header` translúcido.
   - **Contenção CSS (`contain: 'layout paint style'`):** Isola cálculos de layout, pintura e estilo dentro de `.MuiDialog-paper`.
   - **Sem Travamento Síncrono de Scroll (`disableScrollLock`):** Aplicado nos modais `EntityEditModal`, `EntityDeleteModal` e nos `<Dialog>` de criação das 5 telas Core para eliminar *reflow* global no `body`.
   - **Transições e Props Estáveis:** Constante compartilhada `MODAL_TRANSITION_DURATION = { enter: 120, exit: 90 }` e `paperProps` memoizado via `useMemo` em ambos os modais reutilizáveis.
2. **Montagem Preguiçosa e Desmontagem Antecipada:**
   - `EntityEditModal` e `EntityDeleteModal` (Controllers em `index.jsx`) retornam `null` imediatamente quando `open === false` (`if (!open) return null;`), evitando manter árvores/portais do MUI `Dialog` montados em segundo plano.
   - Nas 5 telas Core, tanto o formulário interno do `<Dialog>` de criação quanto os campos filhos de `<EntityEditModal>` são construídos condicionalmente apenas quando abertos (`{modalOpen && (...)}` e `{editModalOpen && (...)}`).
3. **Estabilidade Referencial (`useText.js`, `useCallback` e `React.memo`):**
   - [`src/hooks/useText.js`](../../../../../frontend/web/src/hooks/useText.js) exporta `useText()` retornando sempre o mesmo objeto imutável `TEXT_HOOK_RESULT = Object.freeze({ t: translateText })`.
   - Todos os 5 controllers Core estabilizam callbacks de abertura, fechamento, alteração de formulário, filtros e notificação com `useCallback`.
   - O conteúdo principal de fundo de cada tela é encapsulado em um subcomponente `*MainContent` envolto em `React.memo`, garantindo que abrir modais ou digitar em formulários não re-renderize grades, cards ou catálogos de fundo.

### Matriz de Isolamento e Memoização nas 5 Telas Core

| Página | Subcomponente Isolado (`React.memo`) | Handlers Estabilizados (`index.jsx` / `useCallback`) | Estruturas Memoizadas & Formatadores Cacheados |
| :--- | :--- | :--- | :--- |
| **`Banks`** | `BanksMainContent` | `handleOpenModal`, `handleCloseModal`, `handleFormChange`, `handleOpenEditModal`, `handleCloseEditModal`, `handleEditFormChange`, `handleOpenDeleteModal`, `handleCloseDeleteModal`, `handleCloseNotification` | `linkedBankNames` (`useMemo` com `Set` para lookup `O(1)` no catálogo de instituições) + montagem preguiçosa `{modalOpen && ...}` / `{editModalOpen && ...}`. |
| **`Budget`** | `BudgetMainContent` | `handleOpenModal`, `handleCloseModal`, `handleFormChange`, `handleOpenEditModal`, `handleCloseEditModal`, `handleEditFormChange`, `handleOpenDeleteModal`, `handleCloseDeleteModal`, `handleCloseNotification` | `totalMonetaryTarget` (`useMemo` no controller) + `GOAL_DATE_FORMATTER` (`Intl.DateTimeFormat` em escopo de módulo) + montagem preguiçosa dos diálogos. |
| **`Cards`** | `CardsMainContent` | `handleFilterChange`, `handleOpenModal`, `handleCloseModal`, `handleFormChange`, `handleOpenEditModal`, `handleCloseEditModal`, `handleEditFormChange`, `handleOpenDeleteModal`, `handleCloseDeleteModal`, `handleCloseNotification` | `CARD_EXPIRATION_FORMATTER` (`Intl.DateTimeFormat` em escopo de módulo para `MM/YY`) + montagem preguiçosa dos diálogos. |
| **`Categories`** | `CategoriesMainContent` | `handleOpenModal`, `handleCloseModal`, `handleFormChange`, `handleOpenEditModal`, `handleCloseEditModal`, `handleEditFormChange`, `handleOpenDeleteModal`, `handleCloseDeleteModal`, `handleCloseNotification` | `useMemo` em passagem única para `{ rootCount, subCount, categoriesById }` (`Map` com lookup `O(1)` de categoria pai), `availableParentCategories`, `goalMenuItems` e `editParentMenuItems`. |
| **`Transactions`** | `TransactionsMainContent` | `handleFilterChange`, `handleResetFilters`, `handleOpenModal`, `handleCloseModal`, `handleFormChange`, `handleOpenEditModal`, `handleCloseEditModal`, `handleEditFormChange`, `handleOpenDeleteModal`, `handleCloseDeleteModal`, `handleCloseNotification` | `TRANSACTION_DATE_FORMATTER` (`Intl.DateTimeFormat` em escopo de módulo), `hasSelectedEditCategory` e 7 listas `MenuItem` memoizadas (`situationMenuItems`, `typeMenuItems`, `statusMenuItems`, `categoryMenuItems`, `bankMenuItems`, `cardMenuItems`, `schedulerMenuItems`). |

### Fluxo de Decisão de Montagem Preguiçosa e Isolamento de Renderização

```mermaid
flowchart TD
    start_modal(["Início: Interação na Página Core ou Digitação no Formulário"]) --> check_event{"Tipo de atualização de estado?"}

    check_event -->|"Alteração de dados principais ou filtros"| render_bg["Controller atualiza lista principal ou filtros"]
    render_bg --> memo_check_data{"Props de *MainContent mudaram?"}
    memo_check_data -->|"Sim"| rerender_main["Re-renderiza *MainContent usando formatadores Intl cacheados e Set/Map em O(1)"]
    memo_check_data -->|"Não"| skip_main_a(["Fim: React.memo ignora re-renderização do fundo"])
    rerender_main --> end_bg(["Fim: Listagem principal atualizada"])

    check_event -->|"Abrir, digitar ou fechar modal"| check_open{"Estado open do modal é true?"}
    check_open -->|"Não (fechado)"| early_null["Controller do modal retorna null e blocos condicionais omitidos"]
    early_null --> end_closed(["Fim: Zero árvores MUI Dialog montadas em repouso"])

    check_open -->|"Sim (aberto)"| check_bg_props{"Props de *MainContent mudaram (useCallback + useText estável)?"}
    check_bg_props -->|"Não"| skip_bg["React.memo preserva *MainContent intacto sem re-renderizar cards ou listas"]
    check_bg_props -->|"Sim"| update_bg["Atualiza *MainContent apenas se lista/filtro mudou"]
    skip_bg --> render_dialog["Monta filhos do formulário sob demanda com disableScrollLock e transição 120ms/90ms"]
    update_bg --> render_dialog
    render_dialog --> gpu_scrim["Aplica scrim translúcido rápido sem backdropFilter e contain: layout paint style no Dialog Paper"]
    gpu_scrim --> end_open(["Fim: Modal responsivo sem travamento GPU nem reflow global"])
```

---

## 🧪 10. Testes Automatizados e Pipeline de CI (`frontend-tests.yml`)

A qualidade estática, comportamental, de renderização UI e de empacotamento do cliente web é verificada localmente e de forma automatizada no GitHub Actions através de uma **suíte híbrida** composta pelo test runner nativo do **Node.js** (`node --test` para lógica pura e contratos) combinado a **Vitest 5 + React Testing Library + jsdom** (para testes de renderização, interação, i18n e temas), além de **ESLint** e **Vite 7**.

### Execução Local e Scripts Portáteis (`package.json`, `vite.config.js` & `makefile`)

- **Requisito de Runtime:** Node.js `^20.19.0 || >=22.12.0` (exigido pelo Vite 7); a pipeline de CI utiliza **Node.js `24.x`**.
- **Scripts em [`frontend/web/package.json`](../../../../../frontend/web/package.json):**
  ```json
  "test": "node --test \"src/**/*.test.js\" && vitest run",
  "test:unit": "node --test \"src/**/*.test.js\"",
  "test:ui": "vitest run"
  ```
  As aspas em torno de `"src/**/*.test.js"` impedem que shells POSIX (`/bin/sh`) expandam o glob parcialmente em apenas 1 nível de subdiretório, delegando a resolução recursiva ao próprio `node --test` em Linux, macOS e Windows. O bloco `test` em [`frontend/web/vite.config.js`](../../../../../frontend/web/vite.config.js) configura o Vitest com `environment: 'jsdom'`, `include: ['src/**/*.test.jsx']` e `setupFiles: './src/core/test-utils/vitest.setup.js'`, apoiado pelo helper `renderWithProviders` (`src/core/test-utils/renderWithProviders.jsx`).
- **Atalho no [`makefile`](../../../../../makefile):**
  ```bash
  make web-test
  # executa: npm --prefix ./frontend/web test
  ```

### Cobertura das Suítes Atuais (`frontend/web/src/`)

Atualmente a suíte híbrida reúne **14 arquivos de teste (87 testes automatizados)** — sendo **12 arquivos `*.test.js` (77 testes `node --test`)** e **2 arquivos `*.test.jsx` (10 testes Vitest 5 + React Testing Library + jsdom)**:

| Escopo | Runner | Arquivos de Teste |
| :--- | :--- | :--- |
| **Configuração em Runtime (`src/config/`)** | `node --test` | `env.test.js` (4 testes cobrindo precedência `window.__ENV__`, fallback e `isMockEnabled`) |
| **Componentes Reutilizáveis (`src/components/`)** | `node --test` | `EntityDeleteModal/EntityDeleteModal.test.js`, `EntityEditModal/EntityEditModal.test.js`, `Header/Header.test.js`, `NotificationPopup/NotificationPopup.test.js` |
| **Páginas — Contratos & Helpers (`src/pages/`)** | `node --test` | `Banks/Banks.test.js`, `Budget/Budget.test.js`, `Cards/Cards.test.js`, `Categories/Categories.test.js`, `Dashboard/Dashboard.test.js`, `Settings/Settings.test.js`, `Transactions/Transactions.test.js` |
| **Templates & Páginas — Renderização UI (`src/core/`, `src/pages/`)** | `Vitest 5 + RTL (jsdom)` | `core/templates/Templates.test.jsx` (3 testes), `pages/Dashboard/Dashboard.test.jsx` (7 testes) |

### Pipeline Automatizada no GitHub Actions (`.github/workflows/frontend-tests.yml`)

O workflow **`Frontend Tests`** ([`.github/workflows/frontend-tests.yml`](../../../../../.github/workflows/frontend-tests.yml)) espelha a disciplina do workflow de backend e garante validação completa antes da integração de qualquer alteração:

- **Gatilhos:** `pull_request` (sem filtro `paths`, evitando *required status checks* pendentes quando o PR altera apenas outros diretórios) e `workflow_dispatch` (disparo manual).
- **Segurança & Concorrência:** `permissions: { contents: read }` e `concurrency` agrupada por `${{ github.workflow }}-${{ github.event.pull_request.number || github.ref }}` com `cancel-in-progress: true`.
- **Ambiente & Passos (`ubuntu-latest`, `working-directory: frontend/web`):**
  1. `actions/checkout@v4`
  2. `actions/setup-node@v4` (`node-version: '24.x'`, `cache: 'npm'`, `cache-dependency-path: frontend/web/package-lock.json`)
  3. `npm ci`
  4. `npm run lint` (`eslint .`)
  5. `npm test` (`node --test "src/**/*.test.js" && vitest run`)
  6. `npm run build` (`vite build`)

> Para o fluxograma de decisão detalhado da pipeline e todos os comandos locais de desenvolvimento e CI/CD, consulte [Procedimentos Operacionais — Ambiente e Desenvolvimento](../ProcedimentosOperacionais/intro.md).
