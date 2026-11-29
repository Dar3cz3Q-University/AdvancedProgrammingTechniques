# ProductService

Laboratorium 1: API do zarządzania produktami z dynamiczną listą fraz zabronionych i historią zmian.

Laboratorium 3: rezerwacje produktów dla koszyka (`/api/v1/reservations`). Rezerwacja zdejmuje sztuki ze stanu (`Quantity`), zwolnienie je oddaje, a potwierdzenie przy zatwierdzeniu koszyka zostawia je zdjęte na stałe.

Wszystkie polecenia poniżej uruchamiaj w katalogu `ProductService`.

## Konfiguracja

Skopiuj szablon zmiennych i uzupełnij `POSTGRES_PASSWORD`:

```sh
cp .env.dist .env
```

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
dotnet ef migrations add <Nazwa> --project src/ProductService.Infrastructure --startup-project src/ProductService.Api
dotnet ef database update --project src/ProductService.Infrastructure --startup-project src/ProductService.Api
```

## Testy

Testy jednostkowe domeny nie potrzebują żadnej infrastruktury:

```sh
dotnet test --project tests/ProductService.Domain.UnitTests
```

Testy integracyjne uruchamiają API w pamięci i wysyłają do niego żądania HTTP przez klienta Refit. Bazę PostgreSQL dla testów tworzy Testcontainers, więc potrzebny jest działający Docker. W devcontainerze go nie ma, dlatego testy uruchamiaj na hoście albo w GitHub Actions.

```sh
dotnet test --project tests/ProductService.Api.IntegrationTests
```
