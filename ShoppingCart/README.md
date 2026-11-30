# ShoppingCart

Laboratorium 3: serwis koszyka zakupowego. Produkty pobiera z serwisu produktów (ProductService) przez HTTP.

Dodanie produktu rezerwuje sztukę w ProductService, usunięcie ją zwalnia, a zatwierdzenie koszyka potwierdza rezerwację i publikuje w RabbitMQ zdarzenie `CartCheckedOut`, czyli żądanie zamówienia dla domeny zamówień. Koszyk niezmieniany przez 15 minut wygasa: job Hangfire uruchamiany co minutę zwalnia jego rezerwację i usuwa koszyk.

Analiza, gdzie umieścić blokadę produktów, jest w sekcji [Blokada produktów](#blokada-produktów-domena-koszyka-czy-domena-produktów).

Wszystkie polecenia poniżej uruchamiaj w katalogu `ShoppingCart`.

## Konfiguracja

Skopiuj szablon zmiennych i uzupełnij `POSTGRES_PASSWORD`:

```sh
cp .env.dist .env
```

`PRODUCTS_HOST` i `PRODUCTS_PORT` wskazują serwis produktów (ProductService). Domyślnie jest to API ProductService uruchomione w Dockerze na porcie 8081. W `docker compose up` z katalogu głównego koszyk łączy się z nim po nazwie usługi `productservice-api`.

`RABBITMQ_*` wskazują broker RabbitMQ współdzielony z NotificationSystem, więc `RABBITMQ_USER` i `RABBITMQ_PASSWORD` przepisz z `NotificationSystem/.env`. Broker uruchamia się razem z NotificationSystem.

Zdarzenie `CartCheckedOut` trafia najpierw do tabeli outboxa w bazie koszyka, w tej samej transakcji co zatwierdzenie koszyka, a MassTransit wysyła je do RabbitMQ dopiero po zapisie. Dzięki temu zatwierdzony koszyk zawsze ma swoje żądanie zamówienia, także gdy broker chwilowo nie działa.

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
dotnet ef migrations add <Nazwa> --project src/ShoppingCart.Infrastructure --startup-project src/ShoppingCart.Api
dotnet ef database update --project src/ShoppingCart.Infrastructure --startup-project src/ShoppingCart.Api
```

## Testy

Testy jednostkowe domeny i warstwy aplikacji nie potrzebują żadnej infrastruktury. Przypadki użycia (handlery poleceń) są testowane z prostymi atrapami portów (repozytorium, rezerwacje, zdarzenia, jednostka pracy), które zapisują kolejność wywołań. Testy pilnują więc też zasad z sekcji [Kompromisy](#kompromisy-i-jak-je-ograniczono), np. że checkout potwierdza rezerwację i publikuje zdarzenie przed zapisem.

```sh
dotnet test --project tests/ShoppingCart.Domain.UnitTests
dotnet test --project tests/ShoppingCart.Application.UnitTests
```

Testy integracyjne uruchamiają API w pamięci i wysyłają do niego żądania HTTP przez klienta Refit. Bazę PostgreSQL tworzy Testcontainers, a serwis produktów zastępuje serwer WireMock, więc ProductService nie musi działać. RabbitMQ też startuje z Testcontainers, a testy odbierają z niego zdarzenia `CartCheckedOut`. Potrzebny jest działający Docker. W devcontainerze go nie ma, dlatego testy uruchamiaj na hoście albo w GitHub Actions.

```sh
dotnet test --project tests/ShoppingCart.Api.IntegrationTests
```

## Blokada produktów: domena koszyka czy domena produktów

Wymaganie: produkt dodany do koszyka jest zablokowany, żeby nikt inny nie mógł go zarezerwować. Blokada wygasa po 15 minutach braku aktywności, a koszyk jest wtedy usuwany. Blokada oznacza zdjęcie sztuk ze stanu produktu (`Quantity`).

### Opcja A: blokada w domenie produktów (wybrana)

ProductService przechowuje rezerwacje. Każdy koszyk ma jedną rezerwację z pozycjami „produkt, liczba sztuk”, a zmiana rezerwacji zmienia `Product.Quantity` w tej samej transakcji. Koszyk tylko mówi, ile sztuk ma być zarezerwowanych.

| Endpoint ProductService | Kiedy wywołuje go koszyk |
|---|---|
| `PUT /api/v1/reservations/{cartId}/products/{productId}` z `{ "quantity": n }` | dodanie lub usunięcie sztuki; `n` to nowa liczba sztuk w koszyku |
| `POST /api/v1/reservations/{cartId}/confirm` | zatwierdzenie koszyka; sztuki zostają zdjęte ze stanu na stałe |
| `DELETE /api/v1/reservations/{cartId}` | wygaśnięcie koszyka; sztuki wracają na stan |

Zalety:
- **Jedno źródło prawdy o stanie magazynu.** `Quantity` to faktycznie dostępne sztuki, więc każdy klient ProductService (inny kanał sprzedaży, panel administracyjny) widzi blokady i nie sprzeda zablokowanego towaru.
- **Prosta i pewna współbieżność.** O ostatnią sztukę rywalizuje jeden wiersz produktu z tokenem wersji (`xmin`). Z równoległych rezerwacji wygrywa jedna, a reszta dostaje `Product.OutOfStock`. Stan nigdy nie spada poniżej zera (test `LastPieceReservedByManyAtOnce_GoesToExactlyOne`).
- **Blokada jest wiedzą o produkcie.** Zmienia dostępność towaru, więc żyje tam, gdzie dostępność jest liczona.

Wady:
- Koszyk zależy od działania ProductService przy każdej zmianie. Nie jest to nowa zależność, bo koszyk i tak pobiera stamtąd nazwę i cenę produktu.
- ProductService dostaje nową odpowiedzialność (agregat `Reservation`, trzy endpointy).
- Wygasanie wymaga współpracy dwóch serwisów: koszyk decyduje o wygaśnięciu, a ProductService zwalnia sztuki.

### Opcja B: blokada w domenie koszyka

Koszyk sam pilnuje blokad: dostępne sztuki to stan z ProductService pomniejszony o sztuki we wszystkich otwartych koszykach.

Zalety:
- ProductService pozostaje bez zmian.
- Wygaśnięcie blokady i usunięcie koszyka dzieje się w jednym serwisie i jednej transakcji.

Wady:
- **Dwie prawdy o stanie.** ProductService pokazuje stan bez blokad, więc inny kanał sprzedaży może sprzedać towar zablokowany w koszyku.
- **Trudniejsza współbieżność.** Koszyk musi rozstrzygać wyścig o ostatnią sztukę między wszystkimi koszykami we własnej bazie (dodatkowy wiersz lub blokada na produkt) i powielać dane o stanie magazynu.
- Nie spełnia założenia, że blokada zmniejsza `Quantity`.

### Porównanie

| Kryterium | A: domena produktów | B: domena koszyka |
|---|---|---|
| Stan widoczny dla innych kanałów sprzedaży | uwzględnia blokady | nie uwzględnia blokad |
| Wyścig o ostatnią sztukę | jeden wiersz, jedna transakcja | synchronizacja między koszykami w bazie koszyka |
| Zmiany w ProductService | agregat i trzy endpointy | brak |
| Wygasanie | dwa serwisy | jeden serwis |
| Działanie bez ProductService | brak zmian koszyka | możliwe przy zapamiętanym stanie |

### Decyzja

Wybrano **opcję A**. Najważniejszy argument to poprawność: tylko przy blokadzie w domenie produktów stan magazynu jest jeden dla wszystkich i nie da się sprzedać zablokowanego towaru. Dodatkowo rozstrzyganie wyścigu o ostatnią sztukę na jednym wierszu produktu jest prostsze i pewniejsze niż synchronizacja wszystkich koszyków. Koszt w postaci nowego API w ProductService jest jednorazowy, a zależność koszyka od ProductService już istniała.

### Kompromisy i jak je ograniczono

- **Ponowienia nie rezerwują podwójnie.** Komendy koszyka są ponawiane przy konflikcie współbieżności, dlatego rezerwacja **ustawia** liczbę sztuk zamiast ją zwiększać. Powtórzone `PUT` z tym samym `n` niczego nie zmienia, a `DELETE` i `confirm` też można bezpiecznie powtórzyć.
- **Kolejność operacji.** Koszyk najpierw sprawdza i zmienia swój stan w pamięci, potem rezerwuje w ProductService, a dopiero na końcu zapisuje się w bazie. Nieudana rezerwacja nie zmienia koszyka. Przy zatwierdzeniu `confirm` idzie przed zapisem, żeby zatwierdzony koszyk nigdy nie miał niepotwierdzonej rezerwacji.
- **Wygasanie przy awarii ProductService.** Wygasający koszyk jest najpierw oznaczany jako `Expired` i nie da się go już zmienić. Jeśli zwolnienie rezerwacji się nie uda, Hangfire ponawia job, a job cykliczny co minutę ponownie kolejkuje takie koszyki.
- **Ryzyko, które zostaje.** Gdy sam serwis koszyka nie działa, jego rezerwacje czekają na zwolnienie do jego powrotu. Można temu zapobiec, dodając w ProductService własne wygasanie rezerwacji (TTL). Świadomie tego nie zrobiono, bo byłby to drugi mechanizm wygasania i drugi harmonogram jobów.
