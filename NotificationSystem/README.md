# NotificationSystem

Laboratorium 2: system planowania i wysyłki powiadomień e-mail i push.

## Uruchomienie

```sh
cp .env.dist .env        # uzupełnij hasła
docker compose up -d     # na hoście
```

- RabbitMQ: http://localhost:15672
- Mailpit (odebrane e-maile): http://localhost:8025
- ntfy (powiadomienia push): http://localhost:8090
