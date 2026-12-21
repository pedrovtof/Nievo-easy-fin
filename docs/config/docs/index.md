# Nievo EasyFin - Documentação Oficial

Bem-vindo à documentação pública e técnica do **Nievo EasyFin**, plataforma de gestão financeira pessoal e empresarial desenvolvida com arquitetura híbrida de alto desempenho.

O objetivo principal desta documentação é apresentar detalhadamente toda a estrutura do sistema, seus microsserviços, modelos de persistência poliglota, fluxos operacionais, contratos de API e diretrizes de desenvolvimento.

---

## 🗺️ Mapa da Documentação

### 🏛️ 1. Arquitetura do Sistema
- **[Visão Geral](content/ArquiteturaSistema/intro.md):** Arquitetura híbrida (Monólito Core C# + Microsserviço de Auth C# + Microsserviço Analytics C# + Microsserviço Data em Python Flask + Frontend React/Vite).
- **[Banco de Dados e Esquemas](content/ArquiteturaSistema/banco_de_dados.md):** Persistência poliglota com PostgreSQL (master-replica), Redis (cache e rate-limit) e ClickHouse (banco colunar analítico OLAP). Esquemas `user_details`, `journey`, `accounts`, `goals` e `payment`.
- **[Gateway e Infraestrutura](content/ArquiteturaSistema/infraestrutura.md):** Roteamento centralizado via Kong API Gateway, rate limiting, autenticação JWT, suporte CORS e clusters em Docker Compose/Kubernetes.

### 🔄 2. Fluxos de Negócio
- **[Visão Geral](content/FluxosNegocio/intro.md):** Resumo executivo das jornadas do usuário.
- **[Sobre e Casos de Uso](content/FluxosNegocio/about.md):** Objetivos do produto, público-alvo, comparativo de mercado e diagramas UML/Mermaid atualizados (Casos de Uso, Sequência e Implantação).
- **[Onboarding e Aceite de Termos](content/FluxosNegocio/onboarding_termos.md):** Registro tradicional e via SSO Google, fluxo de e-mail de validação e auditoria de aceite de termos (`journey.users_accepted_terms`).
- **[Autenticação e Segurança](content/FluxosNegocio/autenticacao_seguranca.md):** Fluxo de login, tokens JWT com claims personalizadas, hashing PBKDF2 e fluxo de redefinição de senha por PIN numérico de 6 dígitos via SMTP.
- **[Gestão de Contas e Cartões](content/FluxosNegocio/gestao_contas_cartoes.md):** Vínculo e atualização de contas bancárias (`UserBank`) e cartões de crédito/débito (`UserBankCard`) preservando registros ativos.
- **[Planejamento de Metas e Categorias](content/FluxosNegocio/metas_categorias.md):** Criação e atualização parcial de metas (`goals.goals`) com teto percentual (`<= 100`) e árvore hierárquica de categorias (`goals.category`) com exclusividade XOR e detecção de ciclos.
- **[Transações e Situação de Caixa](content/FluxosNegocio/transacoes_pagamentos.md):** Lançamento, consulta filtrada e atualização parcial (`PATCH`) de transações financeiras (`payment.transaction`), limpeza de vínculos (`card: 0` / `scheduler: 0`) e normalização de sinal (`Entrada` / `Saida`).

### 💻 3. Frontend
- **[Arquitetura e Componentes](content/Frontend/intro.md):** Aplicação React 19 + Vite 7 + MUI (Material UI), padrão MVC (`index`, `View`, `styles`, `api`, `helpers`) e camadas compartilhadas em `src/core/` (temas duais Stitch **Ethos Clarity** Light & **Nocturnal Calm** Dark com `palette.analytics` e `globals.css`, internacionalização bilíngue `pt-br`/`en-us` com 107 chaves via `LanguageProvider` mantendo `useText()` estável, e templates reutilizáveis), clientes HTTP `authApi` (`:5090`), `coreApi` (`:5203`) e `analyticsApi` (`:5204`), `Header` com superfície *frosted glass* adaptativa (contraste WCAG AA+) e sincronização global `data-theme`, modais reutilizáveis `EntityEditModal` e `EntityDeleteModal` otimizados para performance GPU e isolamento `*MainContent` com `React.memo`, rotas protegidas/públicas, suporte completo a dados simulados (`mockData.js`), suíte híbrida de testes automatizados (`node --test` + Vitest 5 / React Testing Library / jsdom — 83 testes em 13 arquivos via `make web-test`) e pipeline de CI no GitHub Actions (`.github/workflows/frontend-tests.yml`).
- **[Dashboard Analítico (Analytics)](content/Frontend/dashboard_analitico.md):** Documentação detalhada da rota `/` integrada aos endpoints `GET /api/public/v1/payment/summary-balance` e `GET /api/public/v1/payment/summary-goals` de `NievoEasyFin.Analytics` (`VITE_BASE_ANALYTICS_URL="http://localhost:5204"`), contendo a arquitetura das 7 seções inspiradas no Stitch (`Financial Control Dashboard` e `Goals & Budget Planning`), templates reutilizáveis, tokens de tema dual, i18n bilíngue, diagramas Mermaid (casos de uso, sequência e fluxo de decisão) e cobertura de testes unitários e UI.

### 🔌 4. APIs e Integrações
- **[Visão Geral e Kong Gateway](content/ApiIntegracoes/intro.md):** Padrões RESTful, headers obrigatórios (`Host`, `User-Agent`, `Authorization`), controle de versão de API e visão geral dos envelopes JSON (`ResponseApiSucess`, `ResponseApiError`).
- **[Envelopes de Resposta e Pipeline Global (Enum ID)](content/ApiIntegracoes/padrao_respostas_enum_id.md):** Contrato padronizado do campo `code: [<enumId>]`, catálogo completo dos códigos `EnumErrosApi` (`326..388`), pipeline global (`ApiResponsePipelineExtensions` para HTTP `400`/`401`/`403`/`500`) e diagramas de classes, sequência e fluxo de decisão.
- **[Endpoints de Autenticação (Auth)](content/ApiIntegracoes/auth_endpoints.md):** Especificação completa das rotas públicas e administrativas (`HealthCheck`) do microsserviço de autenticação com códigos `EnumErrosApi`.
- **[Endpoints de Contas, Cartões, Metas, Categorias e Pagamentos (Core)](content/ApiIntegracoes/core_endpoints.md):** Especificação completa das rotas públicas (`GET`, `POST`, `PUT`, `PATCH`, `DELETE`), privadas e administrativas (`HealthCheck`) do microsserviço Core com códigos `EnumErrosApi`.
- **[Endpoints de Saúde e Analytics (Analytics)](content/ApiIntegracoes/analytics_endpoints.md):** Especificação completa do microsserviço `NievoEasyFin.Analytics` (`.NET 10`, porta local `5204`), arquitetura somente-réplica (`AuthReplica` e `CoreReplica`), rota administrativa `GET /api/admin/v1/HealthCheck` (`code: [361]`), rotas públicas autenticadas `GET /api/public/v1/payment/summary-balance` (`code: [362..372]`) e `GET /api/public/v1/payment/summary-goals` (`code: [373..388]`), diagramas Mermaid (classes, casos de uso, sequência e fluxo de decisão) e pipeline global padronizado.

### 🛠️ 5. Procedimentos Operacionais
- **[Ambiente e Desenvolvimento](content/ProcedimentosOperacionais/intro.md):** Requisitos, configuração de variáveis de ambiente (`.env`), comandos do `Makefile` (`dotnet-test`, `web-test`, `web-exec`, `infra-up`) e pipelines automatizadas de testes Backend e Frontend em CI/CD (GitHub Actions).
- **[Docker, Clusters e Migrações](content/ProcedimentosOperacionais/docker_migracoes.md):** Execução do Docker Compose (`infra-up`), configuração do cluster PostgreSQL master-replica, cluster ClickHouse com Zookeeper, migrações Alembic/EF Core e servidor local de documentação MkDocs.

### 📏 6. Boas Práticas e Padrões Técnicos
- **[Padrões Técnicos e Arquitetura](content/BoasPraticas/intro.md):** Organização do código, separação de camadas, FluentValidation, convenções de código C# e React, e padrão de testes unitários (AAA & Objeto_Estado_Resultado).

### 📜 7. Atualizações e Histórico
- **[Histórico de Alterações (Changelog)](content/AtualizacoesHistorico/intro.md):** Registro de todas as entregas, melhorias arquiteturais e notas de versão.

---

## ⚡ Atalhos Rápidos

```bash
# Subir infraestrutura completa (Bancos + Gateway)
make infra-up

# Executar os serviços backend em modo watch
make dotnet-run-auth
make dotnet-run-core
make dotnet-run-analytics

# Executar o frontend React/Vite
make web-exec

# Executar suítes de testes automatizados (Backend e Frontend)
make dotnet-test
make web-test

# Subir servidor local da documentação MkDocs (porta 6030)
make docs-up
```
