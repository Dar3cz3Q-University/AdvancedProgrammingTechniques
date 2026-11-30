# AdvancedProgrammingTechniques

Projekty z laboratoriów z zaawansowanych technik programowania. Każda aplikacja ma własny katalog z konfiguracją i `docker-compose.yml`. Wszystkie projekty są w jednym rozwiązaniu `AdvancedProgrammingTechniques.slnx`, a kod wspólny w katalogu `Shared`.

## Uruchomienie wszystkich aplikacji w Dockerze

```sh
cp ProductService/.env.dist ProductService/.env            # uzupełnij hasła
cp NotificationSystem/.env.dist NotificationSystem/.env    # uzupełnij hasła
cp ShoppingCart/.env.dist ShoppingCart/.env                # uzupełnij hasła
cp OrderService/.env.dist OrderService/.env                # uzupełnij hasła
docker compose up -d --build
```

Usługi są dostępne przez reverse proxy (Caddy, konfiguracja w `.docker/caddy/Caddyfile`) pod adresami `*.localhost`, które przeglądarki i `curl` rozwiązują na `127.0.0.1`. Proxy nasłuchuje na porcie 80.

- ProductService: http://products.localhost
- ShoppingCart: http://cart.localhost
- OrderService: http://orders.localhost
- NotificationSystem: http://notifications.localhost
- Aspire Dashboard (logi, ślady, metryki): http://dashboard.localhost
- Mailpit: http://mail.localhost
- ntfy: http://ntfy.localhost
- RabbitMQ: http://rabbitmq.localhost

Bezpośrednie porty nadal działają, np. ProductService http://localhost:8081, NotificationSystem http://localhost:8082, ShoppingCart http://localhost:8083, OrderService http://localhost:8084 i Aspire Dashboard http://localhost:18888.

Przy pracy lokalnej dashboard uruchamia się osobno:

```sh
docker compose -f docker-compose.observability.yml up -d
```

Swagger i panel Hangfire są dostępne po ustawieniu `APP_ENVIRONMENT=Development` w pliku `deploy.env`.
