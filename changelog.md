# Changelog

All notable changes to this project will be documented in this file.

### Changelog

2026-12-30 - [CHG] - Update Nievo-AI submodule on develop to 192e77b, sync multi-AI directives, add devops/locust symlinks, and update gemini-pr-review workflow (#96)

Detalhes:

- Advance Nievo-AI submodule pointer on branch develop from 1084f6c to 192e77b (adding devops-admin agent, 25 modular DevOps skills, and per-endpoint Locust load-testing skill); add relative symlinks .agents/agents/devops-admin.md and 26 skill symlinks under .agents/skills/ (56 Nievo-AI skill symlinks total) while preserving .agents/skills/fluentassertions and all 15 multi-AI virtual links; synchronize all 8 multi-AI directive files (AGENTS.md, CLAUDE.md, DEEPSEEK.md, GEMINI.md, .github/copilot-instructions.md, .cursor/rules/nievo-rules.mdc, .windsurf/rules/nievo-rules.md, and .clinerules/nievo-rules.md) via generate_directives.py; align .github/workflows/gemini-pr-review.yml review prompt with security, performance, best-practices, and conciseness checks; update MkDocs documentation (ProcedimentosOperacionais/intro.md, BoasPraticas/intro.md, AtualizacoesHistorico/intro.md, and docs/config/docs/index.md) and bilingual README.MD (PT-BR and EN-US) - pedrovotf - 2026-12-30 - #96 - PENDING

2026-12-24 - [DOC] - Document Kubernetes deployment guide, Mermaid architecture diagrams, MkDocs pages, and bilingual README (#94)

Detalhes:

- Create docs/config/docs/content/ProcedimentosOperacionais/deploy_kubernetes.md providing a complete step-by-step Kubernetes deployment guide for namespace `nievo-easy-fin` (29 resources, `.env` formatting and DNS-1035 hostnames, building and loading all 8 Docker images, Option 1 Kustomize `--load-restrictor=LoadRestrictionsNone` and Option 2 manual `kubectl`, Alembic upgrade and suspended downgrade Jobs, NGINX Ingress `*.nievo.br`, `minikube tunnel`, `make k8s-forward-*`, health checks, troubleshooting, cleanup, CI/CD validation, and 2 Mermaid diagrams) and register it in docs/config/mkdocs.yml (23/23 valid nav paths) - pedrovotf - 2026-12-24 - #94 - PENDING
- Synchronize 14 existing MkDocs pages (ArquiteturaSistema/infraestrutura.md, ArquiteturaSistema/intro.md, ArquiteturaSistema/banco_de_dados.md, ProcedimentosOperacionais/docker_migracoes.md, ProcedimentosOperacionais/intro.md, ApiIntegracoes/intro.md, ApiIntegracoes/auth_endpoints.md, ApiIntegracoes/core_endpoints.md, ApiIntegracoes/analytics_endpoints.md, Frontend/intro.md, BoasPraticas/intro.md, FluxosNegocio/about.md, AtualizacoesHistorico/intro.md, and docs/config/docs/index.md) and bilingual README.MD (PT-BR and EN-US) with the .NET 11, Kong 3.7 DB-less, runtime web env, CI/CD, and Kubernetes deployment pattern; Postman audit confirmed zero backend HTTP contract changes in branch (no Postman upsert required, zero HTTP executions, zero non-LOCAL touches) - pedrovotf - 2026-12-24 - #94 - PENDING

2026-12-24 - [BUILD] - Add CI/CD Docker build and infra validation workflow, upgrade backend CI to .NET 11, and expand docker-bake targets (#94)

Detalhes:

- Create .github/workflows/docker-build.yml (`Docker Build & Infra Validation` on `pull_request` and `workflow_dispatch` with `permissions: contents: read` and `concurrency`) running `docker-build` (shell/Node syntax validation of infraestrutura/docker/web/40-env-config.sh and `docker/bake-action@v6` building all 8 `docker-bake.hcl` targets with isolated per-target GHA cache scopes and `push: false`) and `infra-validate` (`docker compose config --quiet`, `kong config parse` against Kong 3.7, and `kubectl kustomize --load-restrictor=LoadRestrictionsNone` + PyYAML integrity checks across all 29 Kubernetes resources and Secret/ConfigMap references) - pedrovotf - 2026-12-24 - #94 - PENDING
- Update .github/workflows/backend-tests.yml to upgrade `dotnet-version` from `'10.0.x'` to `'11.0.x'` and add `workflow_dispatch`, `permissions: contents: read`, and `concurrency`; expand docker-bake.hcl with `alembic_core_downgrade` and `alembic_auth_downgrade` targets plus `group "all"` covering all 8 Dockerfile runner targets while keeping `group "default"` backwards-compatible (verified locally: `docker buildx bake all --load` 8/8 images, `40-env-config.sh`, `docker compose config`, `kong config parse`, Kustomize 29 resources, `dotnet test` 482/482 with 0 warnings, `npm run lint` 0 errors, `npm test` 87/87, and `npm run build`) - pedrovotf - 2026-12-24 - #94 - PENDING

2026-12-24 - [CHG] - Optimize Alembic Docker images using python:3.15-slim-trixie and shared runtime base (#94)

Detalhes:

- Switch `builder_alembic_lib` and Alembic runner stages in Dockerfile from `python:3.15-trixie` to `python:3.15-slim-trixie`, install dependencies with `--no-cache-dir --no-compile`, strip `pip`, `setuptools`, `wheel`, `__pycache__`, and `.pyc`/`.pyo` files from `/opt/venv`, and introduce shared `runner_alembic_base` stage (`PYTHONDONTWRITEBYTECODE=1`, `PYTHONUNBUFFERED=1`) inherited by `runner_alembic_core_upgrade`, `runner_alembic_core_downgrade`, `runner_alembic_auth_upgrade`, and `runner_alembic_auth_downgrade` while preserving all target names and entrypoints; exclude `**/__pycache__` and `**/*.pyc` in .dockerignore - pedrovotf - 2026-12-24 - #94 - PENDING

2026-12-24 - [NEW] - Add Kubernetes NGINX Ingress for *.nievo.br local routing (#94)

Detalhes:

- Add `Ingress/nievo-ingress` (`networking.k8s.io/v1`, `ingressClassName: nginx`) to infraestrutura/kubernets/manifest.yaml mapping `app.nievo.br` (`nievo-web:8080`), `api.nievo.br` (`kong-proxy:8000`), `auth.nievo.br` (`nievo-auth:8080`), `core.nievo.br` (`nievo-core:8080`), and `analytics.nievo.br` (`nievo-analytics:8080`), keeping `kong-admin` internal only, along with local Minikube/hosts and optional `VITE_BASE_*_URL` usage comments - pedrovotf - 2026-12-24 - #94 - PENDING

2026-12-24 - [FIX] - Inject runtime VITE_* env vars into nievo-web Nginx container and default Docker env example to Kong (#94)

Detalhes:

- Add frontend runtime configuration helper in frontend/web/src/config/env.js (`getEnv` and `isMockEnabled` reading `window.__ENV__` before build-time `import.meta.env.VITE_*`), default frontend/web/public/env-config.js, `<script src="/env-config.js"></script>` in frontend/web/index.html, and unit tests in frontend/web/src/config/env.test.js; switch frontend/web/src/services/api.js, frontend/web/src/main.jsx, frontend/web/src/components/MockGuidePopup/index.jsx, and frontend/web/src/services/mockData.js to use the runtime helper - pedrovotf - 2026-12-24 - #94 - PENDING
- Add Nginx entrypoint script infraestrutura/docker/web/40-env-config.sh and copy it into `/docker-entrypoint.d/40-env-config.sh` in the `runner_web` stage of Dockerfile so `nievo-env-secret` and Compose `environment` values populate `/usr/share/nginx/html/env-config.js` at container startup; update `VITE_BASE_AUTH_URL`, `VITE_BASE_CORE_URL`, and `VITE_BASE_ANALYTICS_URL` defaults in infraestrutura/docker/.env-example to route through Kong (`http://localhost:8000/{auth,core,analytics}`) - pedrovotf - 2026-12-24 - #94 - PENDING

2026-12-24 - [NEW] - Add Kubernetes local exposure targets (k8s-tunnel, k8s-forward-web, k8s-forward-kong, and k8s-forward-all) (#94)

Detalhes:

- Add `k8s-tunnel` (`minikube tunnel`), auto-reconnecting `k8s-forward-web` (`svc/nievo-web 8080:8080`), `k8s-forward-kong` (`svc/kong-proxy 8000:8000`), and combined `k8s-forward-all` targets to makefile, and document `nievo-web` (`8080 -> containerPort 80`) and `kong-proxy` (`:8000`) local access commands in infraestrutura/kubernets/manifest.yaml - pedrovotf - 2026-12-24 - #94 - PENDING

2026-12-24 - [CHG] - Configure explicit Kong Gateway routes for all Auth, Core, and Analytics endpoints (#94)

Detalhes:

- Update infraestrutura/docker/tools/kong/kong.yml (`_format_version: "3.0"`) to route all 52 backend endpoints across 36 explicit routes under `auth-service` (`http://nievo-auth:8080`, 13 routes / 14 endpoints), `core-service` (`http://nievo-core:8080`, 20 routes / 35 endpoints), and `analytics-service` (`http://nievo-analytics:8080`, 3 routes / 3 endpoints, replacing legacy `data-service`); add service-level `request-transformer` plugins rewriting upstream URIs to `$(uri_captures[1])` with Kong 3.7-compliant case-insensitive regex paths (`~/(?i)api/...`, `strip_path: false`) and `OPTIONS` preflight support on every route; update global `cors` methods to include `PATCH` and `OPTIONS`; migrate global Redis `rate-limiting` from deprecated flat `redis_*` fields to the nested `config.redis.*` object (`host: redis-main`); remove unused Kong `jwt`, `consumers`, and `jwt_secrets` blocks since JWT validation is handled by the .NET services (verified with `kong config parse`: 0 errors, 0 warnings) - pedrovotf - 2026-12-24 - #94 - PENDING
- Add Kubernetes-compatible `tools_network` DNS aliases (`nievo-auth`, `nievo-core`, `nievo-analytics`, `redis-main`) in infraestrutura/docker/docker-compose.yml so Docker Compose and Kubernetes share the single infraestrutura/docker/tools/kong/kong.yml file - pedrovotf - 2026-12-24 - #94 - PENDING
- Replace the inline `kong-declarative-config` ConfigMap in infraestrutura/kubernets/manifest.yaml with a Kustomize `configMapGenerator` entry in infraestrutura/kubernets/kustomization.yaml importing `kong.yml=../docker/tools/kong/kong.yml`, remove the unused `KONG_JWT_SECRET` env var, and pin `KONG_NGINX_WORKER_PROCESSES: "1"` in the `kong` Deployment to prevent OOMKills under `1Gi` memory limits (validated live on Minikube v1.37.0: 3 services, 36 routes, Redis rate-limiting, CORS preflight `PATCH`, JWT `401`, and disallowed method `404`) - pedrovotf - 2026-12-24 - #94 - PENDING
- Add `local all all trust` rule to `pg_hba.conf` in infraestrutura/docker/postgres/node_a/pg_hba.conf and `ConfigMap/postgres-config` in infraestrutura/kubernets/manifest.yaml to permit local Unix-socket connections (`pg_isready` probes and local `psql`) and eliminate `FATAL: no pg_hba.conf entry for host "[local]"` errors - pedrovotf - 2026-12-24 - #94 - PENDING
- Fix frontend Auth `User` route paths from plural `/api/public/v1/Users/...` to singular `/api/public/v1/User/...` in frontend/web/src/pages/ForgotPassword/api.js (`password-reset` POST/PATCH) and frontend/web/src/pages/Register/api.js (`singup`, `singup-sso`) to match `NievoEasyFin.Auth.Controllers.Public.UserController` - pedrovotf - 2026-12-24 - #94 - PENDING

2026-12-23 - [NEW] - Create Kubernetes manifest from Docker stack (#94)

Detalhes:

- Create multi-document Kubernetes manifest in infraestrutura/kubernets/manifest.yaml mirroring infraestrutura/docker/ (namespace nievo-easy-fin, file-mount ConfigMaps postgres-config and kong-declarative-config, PostgreSQL primary/replica StatefulSets postgres-nodea and postgres-nodeb with PVCs and replica init script, Redis StatefulSet redis-main with PVC, Alembic upgrade Jobs and suspended downgrade Jobs, .NET 11 Deployments and ClusterIP Services for nievo-auth, nievo-core, and nievo-analytics, nievo-web Deployment with LoadBalancer Service on port 8080 -> 80, and DB-less Kong Gateway Deployment with kong-proxy LoadBalancer and internal kong-admin ClusterIP Services); centralize 100% of environment variables in the `.env`-backed Secret `nievo-env-secret` via infraestrutura/kubernets/kustomization.yaml (`secretGenerator`), infraestrutura/kubernets/.env-example (strict unquoted KEY=VALUE Kubernetes env-file format with CHANGE_ME placeholders), and infraestrutura/kubernets/.gitignore - pedrovotf - 2026-12-23 - #94 - PENDING

2026-12-22 - [BUILD] - Upgrade backend projects to .NET 11 and standardize multi-stage Docker single-deploy stack (#94)

Detalhes:

- Upgrade TargetFramework from net10.0 to net11.0 and update NuGet dependencies across backend/NievoEasyFin.Analytics/analytics.csproj, backend/NievoEasyFin.Application/application.csproj, backend/NievoEasyFin.Auth/auth.csproj, backend/NievoEasyFin.Core/core.csproj, and backend/NievoEasyFin.Tests/test.csproj (Microsoft.AspNetCore.* 11.0.1, Microsoft.EntityFrameworkCore* 11.0.1, Swashbuckle.AspNetCore 11.0.1, Npgsql* 11.0.0, Dapper 2.1.100, MailKit 5.2.0, NRedisStack 1.9.0, FluentAssertions 8.12.1, WireMock.Net 2.38.0, Moq.EntityFrameworkCore 11.0.0.2, Microsoft.NET.Test.Sdk 18.13.0, xunit.runner.visualstudio 4.0.2, coverlet.collector 10.1.1; remove redundant System.ComponentModel.Annotations 5.0.0); add missing `using MailKit;` in backend/NievoEasyFin.Application/Infrastructure/Auth/SmtpProvider.cs and keep generated .agents/skills/fluentassertions/.gitignore; remove root placeholder docker-compose.yml, add docker-bake.hcl (`analytics`, `auth`, `core`, `web`) and per-service makefile Docker build targets, and restructure infraestrutura/docker/docker-compose.yml and infraestrutura/docker/.env-example to run auth, core, analytics, and web alongside PostgreSQL/Redis/Kong while removing legacy ClickHouse and Zookeeper services - pedrovotf - 2026-12-22 - #94 - PENDING

2026-12-22 - [NEW] - Add frontend web multi-stage Docker build and compose service on port 8080 (#94)

Detalhes:

- Add builder_web (node:22-alpine, npm ci, npm run build) and runner_web (nginx:1.27-alpine exposing port 80) stages to Dockerfile; exclude **/dist in .dockerignore; register web target in docker-bake.hcl and docker-build-web in makefile; add NGINX_DEFAULT_PORT=80, WEB_DEFAULT_PORT=8080, and VITE_* defaults to infraestrutura/docker/.env-example; add web service (nievo-web:${NIEVO_VERSION}, environment VITE_*, port ${WEB_DEFAULT_PORT}:${NGINX_DEFAULT_PORT}) to infraestrutura/docker/docker-compose.yml - pedrovotf - 2026-12-22 - #94 - PENDING

2026-12-22 - [CHG] - Map backend/env-example.txt variables into analytics environment in docker-compose.yml (#94)

Detalhes:

- Populate services.analytics.environment in infraestrutura/docker/docker-compose.yml with all 40 environment variables from backend/env-example.txt using KEY: ${KEY} mapping format (Crypto, Google SSO, JWT, Redis, PostgreSQL, Python migrations, SMTP, mail templates, and terms/app metadata), preserving exact key names - pedrovotf - 2026-12-22 - #94 - PENDING

2026-12-22 - [FIX] - Fix Dockerfile per-service publish, container entrypoints, makefile GITHUB_SA tag, and add .dockerignore (#94)

Detalhes:

- Refactor Dockerfile to replace solution-level publish (which included NievoEasyFin.Tests and triggered FluentAssertions.targets MSB4086 without .git and NETSDK1194) with isolated per-service builder stages sharing builder_base (analytics.csproj, auth.csproj, core.csproj publishing to /App/out) and correct runner ENTRYPOINT assembly names (analytics.dll, auth.dll, core.dll); fix GITHUB_SA in makefile to use `:= $(shell git rev-parse HEAD)` instead of broken `echo"$(git rev-parse HEAD)"`; add .dockerignore excluding .git, bin/obj, node_modules, .env/.env.*, mcp_secrets.env, backend/venv, and backend/NievoEasyFin.Tests - pedrovotf - 2026-12-22 - #94 - PENDING

2026-12-22 - [FIX] - Fix SQLite double-to-decimal parsing precision in AnalyticsServiceTestBase for .NET 11 (#94)

Detalhes:

- Update SqliteDecimalTypeHandler.Parse in backend/NievoEasyFin.Tests/API/Analytics/Public/AnalyticsServiceTestBase.cs to parse SQLite REAL (double/float) values via G15/G7 invariant formatting before decimal.Parse, preventing .NET 11 exact binary64-to-decimal conversion artifacts (300.24999999999999289457264240M vs 300.25M) in GetPaymentSummaryBalanceAsyncTest (dotnet test: 482/482 passing, 0 warnings) - pedrovotf - 2026-12-22 - #94 - PENDING

2026-12-22 - [SEC] - Pin Microsoft.Bcl.Cryptography to 11.0.1 to resolve GHSA-jhxf-6qff-p2jg (#94)

Detalhes:

- Add direct PackageReference for Microsoft.Bcl.Cryptography 11.0.1 in backend/NievoEasyFin.Application/application.csproj to override the vulnerable transitive 10.0.2 dependency (GHSA-jhxf-6qff-p2jg / CVE-2026-128145) across NievoEasyFin.Application, NievoEasyFin.Auth, NievoEasyFin.Analytics, NievoEasyFin.Core, and NievoEasyFin.Tests, eliminating all 4 NU1903 restore/build warnings with dotnet restore and dotnet build passing with 0 warnings - pedrovotf - 2026-12-22 - #94 - PENDING

2026-12-21 - [CHG] - Update Nievo-AI submodule on develop to 1084f6c, sync multi-AI directives, and add dotnet skill symlinks (#92)

Detalhes:

- Advance Nievo-AI submodule pointer on branch develop from 880c5c6 to 1084f6c (fixing broken AI references, lean session start, single-template directives, decoupled .NET services without Controller/ControllerBase inheritance, and new dotnet-gen-context and dotnet-gen-startup skills); synchronize all 8 multi-AI directive files (AGENTS.md, CLAUDE.md, DEEPSEEK.md, GEMINI.md, .github/copilot-instructions.md, .cursor/rules/nievo-rules.mdc, .windsurf/rules/nievo-rules.md, and .clinerules/nievo-rules.md) to reflect lean AI/Default.md startup and root Design/ lookup; add relative skill symlinks .agents/skills/dotnet-gen-context and .agents/skills/dotnet-gen-startup pointing to ../../Nievo-AI/.agents/skills/ - pedrovotf - 2026-12-21 - #92 - PENDING

2026-12-21 - [DOC] - Document frontend Analytics Dashboard architecture, Mermaid diagrams, hybrid tests, and bilingual README (#92)

Detalhes:

- Create docs/config/docs/content/Frontend/dashboard_analitico.md documenting the root Dashboard (/) integration with NievoEasyFin.Analytics (summary-balance and summary-goals), Stitch dual themes (Ethos Clarity / Nocturnal Calm), bilingual i18n, 3 reusable templates, 7 modular sections, and 3 Mermaid diagrams (use case, sequence, and decision flow); register the new page in docs/config/mkdocs.yml (22/22 valid entries) and synchronize docs/config/docs/index.md, docs/config/docs/content/Frontend/intro.md, docs/config/docs/content/ArquiteturaSistema/intro.md, docs/config/docs/content/ProcedimentosOperacionais/intro.md, docs/config/docs/content/BoasPraticas/intro.md, and README.MD (PT-BR and EN-US), alongside read-only Postman LOCAL collection verification confirming summary-balance and summary-goals already synchronized (42/42 valid URLs) - pedrovotf - 2026-12-21 - #92 - PENDING

2026-12-21 - [NEW] - Integrate frontend Dashboard with NievoEasyFin.Analytics summary-balance and summary-goals endpoints, Stitch dual themes, and bilingual i18n (#92)

Detalhes:

- Replace legacy /dashboard mock in frontend/web root Dashboard (/) with real read-only integration against NievoEasyFin.Analytics via analyticsApi in src/services/api.js (VITE_BASE_ANALYTICS_URL="http://localhost:5204" in frontend/web/.env-example) consuming GET /api/public/v1/payment/summary-balance (balance/income/outcome KPIs, 7d/30d/90d/365d period presets with max 1-year window validation, paginated daily breakdown, and evolution chart) and GET /api/public/v1/payment/summary-goals (goal progress cards with OVER LIMIT indicator, category allocation donut chart, YYYY-MM monthly filters enforcing max 12 months and 2-year lookback, status/situation filters, and pagination) plus updated in-memory mock handlers in src/services/mockData.js; organize dual Stitch themes (Ethos Clarity Light and Nocturnal Calm Dark) under src/core/theme/ (globals.css, lightTheme.js, darkTheme.js, index.jsx) synchronized with ThemeContext.jsx and index.css; add reactive bilingual i18n (pt-br default and en-us, 107 keys with 1:1 parity via LanguageContext.jsx and src/core/global/content/index.json preserving useText() compatibility), 3 reusable templates in src/core/templates/ (AnalyticsPanelTemplate, MetricSummaryGridTemplate, PaginationBarTemplate), and 7 modular Dashboard sections in src/pages/Dashboard/components/ (DashboardHeaderBar, BalanceFiltersBar, BalanceKpiSection, BalanceEvolutionChart, CategoryAllocationChart, DailyBalanceSection, GoalsSummarySection) with helpers.js; configure hybrid test runner (node --test "src/**/*.test.js" && vitest run) with Vitest 5, React Testing Library, and jsdom in package.json/vite.config.js and add unit/UI tests in Dashboard.test.js, Dashboard.test.jsx, and Templates.test.jsx (83/83 passing: 73 Node unit/contract + 10 Vitest UI, 0 lint errors/warnings, vite build passing) - pedrovotf - 2026-12-21 - #92 - PENDING

2026-12-20 - [BUILD] - Update Nievo-AI submodule on develop to 880c5c6 and configure multi-AI directives and hub-and-spoke symlinks

Detalhes:

- Advance Nievo-AI submodule pointer on branch develop from fea5de1 to 880c5c6 (multi-AI and Claude compatibility restructure removing AI/GEMINI/, standardizing [[...]] placeholders, and updating setup skill and manifests); update .gitignore to ignore .mcp.json and .cursor/mcp.json, sync mcp_secrets_example.txt and .agents/plugins/nievo/mcp_config.example.json templates, update GEMINI.md and add CLAUDE.md, AGENTS.md, DEEPSEEK.md, .github/copilot-instructions.md, .cursor/rules/nievo-rules.mdc, .windsurf/rules/nievo-rules.md, and .clinerules/nievo-rules.md pointing to AI/ and Nievo-AI/manifest/, and create all 15 hub-and-spoke multi-AI symlinks (.gemini/, .claude/, .codex/, .opencode/, .roo/, .cline/, .github/, .cursor/, .windsurf/) plus local MCP links (.mcp.json, .cursor/mcp.json) - pedrovotf - 2026-12-20 - N/A - PENDING

2026-12-17 - [NEW] - Add GET /api/public/v1/payment/summary-goals endpoint in NievoEasyFin.Analytics, tests, docs, and Postman LOCAL sync (#92)

Detalhes:

- Implement GET /api/public/v1/payment/summary-goals in backend/NievoEasyFin.Analytics/Controllers/Public/v1/PaymentController.cs ([Authorize], JWT email claim, strict 6-parameter query allowlist for page, page_size, transaction_status_id, transaction_situation_id, start_period, and end_period rejecting unknown query parameters with HTTP 400) and add sample requests in backend/NievoEasyFin.Analytics/analytics.http; add PaymentSummaryGoalsTransactionView, AnalyticsCategoryGoalHierarchyView, GetPaymentSummaryGoalsRequest, GetPaymentSummaryGoalsValidatorAsync, GetPaymentSummaryGoalsResponse, PaymentSummaryGoalsDetailItemResponse, and PaymentSummaryGoalsCategoryItemResponse in backend/NievoEasyFin.Application/; extend AnalyticsTransactionModel (parameterized Dapper PostgreSQL query against CoreReplica grouping by TO_CHAR(pt.pay_date, 'YYYY-MM') with signed SUM(pt.amount), LEFT JOIN goals.goals gg ON gc.goal_id = gg.id AND gg.active = true, optional transaction_status_id/transaction_situation_id filters, default exclusion of CANCELADO and ESTORNADO, plus on-demand GetUserCategoryGoalHierarchyAsync) and IAnalyticsPaymentService / AnalyticsPaymentService (GetPaymentSummaryGoalsAsync enforcing max 12 grouped months and max 2-year lookback, in-memory subcategory goal resolution via ResolveActiveGoal using Dictionary and HashSet<int> cycle guard, and pagination over active goals); expose InternalsVisibleTo in backend/NievoEasyFin.Application/application.csproj and append EnumErrosApi region AnalyticsPaymentSummaryGoals (IDs 373-388, preserving IDs 0-372); add GetPaymentSummaryGoalsRequestBuilder and GetPaymentSummaryGoalsAsyncTest and update AnalyticsServiceTestBase, PaymentControllerPublicTest, ResponseEnvelopeAndPipelineTest, and AllEndpointsEnumCodeContractTest (32 new xUnit tests, 482/482 passing, 65 Analytics, 52 standardized endpoints); update 8 MkDocs documentation pages under docs/config/docs/ (ApiIntegracoes/analytics_endpoints.md with JSON/cURL examples and 4 Mermaid class/use-case/sequence/decision-flow diagrams, padrao_respostas_enum_id.md, ApiIntegracoes/intro.md, index.md, ArquiteturaSistema/intro.md, FluxosNegocio/about.md, BoasPraticas/intro.md, AtualizacoesHistorico/intro.md) and README.MD (PT-BR and EN-US); synchronize 22 new payment/summary-goals requests (1 success + 21 testes: 18 error_* and 3 stress_*, 42/42 audited non-empty URLs) in Postman workspace "Nievo easy fin" (Analytics collection, LOCAL environment only, creation-only) - pedrovotf - 2026-12-17 - #92 - PENDING

2026-12-17 - [CHG] - Change Analytics payment summary-balance granularity from monthly to daily (#92)

Detalhes:

- Update AnalyticsTransactionModel.GetPaymentSummaryBalanceByPeriodAsync parameterized Dapper query against CoreReplica to aggregate by TO_CHAR(t.pay_date, 'YYYY-MM-DD') in SELECT and GROUP BY while preserving ORDER BY Period DESC, CANCELADO/ESTORNADO exclusion, COUNT(*) OVER() AS Records, and LIMIT/OFFSET pagination over distinct daily periods; update GetPaymentSummaryBalanceResponse to format from_period and to_period as yyyy-MM-dd (CultureInfo.InvariantCulture) with YYYY-MM-DD keys in details; align XML and inline documentation across PaymentSummaryBalancePeriodView, PaymentSummaryBalanceDetailItemResponse, GetPaymentSummaryBalanceRequest, IAnalyticsPaymentService, AnalyticsPaymentService, and PaymentController; update AnalyticsServiceTestBase, expand GetPaymentSummaryBalanceAsyncTest to 20 [Fact] cases (10 BadRequest, 3 NotFound, 7 Success covering multiple transactions on the same day, distinct days in the same month ordered descending, cancelled/refunded-only periods, and pagination over distinct days), and align PaymentControllerPublicTest (6 [Fact] cases) to YYYY-MM-DD (450/450 tests passing, 33/33 Analytics); update 4 MkDocs pages (ApiIntegracoes/analytics_endpoints.md with YYYY-MM-DD JSON example and 4 Mermaid class/use-case/sequence/decision-flow diagrams, ArquiteturaSistema/intro.md, FluxosNegocio/about.md, AtualizacoesHistorico/intro.md), README.MD (PT-BR and EN-US), and synchronize 16 payment/summary-balance requests (including error_invalid_request_model_400 for code 356, 20/20 audited non-empty URLs) in Postman workspace "Nievo easy fin" (Analytics collection, LOCAL environment only, creation-only) - pedrovotf - 2026-12-17 - #92 - PENDING

2026-12-16 - [CHG] - Move Analytics payment summary-balance endpoint from private to public (#92)

Detalhes:

- Move backend/NievoEasyFin.Analytics/Controllers/Private/v1/PaymentController.cs to backend/NievoEasyFin.Analytics/Controllers/Public/v1/PaymentController.cs (namespace NievoEasyFin.Analytics.Controllers.Public, [Route("api/public/v1/payment")], [HttpGet("summary-balance")]) and update backend/NievoEasyFin.Analytics/analytics.http to /api/public/v1/payment/summary-balance; move and rename xUnit test suite from backend/NievoEasyFin.Tests/API/Analytics/Private/ (AnalyticsServiceTestBase.cs, GetPaymentSummaryBalanceAsyncTest.cs, PaymentControllerPrivateTest.cs) to backend/NievoEasyFin.Tests/API/Analytics/Public/ (AnalyticsServiceTestBase.cs, GetPaymentSummaryBalanceAsyncTest.cs, PaymentControllerPublicTest.cs asserting api/public/v1/payment) and update AllEndpointsEnumCodeContractTest.cs (448/448 tests passing); update 7 MkDocs pages (ApiIntegracoes/analytics_endpoints.md, padrao_respostas_enum_id.md, ApiIntegracoes/intro.md, index.md, ArquiteturaSistema/intro.md, FluxosNegocio/about.md, AtualizacoesHistorico/intro.md) and README.MD (PT-BR and EN-US) to reflect GET /api/public/v1/payment/summary-balance, Controllers/Public/v1/PaymentController.cs, and API/Analytics/Public/ - pedrovotf - 2026-12-16 - #92 - PENDING

2026-12-16 - [NEW] - Add GET /api/private/v1/payment/summary-balance endpoint in NievoEasyFin.Analytics, tests, docs, and Postman LOCAL sync (#92)

Detalhes:

- Implement GET /api/private/v1/payment/summary-balance in backend/NievoEasyFin.Analytics/Controllers/Private/v1/PaymentController.cs ([Authorize], JWT email claim, strict query filter allowlist for page, page_size, from_date, and to_date rejecting unknown query parameters with HTTP 400); wire strictly read-replica DI in backend/NievoEasyFin.Analytics/Startup.cs (AuthReplica and CoreReplica only, zero origin/write contexts) and add sample HTTP calls in backend/NievoEasyFin.Analytics/analytics.http; add AnalyticsUserModel (EF Core AsNoTracking active user validation), AnalyticsTransactionModel (parameterized Dapper PostgreSQL query grouping by TO_CHAR(t.pay_date, 'YYYY-MM'), excluding CANCELADO=5 and ESTORNADO=6, with LIMIT/OFFSET and COUNT(*) OVER()), PaymentSummaryBalancePeriodView, GetPaymentSummaryBalanceRequest (inheriting PaginationClaimRequestBase), GetPaymentSummaryBalanceValidatorAsync (flat FluentValidation enforcing max 1-year window), PaymentSummaryBalanceDetailItemResponse, GetPaymentSummaryBalanceResponse (list[dict] details, decimal totals computed in application), IAnalyticsPaymentService, and AnalyticsPaymentService; append EnumErrosApi region AnalyticsPaymentSummaryBalance (IDs 362-372, preserving IDs 0-361); add xUnit test suites (GetPaymentSummaryBalanceRequestBuilder, AnalyticsServiceTestBase, PaymentControllerPrivateTest, GetPaymentSummaryBalanceAsyncTest) and update ResponseEnvelopeAndPipelineTest and AllEndpointsEnumCodeContractTest (448/448 tests passing); update 8 MkDocs documentation pages (ApiIntegracoes/analytics_endpoints.md, padrao_respostas_enum_id.md, ApiIntegracoes/intro.md, index.md, ArquiteturaSistema/intro.md, FluxosNegocio/about.md, BoasPraticas/intro.md, AtualizacoesHistorico/intro.md) with Mermaid class, sequence, decision flow, use case, and architecture diagrams, update README.MD (PT-BR and EN-US: 51 endpoints, EnumErrosApi 0-372), and synchronize 15 new payment/summary-balance requests in Postman workspace "Nievo easy fin" (Analytics collection, LOCAL environment only, creation-only, 19/19 audited non-empty URLs) - pedrovotf - 2026-12-16 - #92 - PENDING

2026-12-15 - [BUILD] - Update Nievo-AI submodule on develop to fea5de1

Detalhes:

- Advance Nievo-AI submodule pointer on branch develop from 8883d83 to fea5de1 (Postman nested folders and URL audit, token-footprint optimization across all 29 skills and 5 custom agents, flat FluentValidation rules, and parameterized Dapper SQL enforcement for JOINs and complex AND/OR queries), verifying relative symlinks in AI, .agents/skills/, and .agents/agents/, .gitignore MCP guards, and GEMINI.md alignment - pedrovotf - 2026-12-15 - N/A - PENDING

2026-12-11 - [REFACTOR] - Register Analytics JsonWebTokenConfiguration as Singleton and make AnalyticsHealthCheckService.HealthCheckAsync async (#87)

Detalhes:

- Change JsonWebTokenConfiguration registration in backend/NievoEasyFin.Analytics/Startup.cs from AddTransient to AddSingleton; convert AnalyticsHealthCheckService.HealthCheckAsync() in backend/NievoEasyFin.Application/Services/Base/ to async Task<IActionResult> awaiting the standardized result (HTTP 200 contract and EnumErrosApi code 361 preserved); update HealthCheckControllerAnalyticsTest to assert ServiceLifetime.Singleton and log jwtConfigurationLifetime/jwtServiceLifetime (dotnet test - 423/423 passing); update docs/config/docs/content/ApiIntegracoes/analytics_endpoints.md (Mermaid class diagram and Startup DI table) and docs/config/docs/content/AtualizacoesHistorico/intro.md (Issue #87 DI description) - pedrovotf - 2026-12-11 - #87 - PENDING

2026-12-11 - [NEW] - Create NievoEasyFin.Analytics .NET 10 Web API project, health check endpoint, tests, docs, and Postman LOCAL sync (#87)

Detalhes:

- Create new .NET 10 Web API project backend/NievoEasyFin.Analytics/ (analytics.csproj, Program.cs, Startup.cs with GlobalExceptionMiddleware, standardized response pipeline, JWT Bearer auth, CORS, Swagger, and DI registration, Controllers/Admin/v1/HealthCheckController.cs exposing GET /api/admin/v1/HealthCheck, Properties/launchSettings.json on HTTP 5204 / HTTPS 7282, appsettings.json, appsettings.Development.json, and analytics.http), register it in backend/NievoEasyFin.slnx, and reference it in backend/NievoEasyFin.Tests/test.csproj; add GetAnalyticsHealthCheckResponse, IAnalyticsHealthCheckService, and AnalyticsHealthCheckService in NievoEasyFin.Application and append EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE (ID 361, preserving IDs 0-360); add make dotnet-run-analytics target in makefile and fix dotnet-run-core description comment; add HealthCheckControllerAnalyticsTest (5 xUnit tests) and update ResponseEnvelopeAndPipelineTest and AllEndpointsEnumCodeContractTest (423/423 tests passing); create docs/config/docs/content/ApiIntegracoes/analytics_endpoints.md (with Mermaid class and sequence diagrams), update docs/config/mkdocs.yml, 8 MkDocs pages (index.md, ArquiteturaSistema/intro.md, ApiIntegracoes/intro.md, ApiIntegracoes/padrao_respostas_enum_id.md, ProcedimentosOperacionais/intro.md, BoasPraticas/intro.md, AtualizacoesHistorico/intro.md, FluxosNegocio/about.md), and README.MD (PT-BR and EN-US), and synchronize GET /api/admin/v1/HealthCheck to Postman workspace "Nievo easy fin" (Analytics collection and LOCAL environment variables host_analytics, host_port_analytics, bearer_token_analytics, creation-only) - pedrovotf - 2026-12-11 - #87 - PENDING

2026-12-11 - [BUILD] - Add GitHub Actions CI workflow for frontend tests, portable test glob, and make web-test target (#89)

Detalhes:

- Create .github/workflows/frontend-tests.yml (Frontend Tests workflow triggered on pull_request and workflow_dispatch with read-only contents permissions, per-PR/ref concurrency cancel-in-progress, ubuntu-latest, Node.js 24.x with npm cache via frontend/web/package-lock.json, running npm ci, npm run lint, npm test, and npm run build inside frontend/web); update frontend/web/package.json test script to node --test "src/**/*.test.js" to avoid partial /bin/sh glob expansion and guarantee recursive discovery of all 10 test files (67 tests); implement make web-test target in makefile delegating to npm --prefix $(FRONTEND_PATH) test; update docs/config/docs/content/ProcedimentosOperacionais/intro.md (including Mermaid pipeline flowchart), docs/config/docs/content/BoasPraticas/intro.md, docs/config/docs/content/Frontend/intro.md (Section 10), docs/config/docs/index.md, docs/config/docs/content/AtualizacoesHistorico/intro.md, and README.MD (PT-BR and EN-US) - pedrovotf - 2026-12-11 - #89 - PENDING

2026-12-11 - [FIX] - Fix frontend Header dark-mode surface, EntityEditModal layout, and modal rendering performance (#82)

Detalhes:

- Create frontend/web/src/components/Header/helpers.js (hexToRgba and resolveHeaderThemeStyles) and refactor Header/styles.js and Header/View.jsx with elevation={0}, theme-aware frosted glass surface (rgba(35, 37, 39, 0.85) with blur(20px) in Dark Mode), WCAG 2.1 AA+ contrast tokens, GreetingTitle, GreetingSubtitle, StatusChip, NotificationIconButton, surface-matched NotificationBadge ring, and accessible aria-label/title attributes; synchronize document.documentElement data-theme in ThemeContext.jsx with --app-background-default (#1a1c1e dark / #f4f6f8 light) in index.css to eliminate white body bleed-through; refactor EntityEditModal and EntityDeleteModal (single centered EntitySwitcherTrack with role="note" removing EntitySwitcherPill center divider, fast translucent scrim removing fullscreen backdrop-filter blur, contain: layout paint style, disableScrollLock, MODAL_TRANSITION_DURATION { enter: 120, exit: 90 }, React.memo, and early unmount when closed); make useText() referentially stable via Object.freeze({ t: translateText }); isolate background list rendering with React.memo (*MainContent), conditional lazy modal mounting, useCallback, cached Intl.DateTimeFormat formatters, and memoized Set/Map lookups and MenuItem lists across Banks, Budget, Cards, Categories, and Transactions pages; add 6 unit/contract tests in Header/Header.test.js and update EntityEditModal.test.js and EntityDeleteModal.test.js (67/67 passing); update docs/config/docs/content/Frontend/intro.md (Sections 5-9 and Mermaid decision flow/sequence diagrams), docs/config/docs/content/BoasPraticas/intro.md (Section 3), docs/config/docs/index.md, and README.MD (PT-BR and EN-US) - pedrovotf - 2026-12-11 - #82 - PENDING

2026-12-10 - [FIX] - Make SSoProviderAuth DbContext instance-scoped and harden SSO tests (#63)

Detalhes:

- Change _AuthReplicaNodeDatabase in NievoEasyFin.Application/Infrastructure/Auth/SSoProviderAuth.cs from static AuthReplica? to instance-scoped private readonly AuthReplica with ArgumentNullException.ThrowIfNull guard and change GOOGLE_API_USER_INFO, GOOGLE_API_TOKEN_INFO, and GOOGLE_ID_CLIENT to instance-scoped readonly fields to eliminate race conditions in parallel test execution and production DbContext concurrency; add SSoProviderAuthTest (3 xUnit tests covering null guard, sequential isolation, and concurrent isolation under Task.WhenAll with 50 parallel checks); harden PostCreateUserSsoAsyncTest, PostLoginUserSsoAsyncTest, UsersServiceTestBase, and AuthenticatorServiceTestBase with WithBodyAsJson, consistent GOOGLE_ID_CLIENT usage, unexpected-failure diagnostics, and WireMockServer.Reset() on Dispose; update autenticacao_seguranca.md (Google SSO sequence diagram and SSoProviderAuth instance-isolation class diagram), auth_endpoints.md, ApiIntegracoes/intro.md, BoasPraticas/intro.md, and README.MD (English section synchronized with GlobalExceptionMiddleware) - pedrovotf - 2026-12-10 - #63 - PENDING

2026-12-10 - [NEW] - Implement GlobalExceptionMiddleware in Core and Auth APIs (#63)

Detalhes:

- Create GlobalExceptionMiddleware in NievoEasyFin.Application/Middlewares with structured ILogger diagnostics, RequestAborted cancellation handling, Response.HasStarted guard, and standardized HTTP 500 ResponseApiError output without leaking internal exception details; update EnumErrosApi.API_500_INTERNAL_SERVER_ERROR (ID 360) description to "Ops, our system could may be with problems, try again later."; add UseGlobalExceptionMiddleware extension and Response.Clear() guard in ApiResponsePipelineExtensions (preserving UseStandardizedApiExceptionHandler compatibility); register app.UseGlobalExceptionMiddleware() in both NievoEasyFin.Auth/Startup.cs and NievoEasyFin.Core/Startup.cs; add GlobalExceptionMiddlewareTest (7 xUnit test cases) and update ResponseEnvelopeAndPipelineTest; update padrao_respostas_enum_id.md (including Mermaid class, sequence, and decision flow diagrams) and README.MD - pedrovotf - 2026-12-10 - #63 - PENDING

2026-12-10 - [NEW] - Add EnumErrosApi numeric code array to all Auth and Core API responses (#70)

Detalhes:

- Add "code": [...] (List<int> of EnumErrosApi numeric IDs) to ResponseApiSucess and ResponseApiError (with FluentValidation error-code resolution and fallback 357), append EnumErrosApi members 326-360 preserving all 326 existing IDs (0-325), introduce ApiResponsePipelineExtensions registered in Auth and Core Startup.cs (400 InvalidModelState 356, 400 validation fallback 357, 401 JWT 358, 403 JWT 359, 500 unhandled exception 360), standardize all 40 FluentValidation validators with .WithErrorCode(...), all 6 application services, and all 9 controllers (49 endpoints including Auth and Core Admin HealthCheckControllers); add 4 new xUnit test suites (AllEndpointsEnumCodeContractTest, ResponseEnvelopeAndPipelineTest, HealthCheckControllerAuthTest, HealthCheckControllerCoreTest) and update 19 existing test files; add padrao_respostas_enum_id.md (with Mermaid class, sequence, and decision flow diagrams) and update README.MD, mkdocs.yml, and 10 MkDocs documentation pages - pedrovotf - 2026-12-10 - #70 - PENDING

2026-12-10 - [TEST] - Fix flaky SchedulerTypeEntityFaker ID generation and expand GetPaymentSchedulerAsyncTest (#83)

Detalhes:

- Replace f.Random.Int(1, 8) in SchedulerTypeEntityFaker with a thread-safe Interlocked.Increment sequential counter to eliminate intermittent primary key collisions in GetPaymentScheduler_WithValidRequest_ReturnsOkWithData; add WithPageSizeAboveLimit() (PageSize = 51) and XML summary documentation to GetPaymentSchedulerRequestBuilder; update GetPaymentScheduler_WithValidRequest_ReturnsOkWithData to seed two records via Generate(2) with AddRange and validate Id ordering, add GetPaymentScheduler_WhenPageSizeExceedsLimit_ReturnsBadRequest, and standardize LogTestResult output and XML summaries across all 5 tests in GetPaymentSchedulerAsyncTest - pedrovotf - 2026-12-10 - #83 - PENDING

2026-12-10 - [FIX] - Validate transaction card-bank ownership, fix single-account deletion cascade, and update tests and documentation (#83)

Detalhes:

- Enforce card-to-bank ownership validation in PaymentService POST and PATCH transactions using user_bank_card primary key lookup (GetUserBankCardByIdAndUserIdAsync) and append EnumErrosApi codes 323-325 (POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_FOR_THIS_BANK, PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANKCARD_NOT_FOUND, PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK); fix CoreUserService.DeleteUserBanks to deterministically inactivate a single user bank account via UserBankModel.InactivateUserBanksByIdAsync while preserving shared cards when another active account exists for the same catalog bank (HasActiveUserBankByUserAndBankAsync) and safely cancelling linked transactions via TransactionModel.CancelTransactionsByUserBankOrCardIdsAsync; add GetUserBankByIdAndUserIdAsync, AsNoTracking in GetUserBankCardByIdAndUserIdAsync, and single-bank filter in GetActiveUserBankCardIdsByUserAndBankIdsAsync; update and expand xUnit test suites in NievoEasyFin.Tests (PostPaymentTransactionAsyncTest, PatchPaymentTransactionAsyncTest, DeleteUserBanksAsyncTest, DeleteUserCardAsyncTest, PutUserCardAsyncTest, PaymentControllerPublicTest) and synchronize README.MD plus MkDocs documentation and diagrams - pedrovotf - 2026-12-10 - #83 - PENDING

2026-12-09 - [NEW] - Add delete endpoints and frontend removal flows for Core entities (#78)

Detalhes:

- Implement DELETE /api/public/v1/User/banks, DELETE /api/public/v1/User/bank-card, DELETE /api/public/v1/User/goal, DELETE /api/public/v1/User/category, and DELETE /api/public/v1/Payment in NievoEasyFin.Core/Application using JWT email claim with cascading soft inactivation, BFS recursive subcategory inactivation, Cancelado status cancellation via EnumTransactionStatus, updated_at updates, request/response contracts, FluentValidation validators, EnumErrosApi codes (286-322), EF Core model methods, and xUnit tests; create reusable EntityDeleteModal MVC component with impact details above CANCEL/CONFIRM actions and integrate trash-icon removal workflows across Banks, Cards, Budget, Categories, and Transactions pages, mockData, locales, lint rules, and frontend tests; update README, MkDocs documentation, Mermaid/DBML diagrams, and Postman LOCAL collection - pedrovotf - 2026-12-09 - #78 - PENDING

2026-12-08 - [FIX] - Refine entity enum validators, add DEFAULT scheduler sentinel, align xUnit tests, and update documentation (#58)

Detalhes:

- Add EnumSchedulerType.DEFAULT (0) sentinel and update PaymentService POST/PATCH handling to persist null SchedulerId when DEFAULT is supplied; fix nullable CardType cast in GetBankCardValidatorAsync, refine PatchPaymentTransactionValidatorAsync and PostPaymentTransactionValidatorAsync rules and EnumErrosApi descriptions, and add AsNoTracking in TransactionModel.GetPaymentTransactionByIdAndUserIdAsync; align 6 request builders, SchedulerTypeEntityFaker, and 9 xUnit test suites with typed entity enums plus 6 new/restored validation tests; update README.MD, 6 MkDocs documentation/diagram files (DBML, Mermaid class/sequence/use-case/decision-flow), and synchronize 7 Core endpoints in Postman LOCAL collection - pedrovotf - 2026-12-08 - #58 - PENDING

2026-12-08 - [NEW] - Create entity type enums and align requests, validators, models, services, and seed migrations (#58)

Detalhes:

- Add EnumBankCardFlag, EnumBankCardType, EnumBankType, EnumSchedulerType, EnumSsoProvider, EnumTransactionStatus, and EnumTransactionType in NievoEasyFin.Application/Interfaces/Enum; refactor Request DTOs, FluentValidation validators, BankCardModel, TransactionModel, BankService, CoreUserService, and PaymentService to use strongly typed entity enums instead of raw integer IDs; align Auth and Core Alembic seed migrations with explicit deterministic IDs matching enum values and add bank_card cleanup in constraints downgrade; remove obsolete frontend/desing/stict/DESIGN.md - pedrovotf - 2026-12-08 - #58 - PENDING

2026-12-07 - [NEW] - Add update endpoints and frontend edit flows for Core entities (#77)

Detalhes:

- Implement PUT /api/public/v1/User/banks, PUT /api/public/v1/User/bank-card, PATCH /api/public/v1/User/goal, PATCH /api/public/v1/User/category, and PATCH /api/public/v1/Payment in NievoEasyFin.Core/Application using JWT email claim without entity inactivation, with dedicated request/response contracts, FluentValidation validators, EnumErrosApi codes (205-285), EF Core ExecuteUpdateAsync model methods, and xUnit tests; create reusable EntityEditModal MVC component and integrate edit workflows across Banks, Cards, Budget, Categories, and Transactions pages, mockData, locales, theme, and frontend unit tests; update README, MkDocs documentation, Mermaid diagrams, and Postman LOCAL collection - pedrovotf - 2026-12-07 - #77 - PENDING

2026-12-05 - [REFACTOR] - Simplify boolean return in UserModel.UpdateUserConfigAsync (#72)

Detalhes:

- Simplify ternary boolean return expression and remove redundant semicolon in UserModel.UpdateUserConfigAsync (rowsAffected > 0) - pedrovotf - 2026-12-05 - #72 - PENDING

2026-12-05 - [FIX] - Fix typo in PATCHUSERASYNC_CORESERVICE_200_UPDATED success description (#72)

Detalhes:

- Fix typo in EnumErrosApi.PATCHUSERASYNC_CORESERVICE_200_UPDATED [Description] attribute from "Updated with sucess." to "Updated with success." - pedrovotf - 2026-12-05 - #72 - PENDING

2026-11-23 - [NEW] - Create reusable NotificationPopup component with 3500ms default timeout and integrate in Settings (#72)

Detalhes:

- Create reusable NotificationPopup component (index.jsx, View.jsx, styles.js, NotificationPopup.test.js) with DEFAULT_NOTIFICATION_TIMEOUT = 3500 ms (3.5s) and integrate it in Settings View, update Settings unit tests, and update README and MkDocs documentation - pedrovotf - 2026-11-23 - #72 - PENDING

2026-11-20 - [FIX] - Replace browser alert() on Settings save with top-screen Snackbar notification popup (#72)

Detalhes:

- Remove native browser alert() calls in Settings Controller and add a top-centered MUI Snackbar + Alert popup in Settings View to display API response feedback, update frontend unit tests, and update MkDocs documentation - pedrovotf - 2026-11-20 - #72 - PENDING

2026-11-20 - [NEW] - Add PATCH /api/public/v1/User endpoint and integrate user settings update in frontend Settings page (#72)

Detalhes:

- Implement PATCH /api/public/v1/User in UserController, CoreUserService, and UserModel with PatchUserRequest, PatchUserValidatorAsync, and Alembic migration 85784eaa0427_add_new_user_prop_for_budget_alert, integrate patchUser/updateSettings ({ full_name, phone, budget_alert }) in frontend Settings page and mockData.js, add backend and frontend unit/integration tests, and update README, MkDocs documentation, and Mermaid/DBML diagrams - pedrovotf - 2026-11-20 - #72 - PENDING

2026-11-20 - [FIX] - Tighten vertical spacing between Save Changes and Cancel buttons in Settings action card (#72)

Detalhes:

- Reduce SectionCard gap to 1 (8px) and remove extra mb: 1 margin between Save Changes and Cancel buttons in Settings View, update frontend unit tests, and update MkDocs documentation - pedrovotf - 2026-11-20 - #72 - PENDING

2026-11-20 - [FIX] - Stack Settings section cards and User Details fields vertically instead of side-by-side (#72)

Detalhes:

- Replace multi-column Grid layout in Settings View with a stacked vertical layout for both section cards (User Details, Security, Preferences, Actions) and profile fields (Full Name, Email Address, Phone Number), update frontend unit tests, and update MkDocs documentation - pedrovotf - 2026-11-20 - #72 - PENDING

2026-11-20 - [FIX] - Remove Default Currency selector from Settings and standardize currency display to Brazilian Real (BRL / R$) across frontend views (#72)

Detalhes:

- Remove Default Currency selector from Settings View, fix currency to BRL in Settings Controller and API service, replace USD ($) with Brazilian Real (R$) across Dashboard, Transactions, Budget, Categories, and MockGuidePopup views, update frontend unit tests, and update README and MkDocs documentation - pedrovotf - 2026-11-20 - #72 - PENDING

2026-11-18 - [FIX] - Remove ProfileHeroCard (Authenticated Account Holder banner) from frontend Settings page (#72)

Detalhes:

- Remove ProfileHeroCard banner ("Authenticated Account Holder") from Settings View, update Settings unit tests, and update MkDocs documentation - pedrovotf - 2026-11-18 - #72 - PENDING

2026-11-18 - [FIX] - Make Email Address field read-only and disabled in frontend Settings page (#72)

Detalhes:

- Disable and lock Email Address input in Settings View and guard handleProfileChange against email modifications in Settings Controller, update frontend unit tests, and update MkDocs documentation - pedrovotf - 2026-11-18 - #72 - PENDING

2026-11-18 - [FIX] - Remove duplicated user details and unset preference toggles from frontend Settings page (#72)

Detalhes:

- Remove duplicated Phone and User status fields and unset toggles (Two-Factor Authentication (2FA), Weekly Spending Digest, Unusual Activity Alerts) from Settings page View, Controller, and API service while keeping primary displays under The Silent Navigator design system, update frontend unit tests, and update README and MkDocs documentation - pedrovotf - 2026-11-18 - #72 - PENDING
2026-12-01 - [BUILD] - Update Nievo-AI submodule and configure new agents, skills, and project-scoped MCP (#74)

Detalhes:

- Update Nievo-AI submodule on branch develop to 8883d83, create relative symbolic links in .agents/skills/ for 13 new skills and in .agents/agents/ for 5 custom agents, scaffold project-scoped MCP plugin files (.agents/plugins/nievo/plugin.json, mcp_config.example.json, mcp_secrets_example.txt) with .gitignore protection for mcp_secrets.env and mcp_config.json, and align GEMINI.md directives - pedrovotf - 2026-12-01 - #74 - PENDING

2026-11-25 - [BUILD] - Update Nievo-AI submodule to develop and link new backend generation skills

Detalhes:

- Configure Nievo-AI submodule in .gitmodules to track develop, update pointer to 116260a, and create relative symbolic links in .agents/skills/ for dotnet-gen-controller, dotnet-gen-entity, dotnet-gen-service, dotnet-gen-test, and python-alembic-gen-entity - pedrovotf - 2026-11-25 - N/A - PENDING

2026-11-16 - [NEW] - Add GET /api/public/v1/User/details endpoint and integrate user details in frontend Header and Settings (#69)

Detalhes:

- Implement GET /api/public/v1/User/details in UserController, CoreUserService, and UserModel with GetUserDetailsRequest, GetUserDetailsResponse, GetUserDetailsValidatorAsync, and UserDetailsViews, integrate user profile details (name, email, phone, status) into frontend Header, Settings page, and mockData under The Silent Navigator design system, add backend and frontend unit/integration tests, and update MkDocs documentation and Mermaid diagrams - pedrovotf - 2026-11-16 - #69 - PENDING

2026-11-13 - [NEW] - Support decimal transaction amounts across Payment backend, database, and frontend Transactions page (#66)

Detalhes:

- Update transaction amount type from long/BIGINT to Decimal/DECIMAL in backend entities, views, models, DTOs, validator, and Alembic migration, adapt frontend Transactions page and mockData to enforce 2 decimal places on creation while preserving multi-decimal precision on display, update unit/integration tests, and update MkDocs documentation and diagrams - pedrovotf - 2026-11-13 - #66 - PENDING

2026-11-12 - [REFACTOR] - Remove obsolete TransactionIngress property from PostPaymentTransactionRequest (#65)

Detalhes:

- Remove unused TransactionIngress (income) boolean property from PostPaymentTransactionRequest in favor of TransactionSituation - pedrovotf - 2026-11-12 - #65 - PENDING

2026-11-12 - [TEST] - Add outflow amount negation rule, update payment validator thresholds, tests, and docs (#65)

Detalhes:

- Add EnumTransactionSituation and negate transaction amount on Saida in PaymentService.PostPaymentTransaction, adjust PostPaymentTransactionValidatorAsync minimum bounds, update and add unit/integration tests in PostPaymentTransactionAsyncTest, and update MkDocs documentation and Mermaid diagrams - pedrovotf - 2026-11-12 - #65 - 1da3629

2026-11-12 - [NEW] - Add transaction situation (Entrada/Saida) to Payment API, database, and frontend Transactions page (#65)

Detalhes:

- Add payment.transaction_situation table and fk_payment_transaction_situation migration, implement GET /api/public/v1/Payment/situation endpoint and integrate transaction_situation into POST/GET /api/public/v1/Payment, update frontend Transactions page and mockData under The Silent Navigator design system, add backend and frontend unit/integration tests, and update MkDocs documentation and diagrams - pedrovotf - 2026-11-12 - #65 - 642c103

2026-11-12 - [FIX] - Validate duplicate user bank card (card_id + user_id) in PostUserCard (#55)

Detalhes:

- Add pre-creation uniqueness check via GetUserBankCardByCardIdAndUserId in CoreUserService.PostUserCard to prevent idx_unic_user_bank_card constraint exception, add POSTUSERCARDASYNC_CORESERVICE_400_USER_CARD_ALREADY_EXISTS in EnumErrosApi, expand unit and integration tests in PostUserCardAsyncTest and UserServiceDirectTest, and update MkDocs documentation and diagrams - pedrovotf - 2026-11-12 - #55 - PENDING

2026-11-11 - [CHG] - Split frontend API clients into VITE_BASE_AUTH_URL and VITE_BASE_CORE_URL

Detalhes:

- Configure separate Axios instances (authApi on port 5090 and coreApi on port 5203) in frontend/web/src/services/api.js and update .env-example and module API services - pedrovotf - 2026-11-11 - N/A - PENDING

2026-11-11 - [NEW] - Integrate Core API endpoints into web frontend and add Sidebar modules

Detalhes:

- Create Banks, Cards, and Categories pages, update Transactions and Budget pages to consume Core v1 REST endpoints, expand Sidebar navigation, and implement 100% in-memory Core API interceptors in mockData.js - pedrovotf - 2026-11-11 - N/A - 42d9786

2026-11-11 - [BUILD] - Add Nievo-AI submodule and configure agent skills

Detalhes:

- Integrate Nievo-Skills repository as a submodule under Nievo-AI, configure GEMINI.md directives, and link AI rules and agent skills - pedrovotf - 2026-11-11 - N/A - PENDING
