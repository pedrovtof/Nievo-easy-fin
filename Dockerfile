# PYTHON

## ALEMBIC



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
RUN dotnet publish /App/NievoEasyFin.Auth/auth.csproj -c Release -o /App/out

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runner_auth
WORKDIR /App
COPY --from=builder_auth /App/out .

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

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
