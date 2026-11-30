# OrderService

Lab 3: the order service, i.e. the orders domain separated from the cart. It doesn't call the cart and isn't called by it. The only link is the `CartCheckedOut` event, which the cart publishes to RabbitMQ at checkout.

The `CartCheckedOutConsumer` receives the event from its own durable queue, `order-service-cart-checked-out`, and creates an order with a copy of the cart's items (name, price, quantity). The order therefore doesn't depend on later changes in the cart or in ProductService. When OrderService is down, the events wait in the queue.

One cart always becomes exactly one order. The broker may deliver the same message again, so no second order is created for a cart that already has one. When two copies are processed at the same time, the unique index on `CartId` rejects the second insert, and the retried command finds the order created by the first.

After an order is placed, the customer gets a push notification through NotificationSystem on the ntfy topic equal to their `UserId`. To see it, subscribe to the topic, e.g. open http://ntfy.localhost/{userId}. NotificationSystem holds notifications back during quiet hours (22:00–08:00), but an order confirmation should arrive right away, so OrderService calls `send-now` after creating the notification.

Placing the order and notifying the customer are two separate steps. The order records when the customer was notified (`CustomerNotifiedAt`). When NotificationSystem doesn't respond, the consumer fails and MassTransit retries the message (5 times, 5 seconds apart, then the `_error` queue). On a retry the order already exists, so only the notification is retried. If the notification was sent but saving its timestamp failed, the customer may get it twice. This is a deliberate choice: twice is better than never.

API (with the `X-User-Id` header, as in the cart; each user sees only their own orders):

| Endpoint | Description |
|---|---|
| `GET /api/v1/orders` | the user's orders, newest first |
| `GET /api/v1/orders/{id}` | a single order |

Run all commands below in the `OrderService` directory.

## Configuration

Copy the variables template and fill in `POSTGRES_PASSWORD`:

```sh
cp .env.dist .env
```

`RABBITMQ_*` point to the RabbitMQ broker shared with NotificationSystem and the cart, so copy `RABBITMQ_USER` and `RABBITMQ_PASSWORD` from `NotificationSystem/.env`. `NOTIFICATIONS_HOST` and `NOTIFICATIONS_PORT` point to the NotificationSystem API (by default in Docker on port 8082). With `docker compose up` from the root directory, OrderService connects to it by the service name `notificationsystem-api`.

## Database

PostgreSQL runs with Docker Compose.

```sh
docker compose up -d     # start
docker compose down      # stop, data is kept
docker compose down -v   # stop and delete data
```

Migrations:

```sh
dotnet tool restore
dotnet ef migrations add <Name> --project src/OrderService.Infrastructure --startup-project src/OrderService.Api
dotnet ef database update --project src/OrderService.Infrastructure --startup-project src/OrderService.Api
```

## Tests

The domain and application unit tests need no infrastructure. The use cases (placing an order and notifying the customer) are tested with simple fakes of the repository, the unit of work and the notifications.

```sh
dotnet test --project tests/OrderService.Domain.UnitTests
dotnet test --project tests/OrderService.Application.UnitTests
```

The integration tests run the API in memory. Testcontainers creates PostgreSQL and RabbitMQ, and a WireMock server stands in for NotificationSystem. The tests publish `CartCheckedOut` the way the cart does and check the orders through the API, and the notifications through the requests that reached WireMock. Docker must be running, so the tests won't work in the devcontainer: run them on the host or in GitHub Actions.

```sh
dotnet test --project tests/OrderService.Api.IntegrationTests
```
