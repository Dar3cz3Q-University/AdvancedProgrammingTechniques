# AdvancedProgrammingTechniques

Projekty z laboratoriów z zaawansowanych technik programowania. Każda aplikacja ma własny katalog z konfiguracją i `docker-compose.yml`. Wszystkie projekty są w jednym rozwiązaniu `AdvancedProgrammingTechniques.slnx`, a kod wspólny w katalogu `Shared`.

## Uruchomienie wszystkich aplikacji w Dockerze

```sh
cp ProductService/.env.dist ProductService/.env                  # uzupełnij hasła
cp NotificationSystem/.env.dist NotificationSystem/.env    # uzupełnij hasła
cp ShoppingCart/.env.dist ShoppingCart/.env                # uzupełnij hasła
docker compose up -d --build
```

- ProductService: http://localhost:8081
- NotificationSystem: http://localhost:8082
- ShoppingCart: http://localhost:8083
- Aspire Dashboard (logi, ślady, metryki): http://localhost:18888

Przy pracy lokalnej dashboard uruchamia się osobno:

```sh
docker compose -f docker-compose.observability.yml up -d
```

Swagger i panel Hangfire są dostępne po ustawieniu `APP_ENVIRONMENT=Development` w pliku `deploy.env`.
