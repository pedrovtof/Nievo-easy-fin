# PYTHON

## ALEMBIC

FROM python:3.15-slim-trixie AS builder_alembic_lib
WORKDIR /app

COPY ./backend/requirements.txt /app/requirements.txt

RUN python3 -m venv /opt/venv \
    && /opt/venv/bin/pip install --no-cache-dir --no-compile -r /app/requirements.txt \
    && rm -rf /opt/venv/lib/python*/site-packages/pip* \
              /opt/venv/lib/python*/site-packages/setuptools* \
              /opt/venv/lib/python*/site-packages/wheel* \
              /opt/venv/bin/pip* \
    && find /opt/venv -type d -name "__pycache__" -prune -exec rm -rf {} + \
    && find /opt/venv -type f \( -name "*.pyc" -o -name "*.pyo" \) -delete

FROM python:3.15-slim-trixie AS runner_alembic_base
WORKDIR /app

ENV PATH="/opt/venv/bin:$PATH" \
    PYTHONDONTWRITEBYTECODE=1 \
    PYTHONUNBUFFERED=1

COPY --from=builder_alembic_lib /opt/venv /opt/venv

### CORE

FROM runner_alembic_base AS runner_alembic_core_upgrade

COPY ./backend/NievoEasyFin.Core/alembic.ini /app/alembic.ini
COPY ./backend/NievoEasyFin.Core/alembic /app/alembic

ENTRYPOINT [ "alembic", "upgrade", "head" ]

FROM runner_alembic_base AS runner_alembic_core_downgrade

COPY ./backend/NievoEasyFin.Core/alembic.ini /app/alembic.ini
COPY ./backend/NievoEasyFin.Core/alembic /app/alembic

ENTRYPOINT [ "alembic", "downgrade", "-1" ]

### AUTH

FROM runner_alembic_base AS runner_alembic_auth_upgrade

COPY ./backend/NievoEasyFin.Auth/alembic.ini /app/alembic.ini
COPY ./backend/NievoEasyFin.Auth/alembic /app/alembic

ENTRYPOINT [ "alembic", "upgrade", "head" ]

FROM runner_alembic_base AS runner_alembic_auth_downgrade

COPY ./backend/NievoEasyFin.Auth/alembic.ini /app/alembic.ini
COPY ./backend/NievoEasyFin.Auth/alembic /app/alembic

ENTRYPOINT [ "alembic", "downgrade", "-1" ]

# DOTNET


FROM mcr.microsoft.com/dotnet/sdk:11.0 AS builder_base
WORKDIR /App

COPY ./backend/NievoEasyFin.Application /App/NievoEasyFin.Application


## ANALYTICS

FROM builder_base AS builder_analytics
COPY ./backend/NievoEasyFin.Analytics /App/NievoEasyFin.Analytics
RUN dotnet publish /App/NievoEasyFin.Analytics/analytics.csproj -c Release -o /App/out

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runner_analytics
WORKDIR /App
COPY --from=builder_analytics /App/out .

ENTRYPOINT ["dotnet", "analytics.dll"]


## AUTH

FROM builder_base AS builder_auth
COPY ./backend/NievoEasyFin.Auth /App/NievoEasyFin.Auth
COPY ./backend/Templates/ /App/Templates
RUN dotnet publish /App/NievoEasyFin.Auth/auth.csproj -c Release -o /App/out

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runner_auth
WORKDIR /App
COPY --from=builder_auth /App/out .
COPY --from=builder_auth /App/Templates .

ENTRYPOINT ["dotnet", "auth.dll"]


## CORE

FROM builder_base AS builder_core
COPY ./backend/NievoEasyFin.Core /App/NievoEasyFin.Core
RUN dotnet publish /App/NievoEasyFin.Core/core.csproj -c Release -o /App/out

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runner_core
WORKDIR /App
COPY --from=builder_core /App/out .

ENTRYPOINT ["dotnet", "core.dll"]


# FRONTEND

## WEB

FROM node:22-alpine AS builder_web
WORKDIR /App

COPY ./frontend/web/package.json ./frontend/web/package-lock.json ./
RUN npm ci

COPY ./frontend/web .
RUN npm run build

FROM nginx:1.27-alpine AS runner_web
COPY --from=builder_web /App/dist /usr/share/nginx/html
COPY ./infraestrutura/docker/web/40-env-config.sh /docker-entrypoint.d/40-env-config.sh
RUN chmod +x /docker-entrypoint.d/40-env-config.sh

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
