# ShoppingCart

Lab 3: the shopping cart service. It gets products from the product service (ProductService) over HTTP.

Adding a product reserves a piece in ProductService, removing it releases the piece, and checking the cart out confirms the reservation and publishes a `CartCheckedOut` event to RabbitMQ, which is the order request for the orders domain. A cart left unchanged for 15 minutes expires: a Hangfire job that runs every minute releases its reservation and deletes the cart.

The analysis of where the product lock belongs is in the [Product lock](#product-lock-cart-domain-or-product-domain) section.

Run all commands below in the `ShoppingCart` directory.

## Configuration

Copy the variables template and fill in `POSTGRES_PASSWORD`:

```sh
cp .env.dist .env
```

`PRODUCTS_HOST` and `PRODUCTS_PORT` point to the product service (ProductService). By default this is the ProductService API running in Docker on port 8081. With `docker compose up` from the root directory, the cart connects to it by the service name `productservice-api`.

`RABBITMQ_*` point to the RabbitMQ broker shared with NotificationSystem, so copy `RABBITMQ_USER` and `RABBITMQ_PASSWORD` from `NotificationSystem/.env`. The broker starts together with NotificationSystem.

The `CartCheckedOut` event first goes to an outbox table in the cart's database, in the same transaction as the checkout, and MassTransit sends it to RabbitMQ only after the save. This way a checked-out cart always has its order request, even when the broker is temporarily down.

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
dotnet ef migrations add <Name> --project src/ShoppingCart.Infrastructure --startup-project src/ShoppingCart.Api
dotnet ef database update --project src/ShoppingCart.Infrastructure --startup-project src/ShoppingCart.Api
```

## Tests

The domain and application unit tests need no infrastructure. The use cases (command handlers) are tested with simple fakes of the ports (repository, reservations, events, unit of work) that record the order of calls. The tests therefore also guard the rules from the [Trade-offs](#trade-offs-and-how-they-are-mitigated) section, e.g. that checkout confirms the reservation and publishes the event before saving.

```sh
dotnet test --project tests/ShoppingCart.Domain.UnitTests
dotnet test --project tests/ShoppingCart.Application.UnitTests
```

The integration tests run the API in memory and send HTTP requests to it through a Refit client. Testcontainers creates the PostgreSQL database, and a WireMock server stands in for the product service, so ProductService doesn't have to run. RabbitMQ also starts with Testcontainers, and the tests receive the `CartCheckedOut` events from it. Docker must be running. The devcontainer has no Docker, so run these tests on the host or in GitHub Actions.

```sh
dotnet test --project tests/ShoppingCart.Api.IntegrationTests
```

## Product lock: cart domain or product domain

Requirement: a product added to a cart is locked so that nobody else can reserve it. The lock expires after 15 minutes of inactivity, and the cart is then deleted. Locking means taking pieces out of the product's stock (`Quantity`).

### Option A: lock in the product domain (chosen)

ProductService stores the reservations. Each cart has one reservation with "product, number of pieces" lines, and changing the reservation changes `Product.Quantity` in the same transaction. The cart only says how many pieces should be reserved.

| ProductService endpoint | When the cart calls it |
|---|---|
| `PUT /api/v1/reservations/{cartId}/products/{productId}` with `{ "quantity": n }` | adding or removing a piece; `n` is the new number of pieces in the cart |
| `POST /api/v1/reservations/{cartId}/confirm` | checkout; the pieces stay out of stock for good |
| `DELETE /api/v1/reservations/{cartId}` | cart expiry; the pieces go back to stock |

Pros:
- **A single source of truth for stock.** `Quantity` is the number of pieces actually available, so every ProductService client (another sales channel, an admin panel) sees the locks and won't sell locked goods.
- **Simple and reliable concurrency.** Competing for the last piece comes down to a single product row with a version token (`xmin`). Of concurrent reservations, one wins and the rest get `Product.OutOfStock`. Stock never drops below zero (test `LastPieceReservedByManyAtOnce_GoesToExactlyOne`).
- **The lock is knowledge about the product.** It changes the availability of goods, so it lives where availability is calculated.

Cons:
- The cart depends on ProductService being up for every change. This is not a new dependency, since the cart already gets the product's name and price from there.
- ProductService gets a new responsibility (the `Reservation` aggregate and three endpoints).
- Expiry needs two services to cooperate: the cart decides to expire, and ProductService releases the pieces.

### Option B: lock in the cart domain

The cart keeps track of the locks itself: the available pieces are the ProductService stock minus the pieces in all open carts.

Pros:
- ProductService stays unchanged.
- Expiring the lock and deleting the cart happen in one service and one transaction.

Cons:
- **Two truths about stock.** ProductService shows stock without the locks, so another sales channel can sell goods locked in a cart.
- **Harder concurrency.** The cart has to resolve the race for the last piece between all carts in its own database (an extra row or a lock per product) and duplicate stock data.
- It doesn't meet the assumption that locking decreases `Quantity`.

### Comparison

| Criterion | A: product domain | B: cart domain |
|---|---|---|
| Stock seen by other sales channels | includes locks | doesn't include locks |
| Race for the last piece | one row, one transaction | synchronization between carts in the cart database |
| Changes in ProductService | aggregate and three endpoints | none |
| Expiry | two services | one service |
| Working without ProductService | no cart changes | possible with cached stock |

### Decision

**Option A** was chosen. The main argument is correctness: only with the lock in the product domain is there a single stock for everyone, so locked goods can't be sold. In addition, resolving the race for the last piece on a single product row is simpler and more reliable than synchronizing all carts. The cost of a new API in ProductService is a one-off, and the cart already depended on ProductService.

### Trade-offs and how they are mitigated

- **Retries don't reserve twice.** Cart commands are retried on a concurrency conflict, so a reservation **sets** the number of pieces instead of increasing it. A repeated `PUT` with the same `n` changes nothing, and `DELETE` and `confirm` are also safe to repeat.
- **Order of operations.** The cart first checks and changes its state in memory, then reserves in ProductService, and only then saves itself to the database. A failed reservation leaves the cart unchanged. At checkout, `confirm` goes before the save, so a checked-out cart never has an unconfirmed reservation.
- **Expiry when ProductService fails.** An expiring cart is first marked `Expired` and can no longer be changed. If releasing the reservation fails, Hangfire retries the job, and the recurring job re-enqueues such carts every minute.
- **The remaining risk.** When the cart service itself is down, its reservations wait to be released until it comes back. This could be prevented by adding a reservation expiry (TTL) in ProductService. That was deliberately not done, because it would be a second expiry mechanism and a second job schedule.
