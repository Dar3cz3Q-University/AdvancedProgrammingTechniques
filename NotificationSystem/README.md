# NotificationSystem

## Uruchomienie

W katalogu `NotificationSystem`:

```sh
cp .env.dist .env        # uzupełnij hasła
docker compose up -d     # na hoście
dotnet tool restore
dotnet ef database update --project src/NotificationSystem.Infrastructure --startup-project src/NotificationSystem.Api
```

Workery (osobno dla każdego kanału), w katalogu `src/NotificationSystem.Worker`:

```sh
dotnet run --launch-profile Email
dotnet run --launch-profile Push
```

API, w katalogu `src/NotificationSystem.Api`:

```sh
dotnet run
```

W VS Code te same aplikacje uruchamiają konfiguracje „NotificationSystem.Api (http)”, „NotificationSystem.Worker (email)” i „NotificationSystem.Worker (push)”.

- Swagger: http://localhost:5100/swagger
- Hangfire: http://localhost:5100/hangfire
- RabbitMQ: http://localhost:15672
- Mailpit: http://localhost:8025
- ntfy: http://localhost:8090
