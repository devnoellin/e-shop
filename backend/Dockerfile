FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY EShop.sln ./
COPY src/EShop.Domain/EShop.Domain.csproj src/EShop.Domain/
COPY src/EShop.Application/EShop.Application.csproj src/EShop.Application/
COPY src/EShop.Infrastructure/EShop.Infrastructure.csproj src/EShop.Infrastructure/
COPY src/EShop.Api/EShop.Api.csproj src/EShop.Api/

RUN dotnet restore src/EShop.Api/EShop.Api.csproj

COPY src/ src/
RUN dotnet publish src/EShop.Api/EShop.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish ./
EXPOSE 8080

HEALTHCHECK --interval=15s --timeout=5s --start-period=15s --retries=3 \
    CMD curl -fsS http://127.0.0.1:8080/api/v1/health || exit 1

ENTRYPOINT ["dotnet", "EShop.Api.dll"]
