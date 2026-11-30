# NotificationSystem

## Running

In the `NotificationSystem` directory:

```sh
cp .env.dist .env        # fill in the passwords
docker compose up -d     # on the host
dotnet tool restore
dotnet ef database update --project src/NotificationSystem.Infrastructure --startup-project src/NotificationSystem.Api
```

The workers (one per channel), in the `src/NotificationSystem.Worker` directory:

```sh
dotnet run --launch-profile Email
dotnet run --launch-profile Push
```

The API, in the `src/NotificationSystem.Api` directory:

```sh
dotnet run
```

In VS Code, the same applications are started by the "NotificationSystem.Api (http)", "NotificationSystem.Worker (email)" and "NotificationSystem.Worker (push)" configurations.

- Swagger: http://localhost:5100/swagger
- Hangfire: http://localhost:5100/hangfire
- RabbitMQ: http://localhost:15672
- Mailpit: http://localhost:8025
- ntfy: http://localhost:8090
