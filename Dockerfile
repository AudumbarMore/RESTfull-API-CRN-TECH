# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copy solution and restore dependencies
COPY *.sln .
COPY src/ProductAPI.Domain/*.csproj src/ProductAPI.Domain/
COPY src/ProductAPI.Application/*.csproj src/ProductAPI.Application/
COPY src/ProductAPI.Infrastructure/*.csproj src/ProductAPI.Infrastructure/
COPY src/ProductAPI.API/*.csproj src/ProductAPI.API/
COPY tests/ProductAPI.UnitTests/*.csproj tests/ProductAPI.UnitTests/
COPY tests/ProductAPI.IntegrationTests/*.csproj tests/ProductAPI.IntegrationTests/
RUN dotnet restore

# Copy everything else and build
COPY . .
WORKDIR /app/src/ProductAPI.API
RUN dotnet publish -c Release -o /app/out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

# Expose ports
EXPOSE 80
EXPOSE 443

ENTRYPOINT ["dotnet", "ProductAPI.API.dll"]
