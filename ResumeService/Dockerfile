FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ResumeService/ResumeService.csproj ./ResumeService/
RUN dotnet restore ./ResumeService/ResumeService.csproj
COPY ResumeService/. ./ResumeService/
WORKDIR /src/ResumeService
RUN dotnet publish ResumeService.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ResumeService.dll"]