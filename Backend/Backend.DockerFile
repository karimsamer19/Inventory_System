
# syntax=docker/dockerfile:1

# =========================
# Build Stage
# =========================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy solution
COPY InventorySystem.slnx ./

# Copy all project files first
COPY src/api/api.csproj src/api/

COPY src/BuildingBlocks/Application/BuildingBlocks.Application.csproj src/BuildingBlocks/Application/
COPY src/BuildingBlocks/Domain/BuildingBlocks.Domain.csproj src/BuildingBlocks/Domain/
COPY src/BuildingBlocks/Infrastructure/BuildingBlocks.Infrastructure.csproj src/BuildingBlocks/Infrastructure/

COPY src/Modules/ProductModule/Application/ProductModule.Application.csproj src/Modules/ProductModule/Application/
COPY src/Modules/ProductModule/Domain/ProductModule.Domain.csproj src/Modules/ProductModule/Domain/
COPY src/Modules/ProductModule/Infrastructure/ProductModule.Infrastructure.csproj src/Modules/ProductModule/Infrastructure/

COPY src/Modules/PurchaseModule/Application/PurchaseModule.Application.csproj src/Modules/PurchaseModule/Application/
COPY src/Modules/PurchaseModule/Domain/PurchaseModule.Domain.csproj src/Modules/PurchaseModule/Domain/
COPY src/Modules/PurchaseModule/Infrastructure/PurchaseModule.Infrastructure.csproj src/Modules/PurchaseModule/Infrastructure/

COPY src/Modules/SalesModule/Application/SalesModule.Application.csproj src/Modules/SalesModule/Application/
COPY src/Modules/SalesModule/Domain/SalesModule.Domain.csproj src/Modules/SalesModule/Domain/
COPY src/Modules/SalesModule/Infrastructure/SalesModule.Infrastructure.csproj src/Modules/SalesModule/Infrastructure/

COPY src/Modules/StockModule/Application/StockModule.Application.csproj src/Modules/StockModule/Application/
COPY src/Modules/StockModule/Domain/StockModule.Domain.csproj src/Modules/StockModule/Domain/
COPY src/Modules/StockModule/Infrastructure/StockModule.Infrastructure.csproj src/Modules/StockModule/Infrastructure/

COPY src/Modules/TransferModule/Application/TransferModule.Application.csproj src/Modules/TransferModule/Application/
COPY src/Modules/TransferModule/Domain/TransferModule.Domain.csproj src/Modules/TransferModule/Domain/
COPY src/Modules/TransferModule/Infrastructure/TransferModule.Infrastructure.csproj src/Modules/TransferModule/Infrastructure/

COPY src/Modules/UserModule/Application/UserModule.Application.csproj src/Modules/UserModule/Application/
COPY src/Modules/UserModule/Domain/UserModule.Domain.csproj src/Modules/UserModule/Domain/
COPY src/Modules/UserModule/Infrastructure/UserModule.Infrastructure.csproj src/Modules/UserModule/Infrastructure/

COPY src/Modules/WarehouseModule/Application/WarehouseModule.Application.csproj src/Modules/WarehouseModule/Application/
COPY src/Modules/WarehouseModule/Domain/WarehouseModule.Domain.csproj src/Modules/WarehouseModule/Domain/
COPY src/Modules/WarehouseModule/Infrastructure/WarehouseModule.Infrastructure.csproj src/Modules/WarehouseModule/Infrastructure/

# Restore dependencies with NuGet cache
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet restore src/api/api.csproj

# Copy source code after restore
COPY src/ ./src/

# Publish API
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish src/api/api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore


# =========================
# Runtime Stage
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080

ENTRYPOINT ["dotnet", "api.dll"]
