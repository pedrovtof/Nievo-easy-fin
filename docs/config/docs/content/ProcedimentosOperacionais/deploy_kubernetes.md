# Deploy em Kubernetes (K8s)

Este guia descreve o procedimento completo e passo a passo para empacotar, configurar, implantar, validar e operar toda a stack do **Nievo EasyFin** em um cluster **Kubernetes** utilizando os manifestos oficiais em `infraestrutura/kubernets/`.

A topologia Kubernetes espelha integralmente a infraestrutura de containers de `infraestrutura/docker/` (`docker-compose.yml`, `.env-example`, `postgres/` e `tools/kong/kong.yml`), reutilizando **o mesmo arquivo declarativo `kong.yml`** em modo DB-less e **injeção em runtime de variáveis `VITE_*`** no frontend Nginx.

---

## 🏗️ 1. Visão Geral da Arquitetura no Kubernetes

Todos os componentes são provisionados no namespace dedicado **`nievo-easy-fin`** (`29` recursos renderizados pelo Kustomize):

- **Camada de Entrada e Roteamento:** `Ingress/nievo-ingress` (`ingressClassName: nginx` para `*.nievo.br`), `Service/nievo-web` (`LoadBalancer :8080 -> 80`), `Service/kong-proxy` (`LoadBalancer :8000 / :8443`) e `Service/kong-admin` (`ClusterIP :8001 / :8444 / :8002 / :8445`, mantido estritamente interno).
- **Aplicação Web e API Gateway:** `Deployment/nievo-web` (`nginx:1.27-alpine` servindo o bundle React/Vite com script `40-env-config.sh`) e `Deployment/kong` (`kong/kong-gateway:3.7` em modo DB-less com `ConfigMap/kong-declarative-config` cobrindo **36 rotas explícitas / 52 endpoints**).
- **Microsserviços Backend (`.NET 11`):** `Deployment/nievo-auth`, `Deployment/nievo-core` e `Deployment/nievo-analytics` (`ClusterIP :8080`), cada um com `initContainer` (`busybox:1.36`) aguardando `postgres-nodea:5432` e `redis-main:6379`.
- **Migrações de Banco (Alembic / Python 3.15):** Jobs automáticos `alembic-auth-upgrade` e `alembic-core-upgrade` (`backoffLimit: 3`) e Jobs de rollback suspensos por padrão `alembic-auth-downgrade` e `alembic-core-downgrade` (`spec.suspend: true`).
- **Camada Stateful de Dados:** `StatefulSet/postgres-nodea` (Primário, PVC `5Gi`), `StatefulSet/postgres-nodeb` (Réplica Streaming, PVC `5Gi`) e `StatefulSet/redis-main` (`redis:8.2-m01-bookworm`, PVC `2Gi`).
- **Configuração e Segredos:** `Secret/nievo-env-secret` (gerado a partir de `infraestrutura/docker/.env`), `ConfigMap/kong-declarative-config` (gerado a partir de `infraestrutura/docker/tools/kong/kong.yml`) e `ConfigMap/postgres-config` (`postgresql.conf`, `pg_hba.conf` e `01-init.sh`).

### Diagrama de Topologia do Cluster (`namespace: nievo-easy-fin`)

```mermaid
flowchart TD
    Client(["Cliente / Navegador"])

    subgraph Access["Entrada no Cluster (Ingress e LoadBalancers)"]
        Ingress["Ingress: nievo-ingress (nginx - *.nievo.br)"]
        SvcWeb["Service: nievo-web (LoadBalancer :8080 -> :80)"]
        SvcKongProxy["Service: kong-proxy (LoadBalancer :8000 / :8443)"]
        SvcKongAdmin["Service: kong-admin (ClusterIP :8001 / :8002 - Interno)"]
    end

    subgraph AppLayer["Aplicacao Web e Gateway (Deployments)"]
        PodWeb["Deployment: nievo-web (nginx:1.27-alpine + 40-env-config.sh)"]
        PodKong["Deployment: kong (kong-gateway:3.7 DB-less)"]
    end

    subgraph BackendLayer["Microsservicos .NET 11 (Deployments + ClusterIP :8080)"]
        PodAuth["Deployment/Service: nievo-auth (:8080)"]
        PodCore["Deployment/Service: nievo-core (:8080)"]
        PodAnalytics["Deployment/Service: nievo-analytics (:8080)"]
    end

    subgraph MigrationLayer["Jobs Alembic (Python 3.15)"]
        JobAuthUp["Job: alembic-auth-upgrade (automatico)"]
        JobCoreUp["Job: alembic-core-upgrade (automatico)"]
        JobDown["Jobs: alembic-auth/core-downgrade (suspend: true)"]
    end

    subgraph DataLayer["Camada Stateful (StatefulSets + PVCs)"]
        PgPrimary[("StatefulSet: postgres-nodea (:5432 - PVC 5Gi)")]
        PgReplica[("StatefulSet: postgres-nodeb (:5432 / :5433 - PVC 5Gi)")]
        RedisMain[("StatefulSet: redis-main (Redis 8.2 :6379 - PVC 2Gi)")]
    end

    subgraph ConfigLayer["Configuracao e Segredos"]
        EnvSecret["Secret: nievo-env-secret"]
        KongCM["ConfigMap: kong-declarative-config (kong.yml)"]
        PgCM["ConfigMap: postgres-config"]
    end

    Client -->|"app.nievo.br / api.nievo.br"| Ingress
    Client -->|"minikube tunnel / port-forward"| SvcWeb
    Client -->|"minikube tunnel / port-forward"| SvcKongProxy

    Ingress -->|"app.nievo.br"| SvcWeb
    Ingress -->|"api.nievo.br"| SvcKongProxy
    Ingress -->|"auth / core / analytics.nievo.br"| BackendLayer

    SvcWeb --> PodWeb
    SvcKongProxy --> PodKong
    SvcKongAdmin -.->|"Somente acesso interno"| PodKong

    PodKong -->|"/auth/api/..."| PodAuth
    PodKong -->|"/core/api/..."| PodCore
    PodKong -->|"/analytics/api/..."| PodAnalytics
    PodKong -->|"Rate Limiting (Redis DB 1)"| RedisMain

    PodAuth -->|"Escrita"| PgPrimary
    PodAuth -->|"Leitura"| PgReplica
    PodAuth -->|"Cache / PINs"| RedisMain

    PodCore -->|"Escrita"| PgPrimary
    PodCore -->|"Leitura"| PgReplica
    PodCore -->|"Cache"| RedisMain

    PodAnalytics -->|"Somente Replica (AuthReplica / CoreReplica)"| PgReplica

    JobAuthUp -->|"alembic upgrade head"| PgPrimary
    JobCoreUp -->|"alembic upgrade head"| PgPrimary
    JobDown -.->|"Rollback manual (alembic downgrade -1)"| PgPrimary

    PgPrimary -.->|"Streaming Replication"| PgReplica

    EnvSecret -.->|"envFrom / secretKeyRef"| BackendLayer
    EnvSecret -.->|"VITE_* em runtime"| PodWeb
    EnvSecret -.->|"envFrom"| MigrationLayer
    KongCM -.->|"Mount /usr/local/kong/declarative/kong.yml"| PodKong
    PgCM -.->|"postgresql.conf / pg_hba.conf / 01-init.sh"| PgPrimary
    PgCM -.->|"pg_hba.conf / 01-init.sh"| PgReplica
```

### Inventário Completo dos 29 Recursos Renderizados

| Recurso (`Kind/Name`) | Imagem / Origem | Portas / Armazenamento | Observações Operacionais |
| :--- | :--- | :--- | :--- |
| `Namespace/nievo-easy-fin` | `manifest.yaml` | — | Isola todos os objetos da stack (`app.kubernetes.io/part-of: nievo-easy-fin`). |
| `Secret/nievo-env-secret` | `kustomization.yaml` (`../docker/.env`) | — | Gerado sem sufixo de hash (`disableNameSuffixHash: true`); concentra variáveis de banco, Redis, JWT, SMTP, Kong e `VITE_*`. |
| `ConfigMap/kong-declarative-config` | `kustomization.yaml` (`../docker/tools/kong/kong.yml`) | — | Montado em `/usr/local/kong/declarative/kong.yml` (somente leitura) no Pod `kong`. |
| `ConfigMap/postgres-config` | `manifest.yaml` | — | Contém `postgresql.conf`, `pg_hba.conf` (`local all all trust`) e `01-init.sh` (bootstrap `pg_basebackup`). |
| `StatefulSet/postgres-nodea` + `Service` (`ClusterIP` + `Headless`) | `postgres:16.9-bullseye` | `:5432` / PVC `5Gi` (`ReadWriteOnce`) | Nó primário PostgreSQL; probes `pg_isready -U postgres`; requests `250m`/`256Mi`, limits `1`/`1Gi`. |
| `StatefulSet/postgres-nodeb` + `Service` (`ClusterIP` + `Headless`) | `postgres:16.9-bullseye` | `:5432` e `:5433 -> 5432` / PVC `5Gi` | Réplica de leitura configurada automaticamente via `01-init.sh` a partir de `postgres-nodea`. |
| `StatefulSet/redis-main` + `Service` (`ClusterIP` + `Headless`) | `redis:8.2-m01-bookworm` | `:6379` / PVC `2Gi` (`ReadWriteOnce`) | Cache de aplicação e contadores de Rate Limiting do Kong (DB 1); probes `redis-cli ping`. |
| `Job/alembic-auth-upgrade` | `runner-alembic-auth-upgrade:latest` | — | Executa `alembic upgrade head` no banco `signup` após `initContainer` (`busybox:1.36`) confirmar `postgres-nodea:5432`. |
| `Job/alembic-core-upgrade` | `runner-alembic-core-upgrade:latest` | — | Executa `alembic upgrade head` no banco `core` após `initContainer` confirmar `postgres-nodea:5432`. |
| `Job/alembic-auth-downgrade` | `runner-alembic-auth-downgrade:latest` | — | Criado com `spec.suspend: true`; executa `alembic downgrade -1` apenas sob disparo manual. |
| `Job/alembic-core-downgrade` | `runner-alembic-core-downgrade:latest` | — | Criado com `spec.suspend: true`; executa `alembic downgrade -1` apenas sob disparo manual. |
| `Deployment/nievo-auth` + `Service/nievo-auth` | `nievo-auth:latest` (`.NET 11`) | `ClusterIP :8080` | Aguarda `postgres-nodea:5432` e `redis-main:6379`; probes `tcpSocket :8080`; requests `100m`/`256Mi`, limits `500m`/`512Mi`. |
| `Deployment/nievo-core` + `Service/nievo-core` | `nievo-core:latest` (`.NET 11`) | `ClusterIP :8080` | Aguarda `postgres-nodea:5432` e `redis-main:6379`; probes `tcpSocket :8080`; requests `100m`/`256Mi`, limits `500m`/`512Mi`. |
| `Deployment/nievo-analytics` + `Service/nievo-analytics` | `nievo-analytics:latest` (`.NET 11`) | `ClusterIP :8080` | Arquitetura somente-réplica (`AuthReplica` / `CoreReplica`); probes `tcpSocket :8080`. |
| `Deployment/nievo-web` + `Service/nievo-web` | `nievo-web:latest` (`nginx:1.27-alpine`) | `LoadBalancer :8080 -> :80` | Gera `/usr/share/nginx/html/env-config.js` no startup; probes `httpGet / :80`; requests `50m`/`64Mi`, limits `250m`/`256Mi`. |
| `Deployment/kong` + `Service/kong-proxy` + `Service/kong-admin` | `kong/kong-gateway:3.7` | `LoadBalancer :8000/:8443` + `ClusterIP :8001/:8444/:8002/:8445` | `KONG_DATABASE: "off"`, `KONG_NGINX_WORKER_PROCESSES: "1"`; probes `kong health`; requests `250m`/`512Mi`, limits `1`/`1Gi`. |
| `Ingress/nievo-ingress` | `ingressClassName: nginx` | Porta `80` (`*.nievo.br`) | Roteia `app`, `api`, `auth`, `core` e `analytics.nievo.br`; mantém `kong-admin` não exposto. |

---

## 🛠️ 2. Pré-requisitos e Preparação do Cluster

### Ferramentas Necessárias

- **Docker Engine** (v24.0+) com **Docker Buildx** (para `docker buildx bake`)
- **`kubectl`** (v1.28+ com suporte embutido a `kubectl kustomize`)
- **`make`** (para atalhos de túnel e port-forward local)
- **Cluster Kubernetes** com `StorageClass` padrão (para os PVCs de `5Gi` + `5Gi` + `2Gi`) e controlador **NGINX Ingress** (opcional, necessário apenas se utilizar os domínios `*.nievo.br`).

### Planejamento Mínimo de Recursos (Cluster Local)

A soma de *requests* dos pods residentes (3 StatefulSets + 5 Deployments) é de aproximadamente **`1.20` vCPU e `1.98 GiB` de RAM** (com picos durante inicialização dos Jobs Alembic e build de imagens). Para execução confortável no **Minikube**, recomenda-se alocar ao menos **`4` vCPUs e `6–8 GiB` de RAM**:

```bash
# Iniciar Minikube com driver Docker e recursos adequados
minikube start --cpus=4 --memory=8192 --driver=docker

# (Opcional) Habilitar o NGINX Ingress Controller para usar os hosts *.nievo.br
minikube addons enable ingress

# Confirmar conectividade com o cluster e StorageClass padrão
kubectl cluster-info
kubectl get storageclass
```

---

## ⚙️ 3. Configuração do `.env` e Regras DNS-1035 do Kubernetes

Toda a stack carrega suas variáveis de ambiente a partir do Secret **`nievo-env-secret`**, gerado diretamente de `infraestrutura/docker/.env`.

### Passo 3.1: Criar `infraestrutura/docker/.env` a partir dos Templates

Copie o template da infraestrutura e incorpore as variáveis do backend listadas em `backend/env-example.txt` (conforme indicado pelo marcador `## ADD THE backend/.env` no final de `infraestrutura/docker/.env-example`):

```bash
cp infraestrutura/docker/.env-example infraestrutura/docker/.env
```

> **Segurança:** Nunca versione `infraestrutura/docker/.env` no Git e substitua todos os valores de exemplo (`CHANGE_ME_*`, `senh@segUr@1`, `senhaSuperSegura`, `PASSWORD_CRYPTO_SALT`, `JWT_*_CONTRACT_STRING`, credenciais SMTP e `VITE_GOOGLE_CLIENT_ID`) antes de aplicar em ambientes compartilhados ou de produção.

### Passo 3.2: Regras Estritas de Formatação para `kubectl` / Kustomize

O parser de `--from-env-file` do `kubectl` e o `secretGenerator.envs` do Kustomize **não** removem espaços ao redor de `=`, **não** retiram aspas delimitadoras e **não** descartam comentários `#` no final da linha. Por isso, ao copiar entradas de `backend/env-example.txt` para `infraestrutura/docker/.env`, aplique estas 3 regras obrigatórias:

1. **Zero espaços ao redor de `=`:** use `CHAVE=valor` (e **nunca** `CHAVE = "valor"`).
2. **Zero aspas envolvendo valores:** escreva `JWT_ISSUER=YOUR_COMPANY_NAME` (e **nunca** `JWT_ISSUER="YOUR_COMPANY_NAME"`).
3. **Zero comentários `#` inline:** remova comentários na mesma linha do valor (ex.: remova `# use this => 256bits ...` em `JWT_PRIVATE_CONTRACT_STRING` e `# -> Just generate some UUID...` em `CODE_SINGUP_TERMS`). Comentários em linhas isoladas iniciadas por `#` são permitidos.

### Passo 3.3: Adaptação dos Hostnames para DNS-1035 do Kubernetes

Serviços no Kubernetes seguem a especificação **DNS-1035**, que **não permite underscores (`_`)** em nomes de `Service`. Assim, os nomes de host utilizados dentro do cluster utilizam hífens (`-`):

| Recurso | Docker Compose | Kubernetes (DNS-1035) | Porta(s) no Cluster |
| :--- | :--- | :--- | :--- |
| PostgreSQL Primário | `postgres_nodea` | `postgres-nodea` | `5432` |
| PostgreSQL Réplica | `postgres_nodeb` | `postgres-nodeb` | `5432` e `5433` (ambas redirecionam para `targetPort: 5432`) |
| Redis Cache / Rate-Limit | `redis_main` (alias `redis-main`) | `redis-main` | `6379` |
| Auth API (`.NET 11`) | `auth` (alias `nievo-auth`) | `nievo-auth` | `8080` |
| Core API (`.NET 11`) | `core` (alias `nievo-core`) | `nievo-core` | `8080` |
| Analytics API (`.NET 11`) | `analytics` (alias `nievo-analytics`) | `nievo-analytics` | `8080` |

Ajuste os blocos de conexão, cache, templates e URLs do frontend em `infraestrutura/docker/.env` seguindo o formato estrito abaixo (substituindo os placeholders pelas credenciais do seu ambiente):

```dotenv
# Exemplo seguro de ajustes em infraestrutura/docker/.env para Kubernetes (sem espaços/aspas/comentários inline)

# Redis (DNS-1035)
CACHE_DATABASE_HOST=redis-main
CACHE_DATABASE_PORT=6379
CACHE_DATABASE_NUMBER=1

# PostgreSQL - Auth (Primário e Réplica)
PGSQL_DATABASE_AUTH_CONNECTION_STRING=Host=postgres-nodea;Port=5432;Database=signup;Username=app_signup_service_efn;Password=CHANGE_ME_AUTH_DB_PASSWORD;Pooling=true;MinPoolSize=5;MaxPoolSize=25;Application Name=NievoEasyFin.Auth;
PGSQL_DATABASE_AUTH_CONNECTION_READ_REPLICA_STRING=Host=postgres-nodeb;Port=5433;Database=signup;Username=app_signup_service_efn;Password=CHANGE_ME_AUTH_DB_PASSWORD;Pooling=true;MinPoolSize=5;MaxPoolSize=25;Application Name=NievoEasyFin.Auth;

# PostgreSQL - Core (Primário e Réplica)
PGSQL_DATABASE_CORE_CONNECTION_STRING=Host=postgres-nodea;Port=5432;Database=core;Username=app_core_service_efn;Password=CHANGE_ME_CORE_DB_PASSWORD;Pooling=true;MinPoolSize=5;MaxPoolSize=25;Application Name=NievoEasyFin.Core;
PGSQL_DATABASE_CORE_CONNECTION_READ_REPLICA_STRING=Host=postgres-nodeb;Port=5433;Database=core;Username=app_core_service_efn;Password=CHANGE_ME_CORE_DB_PASSWORD;Pooling=true;MinPoolSize=5;MaxPoolSize=25;Application Name=NievoEasyFin.Core;

# Migrações Alembic (sempre apontando para o primário postgres-nodea)
PGSQL_DATABASE_AUTH_MIGRATION_CONNECTION_STRING=postgresql://app_migration_service_efn:CHANGE_ME_MIGRATION_PASSWORD@postgres-nodea:5432/signup
PGSQL_DATABASE_CORE_MIGRATION_CONNECTION_STRING=postgresql://app_migration_service_efn:CHANGE_ME_MIGRATION_PASSWORD@postgres-nodea:5432/core

# Templates de e-mail empacotados na imagem runner_auth (WORKDIR /App)
PATH_MAIL_BODY_TEMPLATE_PASSWORD_RESET_TOKEN=/App/PasswordResetTemplate.txt
PATH_MAIL_BODY_TEMPLATE_SINGUP_USER_TOKEN=/App/SingupUserTemplate.txt

# Frontend Web (injeção em runtime via /docker-entrypoint.d/40-env-config.sh -> window.__ENV__)
# Para acesso via minikube tunnel / make k8s-forward-all:
VITE_BASE_AUTH_URL=http://localhost:8000/auth
VITE_BASE_CORE_URL=http://localhost:8000/core
VITE_BASE_ANALYTICS_URL=http://localhost:8000/analytics
# Para acesso via NGINX Ingress (http://app.nievo.br), altere para http://api.nievo.br/{auth,core,analytics}
VITE_TIMEOUT_API=10000
VITE_USE_MOCK=false
```

### Como Funciona a Injeção em Runtime do Frontend (`window.__ENV__`)

Na inicialização do container `nievo-web` (`nginx:1.27-alpine`), o script `/docker-entrypoint.d/40-env-config.sh` lê as variáveis `VITE_*` injetadas pelo `Secret/nievo-env-secret` e gera dinamicamente `/usr/share/nginx/html/env-config.js`. O helper `frontend/web/src/config/env.js` prioriza `window.__ENV__` sobre `import.meta.env`, permitindo alternar entre `localhost:8000` e `api.nievo.br` (ou domínios de homologação/produção) **sem reconstruir a imagem `nievo-web`**.

---

## 🐳 4. Build e Carregamento das 8 Imagens Docker

O arquivo `docker-bake.hcl` na raiz do repositório define dois grupos sobre o `Dockerfile` multi-stage:

- **`group "default"`:** compila apenas as 4 imagens da aplicação (`analytics`, `auth`, `core`, `web`).
- **`group "all"`:** compila **todas as 8 imagens** necessárias para o cluster Kubernetes (4 serviços da aplicação + 4 runners Alembic em `python:3.15-slim-trixie`).

| Target (`docker-bake.hcl`) | Estágio no `Dockerfile` | Tag Local Esperada pelo `manifest.yaml` | Imagem Base de Runtime |
| :--- | :--- | :--- | :--- |
| `analytics` | `runner_analytics` | `nievo-analytics:latest` | `mcr.microsoft.com/dotnet/aspnet:11.0` |
| `auth` | `runner_auth` | `nievo-auth:latest` | `mcr.microsoft.com/dotnet/aspnet:11.0` |
| `core` | `runner_core` | `nievo-core:latest` | `mcr.microsoft.com/dotnet/aspnet:11.0` |
| `web` | `runner_web` | `nievo-web:latest` | `nginx:1.27-alpine` |
| `alembic_core` | `runner_alembic_core_upgrade` | `runner-alembic-core-upgrade:latest` | `python:3.15-slim-trixie` |
| `alembic_core_downgrade` | `runner_alembic_core_downgrade` | `runner-alembic-core-downgrade:latest` | `python:3.15-slim-trixie` |
| `alembic_auth` | `runner_alembic_auth_upgrade` | `runner-alembic-auth-upgrade:latest` | `python:3.15-slim-trixie` |
| `alembic_auth_downgrade` | `runner_alembic_auth_downgrade` | `runner-alembic-auth-downgrade:latest` | `python:3.15-slim-trixie` |

### Passo 4.1: Compilar Todas as 8 Imagens

```bash
# Na raiz do repositório
docker buildx bake all --load
```

### Passo 4.2: Disponibilizar as Imagens no Cluster

Como o `manifest.yaml` utiliza `imagePullPolicy: IfNotPresent` com tags `:latest` locais, as 8 imagens precisam estar presentes no runtime do nó Kubernetes (ou publicadas em um registry):

#### Cenário A — Minikube (Recomendado para Testes Locais)

Opção 1 (build direto no daemon Docker do Minikube — evita cópia extra):
```bash
eval $(minikube docker-env)
docker buildx bake all --load
```

Opção 2 (se você já compilou no Docker do host, importe as 8 imagens):
```bash
for img in \
  nievo-analytics:latest \
  nievo-auth:latest \
  nievo-core:latest \
  nievo-web:latest \
  runner-alembic-core-upgrade:latest \
  runner-alembic-core-downgrade:latest \
  runner-alembic-auth-upgrade:latest \
  runner-alembic-auth-downgrade:latest; do
  minikube image load "$img"
done
```

#### Cenário B — `kind` (Kubernetes in Docker)

```bash
for img in \
  nievo-analytics:latest \
  nievo-auth:latest \
  nievo-core:latest \
  nievo-web:latest \
  runner-alembic-core-upgrade:latest \
  runner-alembic-core-downgrade:latest \
  runner-alembic-auth-upgrade:latest \
  runner-alembic-auth-downgrade:latest; do
  kind load docker-image "$img"
done
```

#### Cenário C — Cluster Remoto / Produção (EKS, GKE, AKS, k3s)

1. Publique as 8 imagens em um Container Registry (ex.: GHCR, ECR, ACR, GCR) com tags imutáveis por versão ou commit SHA.
2. Crie um overlay Kustomize apontando `resources: [../../infraestrutura/kubernets]` e sobrescreva `images:` (com `newName` e `newTag`), ajustando `imagePullPolicy` e `imagePullSecrets` caso o registry seja privado.
3. Configure TLS/Cert-Manager no `Ingress/nievo-ingress` e gerencie o `Secret/nievo-env-secret` via External Secrets Operator, Sealed Secrets ou cofre do provedor de nuvem.

---

## 🚀 5. Implantação dos Manifestos no Cluster

Existem duas formas suportadas de aplicar a stack:

### Opção 1 (Recomendada) — Via Kustomize

O arquivo `infraestrutura/kubernets/kustomization.yaml` gera automaticamente `Secret/nievo-env-secret` (a partir de `../docker/.env`) e `ConfigMap/kong-declarative-config` (a partir de `../docker/tools/kong/kong.yml`), mantendo nomes determinísticos via `generatorOptions.disableNameSuffixHash: true`.

Como esses dois arquivos ficam fora do diretório `infraestrutura/kubernets/`, é obrigatório passar a flag `--load-restrictor=LoadRestrictionsNone`:

```bash
# 1. Pré-visualizar os 29 recursos renderizados (verificação seca antes de aplicar)
kubectl kustomize --load-restrictor=LoadRestrictionsNone infraestrutura/kubernets/ | grep -E "^(kind:|  name:)"

# 2. Aplicar todos os recursos no cluster
kubectl kustomize --load-restrictor=LoadRestrictionsNone infraestrutura/kubernets/ | kubectl apply -f -
```

### Opção 2 — Via `kubectl` Manual (Sem Kustomize)

Útil quando o Secret e o ConfigMap são gerenciados por pipelines externas ou quando não se deseja usar `--load-restrictor=LoadRestrictionsNone`:

```bash
# 1. Garantir o namespace
kubectl create namespace nievo-easy-fin --dry-run=client -o yaml | kubectl apply -f -

# 2. Criar ou atualizar o Secret de variáveis de ambiente
kubectl create secret generic nievo-env-secret \
  --from-env-file=infraestrutura/docker/.env \
  -n nievo-easy-fin --dry-run=client -o yaml | kubectl apply -f -

# 3. Criar ou atualizar o ConfigMap declarativo do Kong
kubectl create configmap kong-declarative-config \
  --from-file=kong.yml=infraestrutura/docker/tools/kong/kong.yml \
  -n nievo-easy-fin --dry-run=client -o yaml | kubectl apply -f -

# 4. Aplicar o manifesto principal
kubectl apply -f infraestrutura/kubernets/manifest.yaml
```

### Aplicando Atualizações Posteriores de `.env` ou `kong.yml`

Como `disableNameSuffixHash: true` mantém o nome fixo de `nievo-env-secret` e `kong-declarative-config`, atualizações nesses objetos não reiniciam Pods existentes automaticamente. Após reaplicar os manifestos, reinicie os Deployments afetados:

```bash
# Exemplo após atualizar kong.yml
kubectl rollout restart deployment/kong -n nievo-easy-fin

# Exemplo após atualizar variáveis VITE_* ou strings de conexão em .env
kubectl rollout restart deployment/nievo-web deployment/nievo-auth deployment/nievo-core deployment/nievo-analytics -n nievo-easy-fin
```

---

## 📜 6. Migrações de Banco (Alembic) e Rollback Controlado

Os 4 Jobs Alembic seguem um padrão seguro de execução única com dependência explícita de rede:

1. **Upgrade Automático (`alembic-auth-upgrade` e `alembic-core-upgrade`):**
   - Executam automaticamente no `kubectl apply`.
   - Cada Pod inicia um `initContainer` (`wait-for-postgres`, imagem `busybox:1.36`) que testa `nc -z postgres-nodea 5432` a cada 3 segundos.
   - Assim que o primário está acessível, executam `alembic upgrade head` com `backoffLimit: 3` e `restartPolicy: OnFailure`.
2. **Rollback Manual (`alembic-auth-downgrade` e `alembic-core-downgrade`):**
   - Criados com `spec.suspend: true`, impedindo qualquer regressão acidental de esquema durante implantações normais.
   - Executam `alembic downgrade -1` somente quando reativados explicitamente via `kubectl patch`.

### Fluxo de Decisão: Deploy, Migrações e Rollback no Kubernetes

```mermaid
flowchart TD
    start_deploy(["Inicio: Deploy da Stack no Kubernetes"]) --> check_env{"infraestrutura/docker/.env formatado sem espacos, aspas ou comentarios inline?"}
    check_env -->|"Nao"| fix_env["Corrigir formatacao do .env e hosts DNS-1035 (postgres-nodea, postgres-nodeb, redis-main)"]
    fix_env --> check_env
    check_env -->|"Sim"| build_imgs["Build das 8 imagens (docker buildx bake all --load) e carga no cluster"]
    build_imgs --> apply_k8s["Aplicar 29 recursos via kubectl kustomize --load-restrictor=LoadRestrictionsNone"]
    apply_k8s --> pg_ready{"postgres-nodea:5432 pronto?"}
    pg_ready -->|"Nao (aguardando)"| wait_init["initContainers busybox:1.36 aguardam nc -z postgres-nodea 5432"]
    wait_init --> pg_ready
    pg_ready -->|"Sim"| run_alembic["Executar Jobs alembic-auth-upgrade e alembic-core-upgrade (alembic upgrade head)"]
    run_alembic --> check_jobs{"Jobs de upgrade concluidos com sucesso?"}
    check_jobs -->|"Nao (erro de migracao)"| inspect_job["Inspecionar logs dos Jobs e corrigir credenciais/scripts"]
    inspect_job --> need_rollback{"Necessario reverter 1 revisao do banco?"}
    need_rollback -->|"Sim"| patch_down["Desbloquear Job suspenso: kubectl patch job alembic-*-downgrade suspend=false"]
    patch_down --> check_down{"Job de downgrade concluido?"}
    check_down -->|"Sim"| end_rollback(["Fim: Rollback Alembic (-1) Aplicado com Sucesso"])
    check_down -->|"Nao"| end_manual(["Fim: Intervencao Manual no Banco Requerida"])
    need_rollback -->|"Nao"| end_fail(["Fim: Deploy Interrompido para Correcao"])
    check_jobs -->|"Sim"| check_pods{"Deployments .NET 11, nievo-web e kong em estado Ready?"}
    check_pods -->|"Nao"| debug_pods["Inspecionar kubectl describe/logs e corrigir Probes, Secret ou kong.yml"]
    debug_pods --> end_pod_fail(["Fim: Deploy com Falha em Workload"])
    check_pods -->|"Sim"| expose_traffic["Expor acesso local (make k8s-tunnel, make k8s-forward-all ou NGINX Ingress *.nievo.br)"]
    expose_traffic --> end_ok(["Fim: Stack Nievo EasyFin Operacional no Kubernetes"])
```

### Comandos Operacionais dos Jobs Alembic

```bash
# Acompanhar status e logs dos Jobs de upgrade
kubectl get jobs -n nievo-easy-fin
kubectl logs job/alembic-auth-upgrade -n nievo-easy-fin
kubectl logs job/alembic-core-upgrade -n nievo-easy-fin

# Reexecutar upgrades em uma nova release (spec.template de Job é imutável no K8s)
kubectl delete job alembic-auth-upgrade alembic-core-upgrade -n nievo-easy-fin
kubectl kustomize --load-restrictor=LoadRestrictionsNone infraestrutura/kubernets/ | kubectl apply -f -

# Acionar rollback controlado de 1 revisão (-1) no Auth e/ou Core
kubectl patch job alembic-auth-downgrade -n nievo-easy-fin -p '{"spec":{"suspend":false}}'
kubectl patch job alembic-core-downgrade -n nievo-easy-fin -p '{"spec":{"suspend":false}}'

# Acompanhar logs do rollback
kubectl logs job/alembic-auth-downgrade -n nievo-easy-fin
kubectl logs job/alembic-core-downgrade -n nievo-easy-fin
```

> **Atenção ao reexecutar rollbacks:** Após um Job de downgrade concluir, remova-o (`kubectl delete job alembic-*-downgrade -n nievo-easy-fin`) antes de reaplicar o manifesto para que ele volte ao estado seguro `suspend: true`.

---

## 🌐 7. Exposição de Acesso Local e NGINX Ingress (`*.nievo.br`)

Escolha a estratégia de acesso compatível com seu ambiente local ou cluster:

### Estratégia A — LoadBalancer Local via `minikube tunnel`

Mantém um túnel ativo expondo os Services `type: LoadBalancer` (`nievo-web :8080` e `kong-proxy :8000 / :8443`) diretamente em `localhost` (requer privilégio para abrir portas privilegiadas caso o Ingress também use porta `80`):

```bash
make k8s-tunnel
# Executa: minikube tunnel
```

- **Frontend Web:** `http://localhost:8080`
- **Kong API Gateway (Proxy):** `http://localhost:8000` (`/auth/api/...`, `/core/api/...`, `/analytics/api/...`)

### Estratégia B — Port-Forward Auto-Reconectável via `makefile`

Não requer `sudo` nem túnel de rede; reconecta automaticamente em 2 segundos caso os Pods sejam reiniciados durante um rollout:

```bash
# Encaminhar Frontend Web (:8080) e Kong Proxy (:8000) simultaneamente
make k8s-forward-all

# Ou individualmente em terminais separados:
make k8s-forward-web   # http://localhost:8080 -> svc/nievo-web:8080 (container :80)
make k8s-forward-kong  # http://localhost:8000 -> svc/kong-proxy:8000
```

> **Nota de porta:** O `Service/nievo-web` mapeia `port: 8080 -> targetPort: 80`. Se executar `kubectl port-forward` diretamente contra um **Pod** em vez do **Service**, utilize `8080:80`.

### Estratégia C — Roteamento por Host via NGINX Ingress (`nievo-ingress`)

O recurso `Ingress/nievo-ingress` (`ingressClassName: nginx`) expõe roteamento amigável na porta `80` sob o domínio local `*.nievo.br`:

| Hostname | Backend Service | Porta | Finalidade |
| :--- | :--- | :--- | :--- |
| `app.nievo.br` | `nievo-web` | `8080` | Aplicação Frontend React/Vite servida pelo Nginx |
| `api.nievo.br` | `kong-proxy` | `8000` | Entrada unificada da API via Kong Gateway (`/auth`, `/core`, `/analytics`) |
| `auth.nievo.br` | `nievo-auth` | `8080` | Acesso direto de diagnóstico ao serviço Auth (`.NET 11`) |
| `core.nievo.br` | `nievo-core` | `8080` | Acesso direto de diagnóstico ao serviço Core (`.NET 11`) |
| `analytics.nievo.br` | `nievo-analytics` | `8080` | Acesso direto de diagnóstico ao serviço Analytics (`.NET 11`) |

> **Isolamento de segurança do `kong-admin`:** O Service `kong-admin` (`ClusterIP :8001/:8444/:8002/:8445`) **não** faz parte do `Ingress` por decisão de segurança. Quando precisar inspecionar a Admin API ou o Kong Manager localmente, abra um port-forward temporário:
> ```bash
> kubectl port-forward svc/kong-admin 8001:8001 8002:8002 -n nievo-easy-fin
> ```

**Configuração local do NGINX Ingress no Minikube:**

1. Habilite o addon de Ingress:
   ```bash
   minikube addons enable ingress
   ```
2. Adicione os domínios em `/etc/hosts` apontando para `127.0.0.1` (ao usar `make k8s-tunnel`) ou para o IP retornado por `minikube ip`:
   ```text
   127.0.0.1 app.nievo.br api.nievo.br auth.nievo.br core.nievo.br analytics.nievo.br
   ```
3. (Opcional) Se for acessar o frontend por `http://app.nievo.br`, atualize as URLs em `infraestrutura/docker/.env`, reaplique o Secret e reinicie `deployment/nievo-web`:
   ```dotenv
   VITE_BASE_AUTH_URL=http://api.nievo.br/auth
   VITE_BASE_CORE_URL=http://api.nievo.br/core
   VITE_BASE_ANALYTICS_URL=http://api.nievo.br/analytics
   ```

---

## 🔍 8. Verificação de Saúde e Troubleshooting

### Comandos de Verificação Pós-Deploy

```bash
# 1. Visão geral de Pods, Services, Deployments, StatefulSets, Jobs, PVCs e Ingress
kubectl get all,pvc,ingress,configmap,secret -n nievo-easy-fin

# 2. Aguardar conclusão de todos os rollouts
kubectl rollout status statefulset/postgres-nodea statefulset/postgres-nodeb statefulset/redis-main -n nievo-easy-fin
kubectl rollout status deployment/nievo-auth deployment/nievo-core deployment/nievo-analytics deployment/nievo-web deployment/kong -n nievo-easy-fin

# 3. Validar replicação streaming PostgreSQL (Primário -> Réplica)
kubectl exec -it statefulset/postgres-nodea -n nievo-easy-fin -- \
  psql -U postgres -c "SELECT client_addr, state, sync_state FROM pg_stat_replication;"

# 4. Validar saúde do Redis 8.2 e do Kong Gateway 3.7
kubectl exec -it statefulset/redis-main -n nievo-easy-fin -- redis-cli ping
kubectl exec -it deployment/kong -n nievo-easy-fin -- kong health

# 5. Confirmar geração do env-config.js (window.__ENV__) dentro do Pod nievo-web
kubectl exec -it deployment/nievo-web -n nievo-easy-fin -- cat /usr/share/nginx/html/env-config.js
```

### Tabela de Diagnóstico Comum (Troubleshooting)

| Sintoma | Causa Provável | Resolução |
| :--- | :--- | :--- |
| `Error: security; file '../docker/.env' is not in or below '...'` | `kubectl kustomize` executado sem relaxar o restrictor de caminhos. | Execute com `--load-restrictor=LoadRestrictionsNone` (ou use a Opção 2 com `kubectl` manual). |
| `ImagePullBackOff` / `ErrImagePull` | As 8 imagens `:latest` não foram compiladas/importadas para o daemon do Minikube ou `kind`. | Rode `docker buildx bake all --load` dentro de `eval $(minikube docker-env)` ou carregue via `minikube image load` / `kind load`. |
| `CreateContainerConfigError` ou erro de autenticação no banco/JWT | `infraestrutura/docker/.env` contém espaços ao redor de `=`, aspas literais ou comentários `#` inline. | Normalize `infraestrutura/docker/.env` para `CHAVE=valor` puro, reaplique o Secret e reinicie os Deployments. |
| Microsserviços `.NET 11` ou Jobs Alembic não conectam ao banco/Redis | Strings de conexão ainda usam `localhost`, `127.0.0.1` ou nomes com `_` (`postgres_nodea`, `redis_main`). | Substitua pelos Services DNS-1035: `postgres-nodea`, `postgres-nodeb` e `redis-main`. |
| `kong` em `CrashLoopBackOff` | Sintaxe inválida em `infraestrutura/docker/tools/kong/kong.yml` ou ConfigMap desatualizado. | Valide localmente com `kong config parse` (Seção 10), reaplique o ConfigMap e rode `kubectl rollout restart deployment/kong -n nievo-easy-fin`. |
| Frontend faz chamadas para `localhost:5090` / `5203` / `5204` em vez do Kong | `VITE_BASE_*_URL` ausente/vazia em `nievo-env-secret` ou Pod `nievo-web` não reiniciado após edição. | Verifique `cat /usr/share/nginx/html/env-config.js` no Pod, ajuste `.env`, reaplique e execute `kubectl rollout restart deployment/nievo-web -n nievo-easy-fin`. |
| `The Job "alembic-*-upgrade" is invalid: spec.template: Invalid value: ... field is immutable` | Reaplicação de Kustomize sobre Jobs concluídos existentes no cluster. | Remova os Jobs anteriores com `kubectl delete job alembic-auth-upgrade alembic-core-upgrade -n nievo-easy-fin` antes de reaplicar. |

---

## 🧹 9. Limpeza e Remoção do Ambiente

```bash
# Opção A — Remover os workloads mantendo o namespace (e PVCs de StatefulSets para preservação de dados)
kubectl kustomize --load-restrictor=LoadRestrictionsNone infraestrutura/kubernets/ | kubectl delete -f -

# Opção B — Limpeza completa do ambiente (REMOVE TAMBÉM OS PVCs e todos os dados do PostgreSQL e Redis)
kubectl delete namespace nievo-easy-fin
```

---

## ✅ 10. Validação Automatizada no CI/CD (`docker-build.yml`)

O workflow **`Docker Build & Infra Validation`** (`.github/workflows/docker-build.yml`, acionado em todo `pull_request` e manualmente via `workflow_dispatch`) garante que as imagens Docker e toda a configuração de infraestrutura permaneçam íntegras antes de qualquer merge:

1. **Job `docker-build` (`Build Docker Images (All Targets)`):**
   - Valida a sintaxe POSIX (`sh -n`) e executa `infraestrutura/docker/web/40-env-config.sh` com variáveis de teste verificando o JavaScript gerado via `node --check`.
   - Compila **todos os 8 targets** definidos em `docker-bake.hcl` via `docker/bake-action@v6` (`targets: all`, `push: false`, `load: false`) com escopos de cache GitHub Actions isolados por target.
2. **Job `infra-validate` (`Validate Compose, Kong & Kubernetes`):**
   - Valida `docker compose config --quiet` em diretório temporário usando `infraestrutura/docker/.env-example` (sem criar arquivos `.env` reais).
   - Valida `infraestrutura/docker/tools/kong/kong.yml` contra `kong/kong-gateway:3.7` (`KONG_DATABASE=off`, `kong config parse /kong.yml`).
   - Renderiza `infraestrutura/kubernets/` com `kubectl kustomize --load-restrictor=LoadRestrictionsNone` (usando `.env-example` temporário) e executa auditoria PyYAML confirmando todos os **29 recursos Kubernetes**, a existência de `Secret/nievo-env-secret` e `ConfigMap/kong-declarative-config`, e a integridade de todas as referências `secretKeyRef`, `secretRef` e `configMap`.

### Reproduzindo as Validações Localmente Antes de um PR

```bash
# 1. Validar entrypoint do frontend
sh -n infraestrutura/docker/web/40-env-config.sh

# 2. Build local de todos os 8 targets (equivalente ao job docker-build)
docker buildx bake all --load

# 3. Validar Kong declarativo (modo DB-less)
docker run --rm -e KONG_DATABASE=off \
  -v "$PWD/infraestrutura/docker/tools/kong/kong.yml:/kong.yml:ro" \
  kong/kong-gateway:3.7 kong config parse /kong.yml

# 4. Validar renderização Kustomize (requer infraestrutura/docker/.env presente)
kubectl kustomize --load-restrictor=LoadRestrictionsNone infraestrutura/kubernets/ > /dev/null && echo "Kustomize OK"
```
