# ProductService

Lab 1: an API for managing products, with a dynamic list of forbidden phrases and a change history.

Lab 3: product reservations for the shopping cart (`/api/v1/reservations`). A reservation takes pieces out of stock (`Quantity`), releasing it puts them back, and confirming it when the cart is checked out keeps them out of stock for good.

Run all commands below in the `ProductService` directory.

## Configuration

Copy the variables template and fill in `POSTGRES_PASSWORD`:

```sh
cp .env.dist .env
```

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
dotnet ef migrations add <Name> --project src/ProductService.Infrastructure --startup-project src/ProductService.Api
dotnet ef database update --project src/ProductService.Infrastructure --startup-project src/ProductService.Api
```

## Tests

The domain unit tests need no infrastructure:

```sh
dotnet test --project tests/ProductService.Domain.UnitTests
```

The integration tests run the API in memory and send HTTP requests to it through a Refit client. Testcontainers creates the PostgreSQL database for the tests, so Docker must be running. The devcontainer has no Docker, so run these tests on the host or in GitHub Actions.

```sh
dotnet test --project tests/ProductService.Api.IntegrationTests
```
