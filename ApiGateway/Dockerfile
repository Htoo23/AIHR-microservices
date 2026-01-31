FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ApiGateway/ApiGateway.csproj ApiGateway/
COPY ApiGateway/NuGet.Config ApiGateway/

RUN dotnet restore ApiGateway/ApiGateway.csproj --configfile ApiGateway/NuGet.Config

COPY ApiGateway/ ApiGateway/
WORKDIR /src/ApiGateway

RUN dotnet publish ApiGateway.csproj -c Release -o /app/publish \
    --configfile /src/ApiGateway/NuGet.Config \
    -p:RestoreFallbackFolders=
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiGateway.dll"]
