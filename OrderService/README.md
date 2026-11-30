# OrderService

Laboratorium 3: serwis zamówień, czyli domena zamówień oddzielona od koszyka. Nie wywołuje koszyka i nie jest przez niego wywoływany. Jedynym połączeniem jest zdarzenie `CartCheckedOut`, które koszyk publikuje w RabbitMQ po zatwierdzeniu.

Konsument `CartCheckedOutConsumer` odbiera zdarzenie z własnej, trwałej kolejki `order-service-cart-checked-out` i tworzy zamówienie z kopią pozycji koszyka (nazwa, cena, ilość). Zamówienie nie zależy więc od późniejszych zmian w koszyku ani w ProductService. Gdy OrderService nie działa, zdarzenia czekają w kolejce.

Jeden koszyk to zawsze jedno zamówienie. Broker może dostarczyć tę samą wiadomość ponownie, więc zamówienie dla koszyka, który już ma zamówienie, nie jest tworzone drugi raz. Gdy dwie kopie są przetwarzane równocześnie, unikalny indeks na `CartId` odrzuca drugi zapis, a ponowione polecenie znajduje zamówienie z pierwszego.

Po złożeniu zamówienia klient dostaje powiadomienie push przez NotificationSystem na topic ntfy równy swojemu `UserId`. Żeby je zobaczyć, zasubskrybuj topic, np. otwórz http://ntfy.localhost/{userId}. NotificationSystem wstrzymuje powiadomienia w ciszy nocnej (22:00–08:00), ale potwierdzenie zamówienia ma przyjść od razu, więc OrderService po utworzeniu powiadomienia wywołuje `send-now`.

Złożenie zamówienia i powiadomienie to dwa osobne kroki. Zamówienie zapamiętuje moment powiadomienia (`CustomerNotifiedAt`). Gdy NotificationSystem nie odpowiada, konsument zgłasza błąd i MassTransit ponawia wiadomość (5 razy co 5 sekund, potem kolejka `_error`). Przy ponowieniu zamówienie już istnieje, więc ponawiane jest tylko powiadomienie. Jeśli powiadomienie zostało wysłane, a nie udało się zapisać jego momentu, klient może dostać je dwa razy. To świadomy wybór: lepiej dwa razy niż wcale.

API (nagłówek `X-User-Id` jak w koszyku, każdy użytkownik widzi tylko swoje zamówienia):

| Endpoint | Opis |
|---|---|
| `GET /api/v1/orders` | zamówienia użytkownika, od najnowszego |
| `GET /api/v1/orders/{id}` | jedno zamówienie |

Wszystkie polecenia poniżej uruchamiaj w katalogu `OrderService`.

## Konfiguracja

Skopiuj szablon zmiennych i uzupełnij `POSTGRES_PASSWORD`:

```sh
cp .env.dist .env
```

`RABBITMQ_*` wskazują broker RabbitMQ współdzielony z NotificationSystem i koszykiem, więc `RABBITMQ_USER` i `RABBITMQ_PASSWORD` przepisz z `NotificationSystem/.env`. `NOTIFICATIONS_HOST` i `NOTIFICATIONS_PORT` wskazują API NotificationSystem (domyślnie w Dockerze na porcie 8082). W `docker compose up` z katalogu głównego OrderService łączy się z nim po nazwie usługi `notificationsystem-api`.

## Baza danych

PostgreSQL uruchamia się przez Docker Compose.

```sh
docker compose up -d     # start
docker compose down      # stop, dane zostają
docker compose down -v   # stop i usunięcie danych
```

Migracje:

```sh
dotnet tool restore
dotnet ef migrations add <Nazwa> --project src/OrderService.Infrastructure --startup-project src/OrderService.Api
dotnet ef database update --project src/OrderService.Infrastructure --startup-project src/OrderService.Api
```

## Testy

Testy jednostkowe domeny i warstwy aplikacji nie potrzebują żadnej infrastruktury. Przypadki użycia (złożenie zamówienia i powiadomienie klienta) są testowane z prostymi atrapami repozytorium, jednostki pracy i powiadomień.

```sh
dotnet test --project tests/OrderService.Domain.UnitTests
dotnet test --project tests/OrderService.Application.UnitTests
```

Testy integracyjne uruchamiają API w pamięci. PostgreSQL i RabbitMQ tworzy Testcontainers, a NotificationSystem zastępuje serwer WireMock. Testy publikują `CartCheckedOut` tak jak koszyk i sprawdzają zamówienia przez API, a powiadomienia przez żądania, które dotarły do WireMock. Potrzebny jest działający Docker, więc w devcontainerze testy nie zadziałają: uruchamiaj je na hoście albo w GitHub Actions.

```sh
dotnet test --project tests/OrderService.Api.IntegrationTests
```
