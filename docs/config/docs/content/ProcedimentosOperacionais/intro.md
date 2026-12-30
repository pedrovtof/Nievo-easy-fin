# Procedimentos Operacionais e Ambiente de Desenvolvimento

Esta seção fornece instruções detalhadas para preparar, configurar, executar e manter o ambiente local de desenvolvimento do **Nievo EasyFin**.

---

## 🛠️ 1. Requisitos Prévios do Sistema

Antes de iniciar, certifique-se de ter as seguintes ferramentas instaladas em seu ambiente (Linux / macOS / Windows Subsystem for Linux):

- **Docker Engine** (v24.0+), **Docker Buildx** e **Docker Compose** (v2.20+)
- **.NET 11 SDK** (`net11.0`, utilizado por todos os 5 projetos `.csproj` e pela pipeline de CI `11.0.x`)
- **Node.js** (`^20.19.0 || >=22.12.0`, requisito do Vite 7; pipeline de CI executa **v24.x**) e **NPM** (v10.x+)
- **Python 3.10+** e `venv` (para migrações Alembic locais; os runners containerizados utilizam `python:3.15-slim-trixie`)
- **`kubectl`** e **Minikube** / cluster Kubernetes (opcional, necessário para deploy via `infraestrutura/kubernets/`)
- **Make** (utilitário de automação de tarefas)

---

## ⚙️ 2. Configuração de Variáveis de Ambiente

O projeto disponibiliza modelos de variáveis de ambiente (`.env-example`). Para criar os arquivos `.env` em todos os módulos automaticamente:

```bash
make envs
```

Este comando executará a cópia dos modelos para os diretórios:
- `backend/.env` (a partir de `backend/env-example.txt` / `.env-example`)
- `frontend/web/.env` (a partir de `frontend/web/.env-example`, incluindo `VITE_BASE_AUTH_URL`, `VITE_BASE_CORE_URL`, `VITE_BASE_ANALYTICS_URL`, `VITE_TIMEOUT_API="10000"` e `VITE_USE_MOCK=false`)
- `infraestrutura/docker/.env` (utilizado pelo Docker Compose e também como base para o `Secret/nievo-env-secret` no Kubernetes; veja as regras estritas de formatação em [Deploy em Kubernetes (K8s)](deploy_kubernetes.md))

> **Injeção de Variáveis `VITE_*` em Runtime (Docker / Kubernetes):** Em containers `nievo-web` (`nginx:1.27-alpine`), o script `/docker-entrypoint.d/40-env-config.sh` gera `/usr/share/nginx/html/env-config.js` (`window.__ENV__`) na inicialização, consumido com prioridade pelo helper `frontend/web/src/config/env.js`. Assim, as URLs do Kong (`http://localhost:8000/{auth,core,analytics}` ou `http://api.nievo.br/{auth,core,analytics}`) podem ser alteradas sem reconstruir o bundle Vite.

---

## 🚀 3. Inicialização dos Serviços em Desenvolvimento

A execução da aplicação é simplificada por comandos declarativos no `makefile`:

### Etapa 1: Subir a Infraestrutura (Bancos, Gateway e Serviços Containerizados)
Inicia o PostgreSQL (master e replica), Redis `8.2`, Kong API Gateway `3.7` (DB-less) e os containers configurados em `infraestrutura/docker/docker-compose.yml` (os serviços legados ClickHouse e Zookeeper foram removidos):

```bash
make infra-up
```

### Etapa 2: Executar os Microsserviços Backend (`.NET 11`)
Em terminais separados (ou em segundo plano), execute os serviços em modo `dotnet watch` para recompilação automática durante edições de código:

- **Microsserviço de Autenticação (`NievoEasyFin.Auth`):**
  ```bash
  make dotnet-run-auth
  ```
- **Monólito Core (`NievoEasyFin.Core`):**
  ```bash
  make dotnet-run-core
  ```
- **Microsserviço de Analytics (`NievoEasyFin.Analytics` — HTTP `http://localhost:5204` / HTTPS `https://localhost:7282`):**
  ```bash
  make dotnet-run-analytics
  ```

### Etapa 3: Executar o Frontend Web (React / Vite)
Instala as dependências e inicia o servidor de desenvolvimento do Vite com HMR na porta `5173`:

```bash
make web-exec
```

### Etapa 4 (Opcional): Exposição Local no Kubernetes (Minikube / `makefile`)
Quando a stack estiver implantada via `infraestrutura/kubernets/` (veja **[Deploy em Kubernetes (K8s)](deploy_kubernetes.md)**), utilize os alvos de automação do `makefile`:

```bash
make k8s-tunnel        # Expõe Services LoadBalancer (nievo-web :8080 e kong-proxy :8000) via minikube tunnel
make k8s-forward-web   # Port-forward auto-reconectável para svc/nievo-web (:8080)
make k8s-forward-kong  # Port-forward auto-reconectável para svc/kong-proxy (:8000)
make k8s-forward-all   # Port-forward simultâneo para nievo-web (:8080) e kong-proxy (:8000)
```

---

## 🧪 4. Execução de Suíte de Testes e CI/CD

### Execução Local:

#### Backend (`.NET 11` — 482 testes)
Para rodar a suíte completa de testes unitários e de integração do backend (`482/482` testes passando, 0 warnings):

```bash
make dotnet-test
# ou diretamente via CLI .NET:
dotnet test backend/NievoEasyFin.Tests/test.csproj
```

#### Frontend Web (React / Vite / `node --test` + Vitest 5 / RTL — 87 testes)
Para rodar a suíte híbrida completa de testes automatizados do frontend (**14 arquivos / 87 testes** em `frontend/web/src/`: 12 arquivos `*.test.js` com 77 testes `node --test`, incluindo `src/config/env.test.js`, + 2 arquivos `*.test.jsx` com 10 testes Vitest 5 / React Testing Library / jsdom):

```bash
make web-test
# ou diretamente via NPM:
npm --prefix ./frontend/web test
# execução isolada por camada:
npm --prefix ./frontend/web run test:unit   # node --test "src/**/*.test.js"
npm --prefix ./frontend/web run test:ui     # vitest run (src/**/*.test.jsx)
```

Para replicar localmente todas as etapas de validação executadas pela pipeline de CI do frontend:

```bash
npm --prefix ./frontend/web ci
npm --prefix ./frontend/web run lint
make web-test
npm --prefix ./frontend/web run build
```

> **Portabilidade do script de teste (`frontend/web/package.json`):** O comando `"test": "node --test \"src/**/*.test.js\" && vitest run"` mantém o padrão glob entre aspas para impedir que shells POSIX (`/bin/sh`) façam expansão parcial em apenas 1 nível de subdiretório, garantindo descoberta recursiva idêntica em Linux, macOS e Windows antes de acionar os testes de renderização UI do Vitest configurados em `frontend/web/vite.config.js`.

### Integração Contínua (CI/CD no GitHub Actions):

#### Backend (`.github/workflows/backend-tests.yml` — Workflow `Backend Tests`)
- **Gatilhos, Segurança e Concorrência:** Acionada automaticamente em todo **Pull Request** (`pull_request`) e manualmente via **`workflow_dispatch`**, com `permissions: { contents: read }` e política `concurrency` (`cancel-in-progress: true`).
- Provisiona o runner `ubuntu-latest`, instala o **`.NET 11.0.x`**, restaura pacotes NuGet, compila a suíte e executa todos os 482 testes de `backend/NievoEasyFin.Tests/test.csproj` com nível de verbosidade normal.
- **Configuração de Ambiente dos Testes:** Os testes utilizam a classe auxiliar `NievoEasyFin.Tests/Mocks/Helpers/TestEnvironment.cs`, que injeta em memória todas as variáveis de ambiente necessárias (JWT Secret, conexões de banco de teste, etc.), eliminando a necessidade de arquivos físicos `.env` no ambiente de CI.

#### Docker & Infraestrutura (`.github/workflows/docker-build.yml` — Workflow `Docker Build & Infra Validation`)
- **Gatilhos, Segurança e Concorrência:** Acionada em todo **`pull_request`** e sob demanda via **`workflow_dispatch`**, com `permissions: { contents: read }` e `concurrency` (`cancel-in-progress: true`).
- **Job `docker-build` (`Build Docker Images (All Targets)`):**
  1. Valida a sintaxe (`sh -n`) e a saída JavaScript (`node --check`) do script `infraestrutura/docker/web/40-env-config.sh`.
  2. Configura Docker Buildx e executa `docker/bake-action@v6` com `files: docker-bake.hcl`, `targets: all`, `push: false`, validando o build de **todos os 8 targets** (`analytics`, `auth`, `core`, `web`, `alembic_core`, `alembic_core_downgrade`, `alembic_auth`, `alembic_auth_downgrade`) com escopos de cache GitHub Actions isolados por target.
- **Job `infra-validate` (`Validate Compose, Kong & Kubernetes`):**
  1. Valida `docker compose config --quiet` em diretório temporário usando `infraestrutura/docker/.env-example`.
  2. Valida `infraestrutura/docker/tools/kong/kong.yml` via `kong/kong-gateway:3.7` (`KONG_DATABASE=off`, `kong config parse /kong.yml`).
  3. Renderiza `infraestrutura/kubernets/` com `kubectl kustomize --load-restrictor=LoadRestrictionsNone` (usando `.env-example` temporário) e executa auditoria PyYAML sobre todos os **29 recursos Kubernetes**, garantindo presença de `nievo-env-secret` e `kong-declarative-config` e validando todas as referências `secretKeyRef`, `secretRef` e `configMap`.

#### Frontend (`.github/workflows/frontend-tests.yml` — Workflow `Frontend Tests`)
- **Gatilhos:** Acionada em todo **Pull Request** (`pull_request`, sem filtro `paths`, espelhando `.github/workflows/backend-tests.yml` para evitar *required checks* pendentes) e sob demanda via **`workflow_dispatch`**.
- **Segurança e Controle de Concorrência:** Executa com permissão mínima `permissions: { contents: read }` e política `concurrency` agrupada por `${{ github.workflow }}-${{ github.event.pull_request.number || github.ref }}` com `cancel-in-progress: true`, cancelando execuções obsoletas quando novos commits são enviados ao mesmo PR ou branch.
- **Ambiente e Etapas (Fail-Fast):** Provisiona o runner `ubuntu-latest` com `defaults.run.working-directory: frontend/web`, realiza `actions/checkout@v4`, configura **Node.js `24.x`** via `actions/setup-node@v4` com cache `npm` baseado em `frontend/web/package-lock.json` e executa sequencialmente:
  1. `npm ci` (instalação limpa e determinística a partir do lockfile)
  2. `npm run lint` (validação estática via ESLint)
  3. `npm test` (execução da suíte híbrida: `node --test "src/**/*.test.js" && vitest run`)
  4. `npm run build` (validação do bundle de produção via `vite build`)

#### Code Review Automatizado com IA (`.github/workflows/gemini-pr-review.yml` — Workflow `Gemini PR Review`)
- **Gatilho e Segurança:** Acionada em todo **`pull_request`** com `permissions: { contents: read, pull-requests: write }`.
- **Análise Automatizada (`sshnaidm/gemini-code-review-action@v2`):** Utiliza o modelo `gemini-2.5-flash` (via `secrets.GEMINI_API_KEY`) para publicar revisão técnica concisa em Português do Brasil cobrindo princípios SOLID, ciclo de vida e injeção de dependência, *security issues*, *performance optimizations*, *best practices*, tratamento de exceções e otimização de consultas com sugestões de código.

#### Fluxo de Decisão da Pipeline de CI do Frontend

```mermaid
flowchart TD
    start_ci(["Início: Evento no GitHub Actions (Frontend Tests)"]) --> check_trigger{"Tipo de gatilho do workflow?"}

    check_trigger -->|"pull_request"| compute_pr_group["Define grupo de concorrência com número do PR"]
    check_trigger -->|"workflow_dispatch (manual)"| compute_ref_group["Define grupo de concorrência com ref da branch"]

    compute_pr_group --> check_concurrency{"Já existe execução ativa no mesmo grupo?"}
    compute_ref_group --> check_concurrency

    check_concurrency -->|"Sim (cancel-in-progress: true)"| cancel_prev["Cancela execução anterior em andamento"]
    cancel_prev --> checkout_repo
    check_concurrency -->|"Não"| checkout_repo

    checkout_repo[["actions/checkout@v4 com permissions contents: read"]] --> setup_node[["actions/setup-node@v4 (Node 24.x + cache npm via package-lock.json)"]]
    setup_node --> run_install["Executa npm ci em frontend/web"]

    run_install --> check_install{"Instalação npm ci bem-sucedida?"}
    check_install -->|"Não"| fail_install(["Fim: Falha no CI — Erro em npm ci"])
    check_install -->|"Sim"| run_lint["Executa npm run lint (ESLint)"]

    run_lint --> check_lint{"Lint sem erros?"}
    check_lint -->|"Não"| fail_lint(["Fim: Falha no CI — Violação de Lint"])
    check_lint -->|"Sim"| run_test["Executa npm test (node --test + vitest run)"]

    run_test --> check_test{"Todos os testes unitários passaram?"}
    check_test -->|"Não"| fail_test(["Fim: Falha no CI — Falha na Suíte de Testes"])
    check_test -->|"Sim"| run_build["Executa npm run build (vite build)"]

    run_build --> check_build{"Build de produção gerado sem erros?"}
    check_build -->|"Não"| fail_build(["Fim: Falha no CI — Erro no Build Vite"])
    check_build -->|"Sim"| pass_ci(["Fim: Sucesso — Check Frontend Tests Aprovado"])
```

---

## 📚 5. Servidor Local da Documentação (MkDocs)

Para visualizar e testar esta documentação localmente via container Docker:

```bash
make docs-up
```

Acesse a documentação no seu navegador no endereço: `http://localhost:6030`. Para encerrar o container da documentação:

```bash
make docs-down
```