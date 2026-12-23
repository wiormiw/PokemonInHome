# The API and the web client as one container, and Caddy with the admin client as another. Build context is the template root:
#   docker build -f deploy/Dockerfile -t pokemoninhome-api .                    # the API (default target)
#   docker build -f deploy/Dockerfile --target migrate -t pokemoninhome-migrate .  # the EF migration bundle
# Migrations run as their own deploy step before the new API starts (tip 28.01), not at API startup.

FROM node:26-alpine AS client
WORKDIR /client
RUN npm install --global pnpm@12
COPY client/package.json client/pnpm-lock.yaml client/.npmrc ./
RUN pnpm install --frozen-lockfile --ignore-scripts
COPY client/ ./
RUN pnpm build

FROM node:26-alpine AS admin
WORKDIR /admin
RUN npm install --global pnpm@12
COPY admin/package.json admin/pnpm-lock.yaml admin/.npmrc ./
RUN pnpm install --frozen-lockfile --ignore-scripts
COPY admin/ ./
# The faces are drawn by the code of the game.
COPY client/package.json /client/
COPY client/src/lib/ /client/src/lib/
RUN pnpm build

FROM caddy:2-alpine AS web
COPY deploy/Caddyfile /etc/caddy/Caddyfile
COPY --from=admin /admin/build /srv/admin

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
# Project files first, so the restore layer is reused until a dependency changes.
COPY global.json dotnet-tools.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/PokemonInHome.Domain/PokemonInHome.Domain.csproj src/PokemonInHome.Domain/
COPY src/PokemonInHome.Application/PokemonInHome.Application.csproj src/PokemonInHome.Application/
COPY src/PokemonInHome.Infrastructure/PokemonInHome.Infrastructure.csproj src/PokemonInHome.Infrastructure/
COPY src/PokemonInHome.ServiceDefaults/PokemonInHome.ServiceDefaults.csproj src/PokemonInHome.ServiceDefaults/
COPY src/PokemonInHome.Api/PokemonInHome.Api.csproj src/PokemonInHome.Api/
RUN dotnet restore src/PokemonInHome.Api/PokemonInHome.Api.csproj
COPY src/ src/
RUN dotnet publish src/PokemonInHome.Api/PokemonInHome.Api.csproj -c Release -o /app --no-restore

FROM build AS bundle
RUN dotnet tool restore \
    && dotnet ef migrations bundle --project src/PokemonInHome.Infrastructure --startup-project src/PokemonInHome.Infrastructure \
       --configuration Release --output /efbundle

# The migration bundle: run it with --connection "<connection string>".
# It needs the ASP.NET Core framework, because Infrastructure uses it (health checks, hosted services).
FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled AS migrate
COPY --from=bundle /efbundle /efbundle
ENTRYPOINT ["/efbundle"]

# Chiseled: no shell, no package manager, and a non-root user by default (tip 27.01).
# It has no ICU and no time zone data: the API sets InvariantGlobalization. When you need
# time zones or cultures, use the 11.0-resolute-chiseled-extra image instead (tip 27.02).
# It has no curl either, so the orchestrator probes /health/live and /health/ready over HTTP.
FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled AS api
WORKDIR /app
COPY --from=build /app .
COPY --from=client /client/build wwwroot/
EXPOSE 8080
# Exec form: SIGTERM goes to dotnet, so the graceful shutdown runs (tip 18.09).
ENTRYPOINT ["dotnet", "PokemonInHome.Api.dll"]
