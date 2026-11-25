
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy solution and API project
COPY InventorySystem.slnx ./
COPY src/InventorySystem.API/InventorySystem.API.csproj src/InventorySystem.API/

# Restore dependencies
RUN dotnet restore src/InventorySystem.API/InventorySystem.API.csproj

# Copy source code
COPY src/ ./src/

# Publish application
RUN dotnet publish src/InventorySystem.API/InventorySystem.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore


# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080

ENTRYPOINT ["dotnet", "InventorySystem.API.dll"]
