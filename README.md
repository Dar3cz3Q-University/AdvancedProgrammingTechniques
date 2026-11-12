# AdvancedProgrammingTechniques

Projekty z laboratoriów z zaawansowanych technik programowania. Każda aplikacja ma własny katalog z konfiguracją i `docker-compose.yml`. Wszystkie projekty są w jednym rozwiązaniu `AdvancedProgrammingTechniques.slnx`, a kod wspólny w katalogu `Shared`.

## Uruchomienie wszystkich aplikacji w Dockerze

```sh
cp AdvancedApp/.env.dist AdvancedApp/.env                  # uzupełnij hasła
cp NotificationSystem/.env.dist NotificationSystem/.env    # uzupełnij hasła
docker compose up -d --build
```

- AdvancedApp: http://localhost:8081
- NotificationSystem: http://localhost:8082

Swagger i panel Hangfire są dostępne po ustawieniu `APP_ENVIRONMENT=Development` w pliku `deploy.env`.
