FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Estágio 1: Build da Aplicação
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia os arquivos de projeto e restaura as dependências primeiro para aproveitar o cache do Docker
COPY ["src/OrderService.Api/OrderService.Api.csproj", "src/OrderService.Api/"]
COPY ["src/OrderService.Application/OrderService.Application.csproj", "src/OrderService.Application/"]
COPY ["src/OrderService.Infrastructure/OrderService.Infrastructure.csproj", "src/OrderService.Infrastructure/"]
COPY ["src/OrderService.Domain/OrderService.Domain.csproj", "src/OrderService.Domain/"]
COPY ["tests/OrderService.Domain.Tests/OrderService.Domain.Tests.csproj", "tests/OrderService.Domain.Tests/"]
COPY ["tests/OrderService.Application.Tests/OrderService.Application.Tests.csproj", "tests/OrderService.Application.Tests/"]
COPY ["tests/OrderService.Api.Tests/OrderService.Api.Tests.csproj", "tests/OrderService.Api.Tests/"]
COPY ["OrderService.API.sln", "./"]
RUN dotnet restore "src/OrderService.Api/OrderService.Api.csproj"

# Copia todo o resto do código-fonte e Builda a aplicação
COPY . .
WORKDIR "/src/src/OrderService.Api"
RUN dotnet build "OrderService.Api.csproj" -c "$BUILD_CONFIGURATION" -o /app/build

# publica a aplicação
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR "/src/src/OrderService.Api"
RUN dotnet publish "OrderService.Api.csproj" -c "$BUILD_CONFIGURATION" -o /app/publish /p:UseAppHost=false

# Estágio 2: Imagem Final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "OrderService.Api.dll"]