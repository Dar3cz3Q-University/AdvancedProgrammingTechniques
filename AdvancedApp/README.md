# AdvancedApp

Laboratorium 1: API do zarządzania produktami z dynamiczną listą fraz zabronionych i historią zmian.

Wszystkie polecenia poniżej uruchamiaj w katalogu `AdvancedApp`.

## Konfiguracja

Skopiuj szablon zmiennych i uzupełnij `POSTGRES_PASSWORD`:

```sh
cp .env.dist .env
```

Plik `.env` nie trafia do repozytorium. Czytają go zarówno Docker Compose, jak i aplikacja. Zmienne ustawione w środowisku mają pierwszeństwo przed wartościami z pliku.

`POSTGRES_HOST` zależy od miejsca uruchomienia API: `host.docker.internal` w devcontainerze, `localhost` na hoście.

## Baza danych

PostgreSQL uruchamia się przez Docker Compose. Devcontainer nie ma Dockera, więc te polecenia wykonaj **na hoście**:

```sh
docker compose up -d     # start
docker compose down      # stop, dane zostają
docker compose down -v   # stop i usunięcie danych
```

Migracje:

```sh
dotnet tool restore
dotnet ef migrations add <Nazwa> --project src/AdvancedApp.Infrastructure --startup-project src/AdvancedApp.Api --output-dir Migrations
dotnet ef database update --project src/AdvancedApp.Infrastructure --startup-project src/AdvancedApp.Api
```

## Testy

Testy integracyjne uruchamiają API w pamięci i wysyłają do niego żądania HTTP przez klienta Refit. Bazę PostgreSQL dla testów tworzy Testcontainers, więc potrzebny jest działający Docker. W devcontainerze go nie ma, dlatego testy uruchamiaj na hoście albo w GitHub Actions.

```sh
dotnet test
```
