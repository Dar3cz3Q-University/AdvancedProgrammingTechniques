FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props global.json .editorconfig ./
COPY Shared/src/ Shared/src/
COPY AdvancedApp/src/ AdvancedApp/src/
RUN dotnet publish AdvancedApp/src/AdvancedApp.Api/AdvancedApp.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "AdvancedApp.Api.dll"]
