# AdvancedProgrammingTechniques

Lab projects for the Advanced Programming Techniques course. Each application has its own directory with its configuration and `docker-compose.yml`. All projects are in a single solution, `AdvancedProgrammingTechniques.slnx`, and shared code lives in the `Shared` directory.

## Running all applications in Docker

```sh
cp ProductService/.env.dist ProductService/.env            # fill in the passwords
cp NotificationSystem/.env.dist NotificationSystem/.env    # fill in the passwords
cp ShoppingCart/.env.dist ShoppingCart/.env                # fill in the passwords
cp OrderService/.env.dist OrderService/.env                # fill in the passwords
docker compose up -d --build
```

The services are available through a reverse proxy (Caddy, configured in `.docker/caddy/Caddyfile`) at `*.localhost` addresses, which browsers and `curl` resolve to `127.0.0.1`. The proxy listens on port 80.

- ProductService: http://products.localhost
- ShoppingCart: http://cart.localhost
- OrderService: http://orders.localhost
- NotificationSystem: http://notifications.localhost
- Aspire Dashboard (logs, traces, metrics): http://dashboard.localhost
- Mailpit: http://mail.localhost
- ntfy: http://ntfy.localhost
- RabbitMQ: http://rabbitmq.localhost

The direct ports still work, e.g. ProductService http://localhost:8081, NotificationSystem http://localhost:8082, ShoppingCart http://localhost:8083, OrderService http://localhost:8084 and Aspire Dashboard http://localhost:18888.

For local development, start the dashboard on its own:

```sh
docker compose -f docker-compose.observability.yml up -d
```

Swagger and the Hangfire dashboard are available after setting `APP_ENVIRONMENT=Development` in `deploy.env`.
