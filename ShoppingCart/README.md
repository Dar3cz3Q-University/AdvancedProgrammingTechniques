# ShoppingCart

Laboratorium 3: serwis koszyka zakupowego. Produkty pobiera z serwisu produktów (AdvancedApp) przez HTTP.

Wszystkie polecenia poniżej uruchamiaj w katalogu `ShoppingCart`.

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
dotnet ef migrations add <Nazwa> --project src/ShoppingCart.Infrastructure --startup-project src/ShoppingCart.Api
dotnet ef database update --project src/ShoppingCart.Infrastructure --startup-project src/ShoppingCart.Api
```
