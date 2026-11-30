FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props global.json .editorconfig ./
COPY Shared/src/ Shared/src/
COPY NotificationSystem/src/NotificationSystem.Contracts/ NotificationSystem/src/NotificationSystem.Contracts/
COPY ShoppingCart/src/ShoppingCart.Contracts/ ShoppingCart/src/ShoppingCart.Contracts/
COPY OrderService/src/ OrderService/src/
RUN dotnet publish OrderService/src/OrderService.Api/OrderService.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "OrderService.Api.dll"]
