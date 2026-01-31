FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY AuthService/AuthService.csproj ./AuthService/
RUN dotnet restore ./AuthService/AuthService.csproj

# Copy everything else and build
COPY AuthService/. ./AuthService/
WORKDIR /src/AuthService
RUN dotnet publish AuthService.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AuthService.dll"]