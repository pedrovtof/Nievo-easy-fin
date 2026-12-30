# Boas Práticas e Padrões Técnicos

Para garantir a manutenibilidade, testabilidade, legibilidade e segurança do código-fonte no **Nievo EasyFin**, todo o desenvolvimento deve seguir rigorosamente as diretrizes e padrões técnicos descritos neste documento.

---

## 🏛️ 1. Padrões de Arquitetura Backend (C# / .NET)

### 🧱 Princípios SOLID em Serviços e Interfaces
Todo o design de contratos e controllers deve respeitar rigorosamente os princípios do SOLID:

- **Single Responsibility Principle (SRP):** Cada controlador e serviço possui uma única responsabilidade de domínio:
  - `UserController` (Auth) / `IAuthUserService`: Cadastro de contas e ciclo de recuperação de credenciais (`password-reset`) em `/api/public/v1/User`.
  - `AuthenticatorController` / `IAuthenticatorService`: Autenticação ativa de sessão (`singin`), validação de e-mail por PIN e consulta de termos.
  - `UserController` / `IUserService`: Gerenciamento de entidades vinculadas ao usuário logado (contas bancárias, cartões, metas orçamentárias e categorias).
  - `BankController` / `IPublicBankService` & `IPrivateBankService`: Catálogo de instituições financeiras e cartões disponíveis.
  - `CardController` / `ICardService`: Consulta de tipos e bandeiras de cartões.
- **Interface Segregation Principle (ISP):** Interfaces finas e especializadas. Nenhum controller deve ser forçado a depender de métodos de serviço que não utiliza. A interface agregada `IAccountsService` herda de contratos segregados (`ICardService`, `IBankService`, `IUserService`), permitindo injeção granular ou agrupada conforme a necessidade.
- **Dependency Inversion Principle (DIP):** Controladores dependem estritamente de abstrações (interfaces) injetadas no construtor via container de IoC/DI (`Startup.cs`). É terminantemente proibido instanciar ou injetar classes concretas em controllers.

### 🌐 Padrões de API RESTful e Versionamento
- **Versionamento Explícito de Rotas:** Todos os endpoints devem declarar explicitamente a versão da API na rota (ex: `/api/public/v1/[controller]`, `/api/private/v1/[controller]`, `/api/admin/v1/[controller]`).
- **Organização de Diretórios de Controllers:** A árvore de diretórios dos controllers deve espelhar o versionamento e a visibilidade de acesso:
  - `Controllers/Public/v1/`
  - `Controllers/Private/v1/`
  - `Controllers/Admin/v1/`
- **Nomenclatura Orientada a Recursos:** As rotas devem representar substantivos e recursos da aplicação, evitando verbos ou separadores ad-hoc no caminho:
  - Preferir `/api/public/v1/User/banks` em vez de `/api/public/Accounts/user-banks`.
  - Preferir `/api/public/v1/User/goal` e `/api/public/v1/User/category` em vez de rotas com dois pontos (`user:goal`, `user:category`).
  - Manter verbos HTTP semânticos: `GET` para consultas idempotentes, `POST` para criação de recursos, `PATCH` para alterações parciais de estado.

### 🧩 Separação em Camadas, Padronização de Respostas (`EnumErrosApi`) e Injeção de Dependências
- **Interfaces (`NievoEasyFin.Application/Interfaces`):** Todos os serviços, repositórios e clientes externos devem ser expostos via interfaces em `Interfaces/Services`.
- **DTOs de Requisição e Envelopes Padronizados (`ResponseApiSucess` / `ResponseApiError`):** Controllers devem aceitar estritamente objetos Request DTO (`PostCreateUserRequest`, `PostUserBanksRequest`, etc.) e retornar exclusivamente envelopes padronizados com o array numérico `code` preenchido por `EnumErrosApi`:
  - `ResponseApiSucess`: `{ "success": true, "data": ..., "code": [ <enumId> ] }`
  - `ResponseApiError`: `{ "error": true, "messages": [ ... ], "errors": N, "code": [ <enumId1>, ... ] }` (com `messages` e `code` estritamente alinhados por índice).
  - Entidades do banco de dados (EF Core) nunca devem ser expostas diretamente na camada externa da API.
- **Estabilidade Numérica de `EnumErrosApi`:** Todos os códigos existentes (`0..325`) devem permanecer em suas posições originais. Novos códigos (como `#region EndpointSuccessCodes` `326..342`, `#region HealthCheck` `343..355`, `#region GlobalApiPipeline` `356..360`, `#region AnalyticsHealthCheck` `361`, `#region AnalyticsPaymentSummaryBalance` `362..372` e `#region AnalyticsPaymentSummaryGoals` `373..388`) devem ser adicionados estritamente ao final do enumerador.
- **FluentValidation com Códigos Numéricos:** Todas as validações de DTOs de entrada devem ser isoladas em validadores que herdam de `AbstractValidator<T>` anexando `.WithErrorCode(((int)EnumErrosApi.<MEMBER>).ToString())` em cada regra. Os serviços devem construir o erro passando diretamente `new ResponseApiError(validationResult.Errors)`, cujo resolvedor `ResolveValidationErrorCode` aceita código numérico, nome exato do membro do enum ou aplica o fallback seguro `API_400_VALIDATION_ERROR` (`357`).
- **Pipeline HTTP Global (`GlobalExceptionMiddleware` e `ApiResponsePipelineExtensions`):** Todo serviço ASP.NET Core (`Auth/Startup.cs`, `Core/Startup.cs` e `Analytics/Startup.cs`) deve registrar `InvalidModelStateResponseFactory = ApiResponsePipelineExtensions.BuildInvalidModelStateResult` (`356`), `JwtBearerEvents = ApiResponsePipelineExtensions.CreateStandardizedJwtBearerEvents()` (`358` / `359`) e `app.UseGlobalExceptionMiddleware()` (`360`, mantendo `UseStandardizedApiExceptionHandler()` como alias compatível), garantindo envelopes uniformes mesmo fora dos controllers.
- **Isolamento de Escopo de `DbContext` e Serviços `Scoped` (Zero Estado Estático Mutável):** Serviços registrados com `AddScoped<T>()` que consomem contextos EF Core (`AuthOrigin`, `AuthReplica`, `CoreOrigin`, `CoreReplica`) — a exemplo de `SSoProviderAuth` — devem armazenar o `DbContext` e parâmetros lidos de ambiente estritamente em campos de instância `private readonly` (nunca `static`), com guarda `ArgumentNullException.ThrowIfNull(...)` no construtor. Essa prática impede condições de corrida (*race conditions*) e sobrescrita de contexto entre requisições concorrentes.

---

## 🔐 2. Segurança e Tratamento de Dados Sensíveis

- **Senhas do Usuário:** Nunca armazenar senhas em texto puro ou criptografia reversível. Utilizar exclusivamente o componente `CryptoPasswordService` com hashing **PBKDF2 / HMAC-SHA256**.
- **Chaves de Assinatura JWT:** O segredo de assinatura do JWT nunca deve estar exposto em código. Deve ser lido de variáveis de ambiente via `DotNetEnv.Env.GetString("JWT_SECRET")`.
- **Validação de Claims:** Métodos protegidos que exigem identificação do usuário devem extrair as informações diretamente do token JWT utilizando `JsonWebTokenService.GetClaimValue(authorization, "email")`.

---

## 💻 3. Padrões do Frontend (React / Vite / MUI)

- **Estrutura Modular por Componente e Camada `src/core/`:** Manter a separação de responsabilidades no padrão modular (`index.jsx`, `View.jsx`, `styles.js`, `api.js` e, quando houver lógica pura ou decomposição visual, `helpers.js`, subcomponentes por seção em `components/` e suítes `*.test.js` / `*.test.jsx`). Reutilizar a infraestrutura compartilhada em `src/core/` (`theme/` para temas duais Stitch + `globals.css`, `global/` para i18n bilíngue `pt-br`/`en-us`, `templates/` para `MetricSummaryGridTemplate`, `AnalyticsPanelTemplate` e `PaginationBarTemplate`, e `test-utils/` para `renderWithProviders` + `vitest.setup.js`).
- **Hooks Personalizados com Estabilidade Referencial e i18n Bilíngue:** Encapsular lógicas reutilizáveis em Hooks React garantindo referências estáveis quando repassadas a filhos memoizados (`useText` retornando `Object.freeze({ t: translateText })` para telas legadas/modais e `useLanguage` / `LanguageProvider` consumindo `src/core/global/content/index.json` com paridade 1:1 entre `pt-br` padrão e `en-us`, persistência em `localStorage` e sincronização de `document.documentElement.lang`).
- **Consistência de Estilo, Temas Dual Light/Dark e Contraste WCAG AA+:** Utilizar componentes da biblioteca MUI (`@mui/material`) e estilizá-los prioritariamente via `styled()` ou `sx` consumindo tokens de `src/core/theme/` (`lightTheme.js`, `darkTheme.js` com `palette.analytics` sobre `theme/theme.js` — **Ethos Clarity** Light e **Nocturnal Calm** Dark), mantendo sincronização do atributo `data-theme` em `document.documentElement` com `src/core/theme/globals.css` e `--app-background-default` em `index.css`, além da resolução centralizada de tokens no `Header` (`resolveHeaderThemeStyles` / `hexToRgba`) sem fundos claros fixos ou bordas hex opacas.
- **Performance e Isolamento de Renderização em Modais:** Evitar `backdropFilter: blur` em tela cheia nos backdrops de modais sobre superfícies *frosted* (preferir *scrim* translúcido rápido + `contain: 'layout paint style'` em `.MuiDialog-paper` + `disableScrollLock` + `transitionDuration` curto `{ enter: 120, exit: 90 }`), desmontar modais fechados antecipadamente (`if (!open) return null;`) com filhos condicionais (`{modalOpen && ...}` / `{editModalOpen && ...}`), isolar listas e grids de fundo com subcomponentes `*MainContent` em `React.memo` combinados a callbacks `useCallback`, cachear instâncias de `Intl.DateTimeFormat` em escopo de módulo e memoizar estruturas de lookup `O(1)` (`Set` / `Map`) e listas `MenuItem`.

---

## 🧪 4. Padrões de Testes Unitários e CI/CD

- **Padrão AAA (Arrange, Act, Assert):** Todo teste unitário deve estar estruturado em três blocos claramente demarcados:
  - `Arrange`: Preparação de dados de entrada e Mocks de dependências.
  - `Act`: Invocação do método sob teste.
  - `Assert`: Validação dos resultados e asserção dos retornos HTTP ou exceções.
- **Convenção de Nomenclatura dos Métodos de Teste:**
  `NomeDoMetodo_Cenario_ResultadoEsperado`  
  *Exemplo:* `PostCreateUserAsync_WithValidRequest_ReturnsCreated()`
- **Padrão Request Builder:** Para manter a clareza e reutilização na criação de payloads de teste (válidos e com bordas de erro), utilizar builders dedicados em `NievoEasyFin.Tests/Build/Request/` (ex: `PostUserGoalRequestBuilder`, `PostUserCategoryRequestBuilder`, `GetUserGoalRequestBuilder`).
- **Isolamento de Ambiente (`TestEnvironment.cs`):** Os testes unitários e de integração não devem depender da leitura de arquivos `.env` em disco. Variáveis de ambiente devem ser inicializadas de forma centralizada e idempotente em memória via `TestEnvironment.Setup()`.
- **Isolamento de Mocks HTTP (`WireMock`) e Concorrência:** Classes base de teste que compartilham instâncias de `WireMockServer` (`AuthenticatorServiceTestBase`, `UsersServiceTestBase`) devem invocar `Reset()` em `Dispose()` e serializar stubs com `WithBodyAsJson(...)` para evitar vazamento de estado entre testes; componentes *scoped* que encapsulam `DbContext` (como `SSoProviderAuth`) devem possuir testes dedicados de isolamento sequencial e concorrente (`Task.WhenAll`, ex: `SSoProviderAuthTest`).
- **Testes Híbridos e Portáteis no Frontend (`node --test` + Vitest 5 / RTL e `make web-test`):** O script `test` em `frontend/web/package.json` combina `node --test "src/**/*.test.js"` (com glob protegido por aspas contra expansão parcial em `/bin/sh`) e `vitest run` (`src/**/*.test.jsx` em ambiente `jsdom` com React Testing Library e wrapper `renderWithProviders` em `src/core/test-utils/`), oferecendo também execução separada via `test:unit` e `test:ui` com comportamento idêntico via `make web-test` e no CI.
- **Validação Automatizada em Pull Requests:** Todo PR disparado contra o repositório é automaticamente validado no GitHub Actions pelas pipelines `.github/workflows/backend-tests.yml` (restore, build e `dotnet test` em **`.NET 11.0.x`** — 482 testes), `.github/workflows/frontend-tests.yml` (`npm ci`, `npm run lint`, `npm test` — 87 testes — e `npm run build` em Node.js `24.x`), `.github/workflows/docker-build.yml` (validação de `40-env-config.sh`, build dos 8 targets via `docker/bake-action@v6`, `docker compose config`, `kong config parse` e `kubectl kustomize` + PyYAML nos 29 recursos Kubernetes) e `.github/workflows/gemini-pr-review.yml` (`Gemini PR Review` — revisão automatizada de código com IA focada em SOLID/DI, segurança, performance, boas práticas, tratamento de exceções e otimização de consultas), com permissões mínimas (`contents: read` nos checks de build/teste).
- **Governança Multi-IA (`Nievo-AI`):** O submódulo `Nievo-AI` (branch `develop` @ `192e77b`) centraliza 6 agentes especializados (`nievo-orchestrator`, `dotnet-admin`, `javascript-front-admin`, `devops-admin`, `documentation-admin` e `git-admin`), 56 skills sincronizadas em `.agents/skills/` (além da skill local `fluentassertions`) e 8 arquivos de diretrizes Multi-IA sincronizados (`AGENTS.md`, `CLAUDE.md`, `DEEPSEEK.md`, `GEMINI.md`, `.github/copilot-instructions.md`, `.cursor/rules/nievo-rules.mdc`, `.windsurf/rules/nievo-rules.md` e `.clinerules/nievo-rules.md`).

---

## 🗄️ 5. Convenções de Banco de Dados

- **Nomenclatura em Snake Case:** Tabelas e colunas no PostgreSQL devem utilizar estritamente `snake_case` (ex: `user_provider_sso`, `users_accepted_terms`, `bank_card_flag`, `parent_category`).
- **Organização por Schemas:**
  - `user_details`: Cadastro básico, perfil e status de usuários.
  - `journey`: Auditoria de termos de uso e provedores sociais (SSO).
  - `accounts`: Instituições bancárias, tipos, bandeiras, contas e cartões do usuário.
  - `goals`: Metas de economia, tetos de gastos e hierarquia de categorias orçamentárias.
  - `payment`: Transações financeiras, parcelas e fluxo de caixa.
- **Migrações Exclusivas:** Nenhuma alteração manual deve ser feita no banco de dados de desenvolvimento ou produção; todas as mudanças devem ser estritamente versionadas em scripts do **Alembic** com testes de downgrade/upgrade.