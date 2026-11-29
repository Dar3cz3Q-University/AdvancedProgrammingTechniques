FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props global.json .editorconfig ./
COPY Shared/src/ Shared/src/
COPY ProductService/src/ProductService.Contracts/ ProductService/src/ProductService.Contracts/
COPY ShoppingCart/src/ ShoppingCart/src/
RUN dotnet publish ShoppingCart/src/ShoppingCart.Api/ShoppingCart.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "ShoppingCart.Api.dll"]
