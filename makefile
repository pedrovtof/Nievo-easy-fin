DOCUMENT_DOCKER_PATH=docs/docker-compose.yml
BACKEND_PATH=./backend
FRONTEND_PATH=./frontend/web
INFRA_PATH=./infraestrutura
INFRA_PATH_DOCKER=$(INFRA_PATH)/docker
INFRA_PATH_K8S=$(INFRA_PATH)/kubernets
K8S_NAMESPACE=nievo-easy-fin
K8S_WEB_LOCAL_PORT=8080
K8S_KONG_LOCAL_PORT=8000
VENV_PATH=./backend/venv
VENV_PATH_ACTIVATE=$(VENV_PATH)/bin/activate

GITHUB_SA := $(shell git rev-parse HEAD)
PYTHONPATH=.

ENVIRONMENT_VARIABLE_FILE=.env

PREFIX_DOCKER_NAME_NIEVO=nievo_easy_fin_
DOCKER_NAME_ANALYTICS=analytics
DOCKER_NAME_AUTH=auth
DOCKER_NAME_CORE=core
DOCKER_NAME_WEB=web

define find.functions
	@fgrep -h "##" $(MAKEFILE_LIST) | fgrep -v fgrep | sed -e 's/\\$$//' | sed -e 's/##//'
endef

help:
	@echo 'The following commands can be used.'
	@echo ''
	$(call find.functions)

docs-up: ## Execute docker compose up for docs
	docker compose -f $(DOCUMENT_DOCKER_PATH) up -d 
	docker ps -a

docs-down: ## Drop the container
	docker compose -f $(DOCUMENT_DOCKER_PATH) down 

envs-backend: ## Create .env file with environment variables examples
	cp $(BACKEND_PATH)/.env-example $(BACKEND_PATH)/.env

envs-frontend: ## Create .env file with environment variables examples
	cp $(FRONTEND_PATH)/.env-example $(FRONTEND_PATH)/.env

envs-infra: ## Create .env file with environment variables examples
	cp $(INFRA_PATH_DOCKER)/.env-example $(INFRA_PATH_DOCKER)/.env

envs: envs-backend envs-frontend envs-infra ## Create .env file with environment variables examples for all

dotnet-build: ## Build the dotnet solution
	dotnet build $(BACKEND_PATH)

dotnet-test: dotnet-build ## Execute dotnet test
	dotnet test $(BACKEND_PATH)

dotnet-run-auth: dotnet-build ## Execute service auth.csproj
	dotnet watch run --project $(BACKEND_PATH)/NievoEasyFin.Auth 

dotnet-run-core: dotnet-build ## Execute service core.csproj
	dotnet watch run --project $(BACKEND_PATH)/NievoEasyFin.Core

dotnet-run-analytics: dotnet-build ## Execute service analytics.csproj
	dotnet watch run --project $(BACKEND_PATH)/NievoEasyFin.Analytics

python-env:
	python3 -m venv $(VENV_PATH)
	echo "source $(VENV_PATH)/bin/activate" > $(VENV_PATH)/activate

python-reqs: python-env ## Install python requirements
	source $(VENV_PATH_ACTIVATE) && pip install -r $(BACKEND_PATH)/requirements.txt

infra-up: ## Execute docker up for database/gateway
	docker compose -f $(INFRA_PATH_DOCKER)/docker-compose.yml up -d
	docker ps -a

infra-down: ## Execute docker down for database/gateway
	docker compose -f $(INFRA_PATH_DOCKER)/docker-compose.yml  down 

web-exec: ## Initialize the web application
	npm --prefix $(FRONTEND_PATH) ci  
	npm --prefix $(FRONTEND_PATH) run dev   	

web-test: ## Execute test for web
	npm --prefix $(FRONTEND_PATH) test

docker-build-all: ## Build all apis
	docker buildx bake --load

docker-build-analytics: ## Build analytics service api
	docker buildx build --target runner_analytics --no-cache -t nievo-analytics:$(GITHUB_SA) .
	
docker-build-core: ## Build core service api
	docker buildx build --target runner_core --no-cache -t nievo-core:$(GITHUB_SA) .

docker-build-auth: ## Build auth service api
	docker buildx build --target runner_auth --no-cache -t nievo-auth:$(GITHUB_SA) .

docker-build-web: ## Build web frontend application
	docker buildx build --target runner_web --no-cache -t nievo-web:$(GITHUB_SA) .

docker-build-alembic-auth: ## Build alembic auth service
	docker buildx build --target runner_alembic_auth_downgrade --no-cache -t runner-alembic-auth-downgrade:$(GITHUB_SA) .
	docker buildx build --target runner_alembic_auth_upgrade --no-cache -t runner-alembic-auth-upgrade:$(GITHUB_SA) .

docker-build-alembic-core: ## Build alembic core service
	docker buildx build --target runner_alembic_core_downgrade --no-cache -t runner-alembic-core-downgrade:$(GITHUB_SA) .
	docker buildx build --target runner_alembic_core_upgrade --no-cache -t runner-alembic-core-upgrade:$(GITHUB_SA) .

.PHONY: k8s-tunnel k8s-forward-web k8s-forward-kong k8s-forward-all

k8s-tunnel: ## Expose LoadBalancer services (nievo-web :8080 and kong-proxy :8000) to localhost via minikube tunnel
	minikube tunnel

k8s-forward-web: ## Auto-reconnecting port-forward from svc/nievo-web (8080 -> container 80) to localhost
	@echo "Forwarding http://localhost:$(K8S_WEB_LOCAL_PORT) -> svc/nievo-web:8080 (namespace $(K8S_NAMESPACE)). Press Ctrl+C to stop."
	@trap 'exit 0' INT TERM; \
	while true; do \
		kubectl rollout status deployment/nievo-web -n $(K8S_NAMESPACE) --timeout=60s || true; \
		kubectl port-forward svc/nievo-web $(K8S_WEB_LOCAL_PORT):8080 -n $(K8S_NAMESPACE) --address 127.0.0.1 || true; \
		echo "Connection lost for svc/nievo-web. Reconnecting in 2s..."; \
		sleep 2; \
	done

k8s-forward-kong: ## Auto-reconnecting port-forward from svc/kong-proxy (:8000) to localhost
	@echo "Forwarding http://localhost:$(K8S_KONG_LOCAL_PORT) -> svc/kong-proxy:8000 (namespace $(K8S_NAMESPACE)). Press Ctrl+C to stop."
	@trap 'exit 0' INT TERM; \
	while true; do \
		kubectl rollout status deployment/kong -n $(K8S_NAMESPACE) --timeout=60s || true; \
		kubectl port-forward svc/kong-proxy $(K8S_KONG_LOCAL_PORT):8000 -n $(K8S_NAMESPACE) --address 127.0.0.1 || true; \
		echo "Connection lost for svc/kong-proxy. Reconnecting in 2s..."; \
		sleep 2; \
	done

k8s-forward-all: ## Auto-reconnecting port-forward for both nievo-web (:8080) and kong-proxy (:8000)
	@echo "Forwarding http://localhost:$(K8S_WEB_LOCAL_PORT) -> svc/nievo-web:8080 and http://localhost:$(K8S_KONG_LOCAL_PORT) -> svc/kong-proxy:8000. Press Ctrl+C to stop."
	@trap 'kill 0; exit 0' INT TERM; \
	$(MAKE) --no-print-directory k8s-forward-web & \
	$(MAKE) --no-print-directory k8s-forward-kong & \
	wait
