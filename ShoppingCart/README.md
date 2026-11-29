# ShoppingCart

Laboratorium 3: serwis koszyka zakupowego. Produkty pobiera z serwisu produktów (ProductService) przez HTTP.

Wszystkie polecenia poniżej uruchamiaj w katalogu `ShoppingCart`.

## Konfiguracja

Skopiuj szablon zmiennych i uzupełnij `POSTGRES_PASSWORD`:

```sh
cp .env.dist .env
```

`PRODUCTS_HOST` i `PRODUCTS_PORT` wskazują serwis produktów (ProductService). Domyślnie jest to API ProductService uruchomione w Dockerze na porcie 8081. W `docker compose up` z katalogu głównego koszyk łączy się z nim po nazwie usługi `productservice-api`.

## Baza danych

PostgreSQL uruchamia się przez Docker Compose.

```sh
docker compose up -d     # start
docker compose down      # stop, dane zostają
docker compose down -v   # stop i usunięcie danych
```

Migracje:

```sh
dotnet tool restore
dotnet ef migrations add <Nazwa> --project src/ShoppingCart.Infrastructure --startup-project src/ShoppingCart.Api
dotnet ef database update --project src/ShoppingCart.Infrastructure --startup-project src/ShoppingCart.Api
```

## Testy

Testy jednostkowe domeny i warstwy aplikacji nie potrzebują żadnej infrastruktury:

```sh
dotnet test --project tests/ShoppingCart.Domain.UnitTests
dotnet test --project tests/ShoppingCart.Application.UnitTests
```

Testy integracyjne uruchamiają API w pamięci i wysyłają do niego żądania HTTP przez klienta Refit. Bazę PostgreSQL tworzy Testcontainers, a serwis produktów zastępuje serwer WireMock, więc ProductService nie musi działać. Potrzebny jest działający Docker. W devcontainerze go nie ma, dlatego testy uruchamiaj na hoście albo w GitHub Actions.

```sh
dotnet test --project tests/ShoppingCart.Api.IntegrationTests
```
