FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy central package management & build props
COPY Directory.Build.props ./
COPY Directory.Packages.props ./

# Copy all .csproj files to enable restore caching
COPY Common/AppSetting/AppSetting.csproj Common/AppSetting/
COPY Common/Core/Core.csproj Common/Core/
COPY Common/CoreLogger/CoreLogger.csproj Common/CoreLogger/
COPY Common/MassTransitPublisher/MassTransitPublisher.csproj Common/MassTransitPublisher/
COPY Common/RedisCache/RedisCache.csproj Common/RedisCache/
COPY Shared/WSS.Shared/WSS.Shared.csproj Shared/WSS.Shared/
COPY Management/SystemManagement/SystemManagement.Domains/SystemManagement.Domains.csproj Management/SystemManagement/SystemManagement.Domains/
COPY Management/SystemManagement/SystemManagement.DataAccess/SystemManagement.DataAccess.csproj Management/SystemManagement/SystemManagement.DataAccess/
COPY Management/SystemManagement/SystemManagement.API/SystemManagement.API.csproj Management/SystemManagement/SystemManagement.API/

RUN dotnet restore Management/SystemManagement/SystemManagement.API/SystemManagement.API.csproj

# Copy source and build
COPY Common/ Common/
COPY Shared/ Shared/
COPY Management/SystemManagement/ Management/SystemManagement/

WORKDIR /src/Management/SystemManagement/SystemManagement.API
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "SystemManagement.API.dll"]
