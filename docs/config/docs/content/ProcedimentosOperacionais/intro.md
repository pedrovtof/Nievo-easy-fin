# Procedimentos Operacionais e Ambiente de Desenvolvimento

Esta seção fornece instruções detalhadas para preparar, configurar, executar e manter o ambiente local de desenvolvimento do **Nievo EasyFin**.

---

## 🛠️ 1. Requisitos Prévios do Sistema

Antes de iniciar, certifique-se de ter as seguintes ferramentas instaladas em seu ambiente (Linux / macOS / Windows Subsystem for Linux):

- **Docker Engine** (v24.0+) e **Docker Compose** (v2.20+)
- **.NET 10 SDK** (ou .NET 8 SDK mínimo)
- **Node.js** (`^20.19.0 || >=22.12.0`, requisito do Vite 7; pipeline de CI executa **v24.x**) e **NPM** (v10.x+)
- **Python 3.10+** e `venv` (para os serviços de dados e migrações Alembic)
- **Make** (utilitário de automação de tarefas)

---

## ⚙️ 2. Configuração de Variáveis de Ambiente

O projeto disponibiliza modelos de variáveis de ambiente (`.env-example`). Para criar os arquivos `.env` em todos os módulos automaticamente:

```bash
make envs
```

Este comando executará a cópia dos modelos para os diretórios:
- `backend/.env`
- `frontend/web/.env`
- `infraestrutura/docker/.env`

---

## 🚀 3. Inicialização dos Serviços em Desenvolvimento

A execução da aplicação é simplificada por comandos declarativos no `makefile`:

### Etapa 1: Subir a Infraestrutura (Bancos + Gateway)
Inicia o PostgreSQL (master e replica), ClickHouse (2 nós + Zookeeper), Redis e o Kong API Gateway:

```bash
make infra-up
```

### Etapa 2: Executar os Microsserviços Backend (.NET)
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

---

## 🧪 4. Execução de Suíte de Testes e CI/CD

### Execução Local:

#### Backend (.NET 10)
Para rodar a suíte completa de testes unitários e de integração do backend:

```bash
make dotnet-test
# ou diretamente via CLI .NET:
dotnet test backend/NievoEasyFin.Tests/test.csproj
```

#### Frontend Web (React / Vite / `node --test`)
Para rodar a suíte completa de testes automatizados do frontend (10 arquivos / 67 testes em `frontend/web/src/`):

```bash
make web-test
# ou diretamente via NPM:
npm --prefix ./frontend/web test
```

Para replicar localmente todas as etapas de validação executadas pela pipeline de CI do frontend:

```bash
npm --prefix ./frontend/web ci
npm --prefix ./frontend/web run lint
make web-test
npm --prefix ./frontend/web run build
```

> **Portabilidade do script de teste (`frontend/web/package.json`):** O comando `"test": "node --test \"src/**/*.test.js\""` mantém o padrão glob entre aspas para impedir que shells POSIX (`/bin/sh`) façam expansão parcial em apenas 1 nível de subdiretório, garantindo que o próprio test runner nativo do Node.js descubra recursivamente todas as suítes `*.test.js` em Linux, macOS e Windows.

### Integração Contínua (CI/CD no GitHub Actions):

#### Backend (`.github/workflows/backend-tests.yml`)
- Acionada automaticamente em todo **Pull Request** (`pull_request`).
- Provisiona o runner `ubuntu-latest`, instala o `.NET 10.0.x`, restaura pacotes NuGet, compila a suíte e executa todos os testes de `backend/NievoEasyFin.Tests/test.csproj` com nível de verbosidade normal.
- **Configuração de Ambiente dos Testes:** Os testes utilizam a classe auxiliar `NievoEasyFin.Tests/Mocks/Helpers/TestEnvironment.cs`, que injeta em memória todas as variáveis de ambiente necessárias (JWT Secret, conexões de banco de teste, etc.), eliminando a necessidade de arquivos físicos `.env` no ambiente de CI.

#### Frontend (`.github/workflows/frontend-tests.yml` — Workflow `Frontend Tests`)
- **Gatilhos:** Acionada em todo **Pull Request** (`pull_request`, sem filtro `paths`, espelhando `.github/workflows/backend-tests.yml` para evitar *required checks* pendentes) e sob demanda via **`workflow_dispatch`**.
- **Segurança e Controle de Concorrência:** Executa com permissão mínima `permissions: { contents: read }` e política `concurrency` agrupada por `${{ github.workflow }}-${{ github.event.pull_request.number || github.ref }}` com `cancel-in-progress: true`, cancelando execuções obsoletas quando novos commits são enviados ao mesmo PR ou branch.
- **Ambiente e Etapas (Fail-Fast):** Provisiona o runner `ubuntu-latest` com `defaults.run.working-directory: frontend/web`, realiza `actions/checkout@v4`, configura **Node.js `24.x`** via `actions/setup-node@v4` com cache `npm` baseado em `frontend/web/package-lock.json` e executa sequencialmente:
  1. `npm ci` (instalação limpa e determinística a partir do lockfile)
  2. `npm run lint` (validação estática via ESLint)
  3. `npm test` (execução recursiva dos testes nativos via `node --test "src/**/*.test.js"`)
  4. `npm run build` (validação do bundle de produção via `vite build`)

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
    check_lint -->|"Sim"| run_test["Executa npm test (node --test com glob protegido)"]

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