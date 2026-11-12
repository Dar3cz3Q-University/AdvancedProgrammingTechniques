FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props global.json .editorconfig ./
COPY Shared/src/ Shared/src/
COPY NotificationSystem/src/ NotificationSystem/src/
RUN dotnet publish NotificationSystem/src/NotificationSystem.Worker/NotificationSystem.Worker.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "NotificationSystem.Worker.dll"]
