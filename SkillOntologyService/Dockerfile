FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SkillOntologyService/SkillOntologyService.csproj SkillOntologyService/
RUN dotnet restore SkillOntologyService/SkillOntologyService.csproj

COPY SkillOntologyService/ SkillOntologyService/
WORKDIR /src/SkillOntologyService
RUN dotnet publish SkillOntologyService.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SkillOntologyService.dll"]
