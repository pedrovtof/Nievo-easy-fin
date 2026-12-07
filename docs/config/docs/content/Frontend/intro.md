# Arquitetura e Componentes do Frontend

O cliente web do **Nievo EasyFin** é uma Single Page Application (SPA) moderna, acessível e responsiva construída em **React 19** com o bundler de alta performance **Vite 7** e estilização visual com **Material UI (MUI)**, seguindo o Design System **"The Intentional Calm / The Silent Navigator"**.

---

## 🚀 1. Tecnologias e Decisões de Arquitetura

- **React 19 + Vite 7:** Escolhido pela inicialização instantânea do servidor de desenvolvimento (HMR), compilação ultrarrápida e footprint reduzido no bundle final de produção.
- **Material UI (MUI) & Design System "The Silent Navigator":** Utilizado como biblioteca padronizada de componentes com abordagem *tonal-first* (sem divisores de `1px`, priorizando camadas de superfície `surface.main`, `surface.high`, `surface.highest` e tipografia editorial `Manrope` + `Inter`).
- **React Router DOM (v7):** Gerenciamento de rotas do lado do cliente com suporte a rotas públicas, rotas protegidas e redirecionamentos automáticos.

---

## 📁 2. Padrão de Estrutura de Arquivos Modular

Cada página e componente modular no diretório `frontend/web/src/` segue rigorosamente a separação de responsabilidades em 4 arquivos padronizados:

```
src/pages/Transactions/
├── index.jsx      # Controller: gerencia estado, efeitos e regras de negócio
├── View.jsx       # Template: apresentação pura JSX e componentes MUI
├── styles.js      # Estilização customizada (MUI styled consumindo tokens do tema)
└── api.js         # Chamadas HTTP REST para os endpoints do backend via Axios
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
| `/register` | `Register` | Pública | `PublicRoute` | `POST /api/public/v1/Users/singup`<br>`POST /api/public/v1/Users/singup-sso` | Criação de conta com validação de termos. |
| `/forgot-password`| `ForgotPassword`| Pública | `PublicRoute` | `POST /api/public/v1/Users/password-reset`<br>`PATCH /api/public/v1/Users/password-reset` | Solicitação e confirmação de PIN de redefinição de senha. |
| `/confirm-email` | `ConfirmEmail` | Pública | `PublicRoute` | `POST /api/public/v1/Authenticator/validate:email` | Validação de PIN de ativação de conta. |
| `/terms` | `Terms` | Pública | Livre | `GET /api/public/v1/Authenticator/accept-terms:singup` | Exibição pública dos Termos de Uso vigentes no sistema. |
| `/` | `Dashboard` | Protegida| `ProtectedRoute` | `GET /dashboard` (Mock/ Futuro) | Visão geral de saldo, receitas e despesas recentes em Real Brasileiro (`R$`). |
| `/transactions` | `Transactions` | Protegida| `ProtectedRoute` | `GET / POST / PATCH /api/public/v1/Payment`<br>`GET /api/public/v1/Payment/status`<br>`GET /api/public/v1/Payment/type`<br>`GET /api/public/v1/Payment/scheduler`<br>`GET /api/public/v1/Payment/situation` | Listagem paginada com filtros (incluindo situação Entrada/Saída), formatação monetária em Real Brasileiro (`R$`), criação com validação de até 2 casas decimais (`step="0.01"`) e edição parcial via `EntityEditModal` (`PATCH`) nos 11 campos mutáveis (incluindo `card: 0` e `scheduler: 0` para desvincular). |
| `/banks` | `Banks` | Protegida| `ProtectedRoute` | `GET / POST / PUT /api/public/v1/User/banks`<br>`GET /api/public/v1/Bank` | Gestão de contas bancárias vinculadas ao usuário, catálogo de bancos e edição de apelido via `EntityEditModal` (`PUT /api/public/v1/User/banks`) sem inativação. |
| `/cards` | `Cards` | Protegida| `ProtectedRoute` | `GET / POST / PUT /api/public/v1/User/bank-card`<br>`GET /api/public/v1/Bank/card`<br>`GET /api/public/v1/Card/type`<br>`GET /api/public/v1/Card/flag` | Carteira de cartões do usuário, filtros por bandeira/banco, catálogo de cartões e edição de apelido e data de expiração futura via `EntityEditModal` (`PUT /api/public/v1/User/bank-card`). |
| `/budget` | `Budget` | Protegida| `ProtectedRoute` | `GET / POST / PATCH /api/public/v1/User/goal` | Planejamento, criação e atualização parcial de metas financeiras (valor fixo em `R$` ou percentual limitado a `1..100%`) via `EntityEditModal` com `EntityEditToggleCard`. |
| `/categories` | `Categories` | Protegida| `ProtectedRoute` | `GET / POST / PATCH /api/public/v1/User/category`<br>`GET /api/public/v1/User/goal` | Hierarquia de categorias com vínculo exclusivo (XOR) a Metas (exibidas em `R$` ou `%`) ou Categoria Pai, criação e atualização parcial via `EntityEditModal` com prevenção de autorreferência. |
| `/settings` | `Settings` | Protegida| `ProtectedRoute` | `GET /api/public/v1/User/details`<br>`PATCH /api/public/v1/User`<br>`POST /auth/change-password` | Exibição enxuta em layout vertical empilhado dos detalhes principais do usuário autenticado (`name`, `email` bloqueado para edição, `phone`), atualização cadastral e de alertas de orçamento via `PATCH /api/public/v1/User` (`full_name`, `phone`, `budget_alert`) com feedback visual pelo componente reutilizável `NotificationPopup` (`Snackbar` no topo da tela com timeout padrão de `3500` ms / 3.5 segundos), moeda padrão fixada em Real Brasileiro (`BRL`), alternância de tema e troca de senha. |

---

## 🔄 4. Fluxo de Integração Frontend ↔ Auth API (`5090`) & Core API (`5203`)

O módulo [`src/services/api.js`](../../../../../frontend/web/src/services/api.js) expõe duas instâncias Axios pré-configuradas com interceptors de JWT e suporte a Mock:
- **`authApi` (`VITE_BASE_AUTH_URL`, padrão `http://localhost:5090`):** Utilizada pelas páginas `Login`, `Register`, `ForgotPassword`, `ConfirmEmail`, `Terms` e `Settings` (troca de senha) para comunicação com o serviço `NievoEasyFin.Auth`.
- **`coreApi` (`VITE_BASE_CORE_URL`, padrão `http://localhost:5203`):** Utilizada pelo `Header` e pelas páginas `Settings` (`GET /api/public/v1/User/details`), `Transactions`, `Banks`, `Cards`, `Budget`, `Categories` e `Dashboard` para comunicação com o serviço `NievoEasyFin.Core`.

```mermaid
sequenceDiagram
    autonumber
    actor User as Usuário
    participant View as React View/Controller
    participant AuthAxios as authApi (VITE_BASE_AUTH_URL :5090)
    participant CoreAxios as coreApi (VITE_BASE_CORE_URL :5203)
    participant Auth as NievoEasyFin.Auth
    participant Core as NievoEasyFin.Core

    User->>View: Realiza login ou validação de conta
    View->>AuthAxios: POST /api/public/v1/Authenticator/singin
    AuthAxios->>Auth: HTTP POST (porta 5090)
    Auth-->>AuthAxios: 200 OK (Token JWT)

    User->>View: Acessa rota na Sidebar (/transactions, /banks, /cards, /budget, /categories)
    View->>CoreAxios: Dispara chamadas GET paginadas (page, page_size)
    CoreAxios->>Core: HTTP GET (porta 5203) + Header Authorization: Bearer <JWT>
    Core-->>CoreAxios: 200 OK ResponseApiSucess (items, records)
    CoreAxios-->>View: Retorna payload padronizado
    View-->>User: Renderiza superfícies tonais e listas sem divisores
```

---

## 🎨 5. Tema e Suporte Completo a Dados Simulados (`mockData.js`)

- **Contexto de Tema (`ThemeContext.jsx` e `theme/theme.js`):** Permite a alternância dinâmica entre modo claro (**Ethos Clarity** / Light Mode) e modo escuro (**Nocturnal Calm** / Dark Mode) persistida em `localStorage`, incluindo o ajuste do token `primary.dim` do tema escuro para `#a3adbe`.
- **Mapeamento de Textos (`locales/texts.json`):** Centralização das strings e títulos de todas as seções da Sidebar, páginas e rótulos do `EntityEditModal` (`EntityEditModal.*`) para suporte a internacionalização via hook `useText()`.
- **Modo Demonstrativo 100% Funcional (`VITE_USE_MOCK=true`):** O interceptador em `src/services/mockData.js` simula em memória todos os endpoints de Autenticação e do Core (`Payment`, `User/banks`, `User/bank-card`, `User/goal`, `User/category`, `Bank`, `Card`), incluindo os **5 handlers de atualização em memória** (`PUT /api/public/v1/User/banks`, `PUT /api/public/v1/User/bank-card`, `PATCH /api/public/v1/User/goal`, `PATCH /api/public/v1/User/category` e `PATCH /api/public/v1/Payment`), preservando as regras de XOR, validação de ciclos, limpeza de cartão/recorrência via `0` e normalização de sinal `Entrada`/`Saida`, com resumo exposto no `MockGuidePopup`.

---

## ✏️ 6. Componente Reutilizável `EntityEditModal` e Edição das Entidades Core

O componente modular [`src/components/EntityEditModal/`](../../../../../frontend/web/src/components/EntityEditModal/) implementa fielmente o template Stitch **`Entity Edit Modal Template`** seguindo o padrão MVC do projeto:

```text
src/components/EntityEditModal/
├── index.jsx              # Controller: normaliza labels i18n, bloqueia fechamento durante envio e omite Delete por padrão
├── View.jsx               # Template puro MUI + componente auxiliar EntityEditToggleCard
├── styles.js              # Estilos MUI styled para Ethos Clarity (Light) e Nocturnal Calm (Dark)
└── EntityEditModal.test.js # Testes automatizados (node --test) cobrindo estrutura, temas e ausência de Delete
```

### Principais Características Visuais e Funcionais
- **Suporte Dual de Tema (`Ethos Clarity` Light & `Nocturnal Calm` Dark):** Backdrop com glassmorphism (`backdropFilter: blur`), superfícies elevadas sem divisores pesados (`#ffffff` no modo claro; `#283140` no modo escuro), inputs tonais (`#f2f4f4` / `#181D26`) e botões de contraste elevado.
- **Barra Segmentada de Contexto (`EntitySwitcherTrack` / `EntitySwitcherPill`):** Exibe a pílula da entidade ativa sendo editada diretamente abaixo do cabeçalho editorial (`Manrope` + `Inter`).
- **Blocos Auxiliares Exportados:** `EntityEditFieldRow` (grid responsivo de 2 colunas), `EntityEditContextBanner` (faixa tonal somente leitura para metadados não editáveis como nome da instituição ou bandeira) e `EntityEditToggleCard` (card tonal com `TertiarySwitch` no padrão Stitch).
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

    User ->>+ Page: Clica em Editar em um registro ativo
    Page ->>+ Helpers: Mapeia registro atual para estado inicial do formulário
    Helpers -->>- Page: initialForm
    Page ->>+ Modal: Abre EntityEditModal (sem onDelete)
    User ->> Modal: Altera campos e clica em Save Changes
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
            Page ->>- Modal: Fecha modal
            Page ->>+ Toast: Exibe confirmação de sucesso (3500 ms)
            Toast -->>- User: Feedback visual no topo da tela
            Page ->> Api: Recarrega listagem atualizada
        end
    end
```
