FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "Directory.Packages.props"]
COPY ["src/Hosts/NativeBench.Hosts.Api/NativeBench.Hosts.Api.csproj", "src/Hosts/NativeBench.Hosts.Api/"]
COPY ["src/Infrastructure/NativeBench.Infrastructure.ComponentRegistrar/NativeBench.Infrastructure.ComponentRegistrar.csproj", "src/Infrastructure/NativeBench.Infrastructure.ComponentRegistrar/"]
COPY ["src/Infrastructure/NativeBench.Infrastructure.DataAccess/NativeBench.Infrastructure.DataAccess.csproj", "src/Infrastructure/NativeBench.Infrastructure.DataAccess/"]
COPY ["src/Domain/NativeBench.Domain/NativeBench.Domain.csproj", "src/Domain/NativeBench.Domain/"]
COPY ["src/Contracts/NativeBench.Contracts/NativeBench.Contracts.csproj", "src/Contracts/NativeBench.Contracts/"]
COPY ["src/Applications/NativeBench.Applications.Handlers/NativeBench.Applications.Handlers.csproj", "src/Applications/NativeBench.Applications.Handlers/"]
COPY ["src/Applications/NativeBench.Application/NativeBench.Application.csproj", "src/Applications/NativeBench.Application/"]
COPY ["src/Infrastructure/NativeBench.Infrastructure/NativeBench.Infrastructure.csproj", "src/Infrastructure/NativeBench.Infrastructure/"]
RUN dotnet restore "src/Hosts/NativeBench.Hosts.Api/NativeBench.Hosts.Api.csproj"
COPY . .
WORKDIR "/src/src/Hosts/NativeBench.Hosts.Api"
RUN dotnet build "./NativeBench.Hosts.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./NativeBench.Hosts.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NativeBench.Hosts.Api.dll"]
