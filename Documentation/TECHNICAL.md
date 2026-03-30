# TrainingTask — przewodnik techniczny

Dokument opisuje **technologie**, **strukturę rozwiązania**, **przepływ żądania** oraz kluczowe wzorce (CQRS, DDD, Outbox, itd.).

---

## 1. Stos technologiczny

| Warstwa | Technologie |
|--------|-------------|
| Runtime | **.NET 9**, **C#** |
| Host WWW | **ASP.NET Core** (minimal hosting), **Kestrel** |
| UI | **Blazor Server**, **Radzen Blazor** |
| API HTTP | **Carter** (minimal API / endpointy grupowane po modułach) |
| Mediacja | **MediatR** (komendy i zapytania) |
| Walidacja | **FluentValidation** + pipeline **ValidationBehavior** |
| ORM | **EF Core 9** + **Npgsql** (PostgreSQL) |
| Wiadomości | **MassTransit** + **RabbitMQ** |
| Dokumentacja API | **Swashbuckle** (Swagger / OpenAPI) |

---

## 2. Struktura repozytorium (logiczna)

```
TrainingTask/
├── src/
│   ├── Common/
│   │   ├── Common.Domain/          # encje bazowe, wyjątki domenowe, kontrakty outbox
│   │   ├── Common.Application/   # MediatR (behaviours), skanowanie assembly *.Application
│   │   └── Common.Infrastructure/  # np. odczyt connection string z appsettings
│   └── Modules/
│       ├── Customers/              # Customers.Domain | Application | Infrastructure | Shared | InternalShared | Tests
│       ├── Deliveries/
│       └── Materials/
└── TrainingTask/                 # host: Program.cs, Blazor, middleware, Outbox processor
```

- **Domain** — modele domenowe, interfejsy repozytoriów, value objecty, eventy wewnątrz modułu.
- **Application** — handlery MediatR, walidatory FluentValidation, endpointy Carter (`MapGroup`), konsumenci MassTransit.
- **Infrastructure** — `DbContext`, konfiguracje EF, implementacja repozytoriów, migracje, outbox (tabele w schemacie modułu).
- **Shared** — DTO udostępniane na granicy modułu (np. do API/UI).
- **InternalShared** — kontrakty wewnętrzne (komendy, eventy między modułami).
- **Host (`TrainingTask`)** — składa DI, mapuje pipeline, hostuje Blazor, uruchamia hosted services (np. outbox).

---

## 3. CQRS (uproszczenie)

- **Commands** — zmiana stanu (np. utworzenie klienta); zwracają np. `Guid` lub `Unit`.
- **Queries** — odczyt (np. lista klientów); zwracają DTO.
- W kodzie: interfejsy `ICommandHandler<,>`, `IQueryHandler<,>` w **Common.Application** mapują na **MediatR** `IRequest` / `IRequestHandler`.

Handlery żyją w projektach `*.Application` modułów.

---

## 4. DDD (uproszczenie)

- **Agregaty** (np. `Customer`, `Delivery`, `Material`) — spójna granica zmian; operacje przez metody domenowe, nie przez settery z UI.
- **Value objecty** (np. `Pesel`, `Email`) — niezmienialna walidacja w konstruktorze.
- **Repozytoria** — interfejs w Domain, implementacja w Infrastructure (EF).
- **Eventy domenowe** — zbierane na agregacie, zapisywane do **outbox** przy `SaveChanges` (patrz niżej).

---

## 5. FluentValidation i pipeline MediatR

1. Żądanie trafia do MediatR (`IMediator.Send`).
2. **`ValidationBehavior`** (Common.Application) uruchamia wszystkie `IValidator<TRequest>` dla danego typu żądania.
3. Przy błędach — rzucane jest **`ValidationException`** (FluentValidation).
4. Host przechwytuje wyjątki w **`ExceptionHandlingMiddleware`** (patrz sekcja 12) i zwraca JSON `{ "errors": [ { "property", "message" } ] }` oraz kod HTTP (np. 400).

---

## 6. Przepływ żądania HTTP (API)

1. **Carter** rejestruje trasy w modułach (`AddCustomers`, `AddDeliveries`, …).
2. Endpoint wywołuje **`IMediator.Send(command|query)`**.
3. Pipeline: walidacja → handler.
4. Handler używa **repozytorium** zarejestrowanego w DI.
5. Repozytorium zapisuje zmiany przez **`DbContext.SaveChangesAsync`** (wraz z outboxem).

Dla **Blazor Server** ten sam model: `HttpClient` woła **te same** ścieżki `/api/...` hosta.

---

## 7. EF Core i modułowa baza

- Jeden serwer PostgreSQL, jedna baza logiczna (`TrainingTask`), **osobne schematy** na moduł: np. `customer`, `delivery`, `materials`.
- Osobna historia migracji na kontekst: tabele `__CustomersMigrationsHistory`, `__DeliveriesMigrationsHistory`, `__MaterialsMigrationsHistory`.
- **Konfiguracja** encji przez `IEntityTypeConfiguration<>` w folderze `Persistence/Configurations`.

---

## 8. Outbox (transakcyjna publikacja eventów)

1. Agregat dodaje **event domenowy** (np. po utworzeniu klienta).
2. **`SaveChangesAsync`** w repozytorium: serializuje eventy do JSON i wstawia wiersze do tabeli **`OutboxMessages`** w schemacie modułu (np. `customer."OutboxMessages"`).
3. **Ta sama transakcja** co zmiana encji biznesowych — brak utraty eventu przy błędzie zapisu.
4. **`OutboxProcessorHostedService`** (host) okresowo odczytuje nieprzetworzone wpisy, publikuje do **RabbitMQ** (MassTransit), ustawia `ProcessedAt`.

Kolejność przetwarzania między modułami jest w kodzie procesora (np. Deliveries → Customers → Materials).

---

## 9. MassTransit i RabbitMQ

**Rola:** MassTransit to biblioteka abstrahująca transport wiadomości. W tym projekcie łączy aplikację z **RabbitMQ** (brokera kolejek): publikacja eventów z outboxu oraz **konsumenci** w modułach, którzy reagują na zdarzenia z innych modułów.

**Rejestracja (host, `Program.cs`):**

- `AddMassTransit` — dla każdego assembly zwróconego przez **`ApplicationAssemblyScanner.GetAssemblies()`** wywoływane jest **`AddConsumers(assembly)`**: MassTransit znajduje klasy implementujące `IConsumer<T>` (lub pochodne) w projektach `*.Application`.
- **`UsingRabbitMq`** — połączenie z brokerem: host z konfiguracji **`RabbitMQ:Host`** (domyślnie `localhost`), użytkownik/hasło z **`RabbitMQ:Username`** / **`RabbitMQ:Password`** (domyślnie `guest` / `guest`, zgodnie z Dockerem).
- **`ConfigureEndpoints(context)`** — MassTransit sam tworzy **kolejki i powiązania** pod zarejestrowanych konsumentów (nazewnictwo zależne od konwencji MT).

**Publikacja z kodu aplikacji:**

- Interfejs domenowy **`IEventPublisher`** jest w DI zaimplementowany jako **`MassTransitEventPublisher`**, który używa **`IPublishEndpoint.Publish`** — wiadomości trafiają na exchange/kolejki zgodnie z konfiguracją MassTransit.
- **`OutboxProcessorHostedService`** w tle odczytuje rekordy z tabel **`OutboxMessages`** i do publikacji używa tego samego **`IEventPublisher`** (czyli nadal MassTransit/RabbitMQ), zachowując spójność z outboxem opisaną w sekcji 8.

**Konsumenci:**

- Znajdują się w `*.Application` (np. reakcja modułu Customers na zdarzenie z modułu Deliveries).
- Bazowa klasa pomocnicza: **`EventConsumerBase`** — wspólne logowanie przy obsłudze wiadomości.

**Wymagania lokalne:** przy `dotnet run` broker RabbitMQ musi nasłuchiwać (np. kontener z `docker compose` na porcie **5672**). Panel zarządzania: zwykle **http://localhost:15672** (domyślnie `guest` / `guest`).

---

## 10. Carter

- Moduły implementują **`ICarterModule`** i w **`AddRoutes`** grupują endpointy (np. `MapGroup("/api/customers")`), wewnątrz wywołania **`IMediator.Send`**.
- Host wywołuje `AddCarter()` i skanuje assembly pod kątem modułów Cartera.

---

## 11. Blazor Server

- UI w **Razor** (`Pages/`, `Shared/`), komponenty **Radzen**.
- Połączenie z API przez **`HttpClient`** (ten sam proces — wywołanie HTTP do localhost lub względnego URL z `NavigationManager`).
- Błędy API: odczyt JSON z middleware; pomocniczo **`ApiErrorResponseParser`** wyciąga `errors[].message`.

---

## 12. Middleware błędów (`ExceptionHandlingMiddleware`)

**Gdzie w potoku:** w `Program.cs` middleware jest rejestrowane po **`UseHttpsRedirection`** i **`UseStaticFiles`**, a przed mapowaniem tras (**`MapCarter`**, Blazor itd.). Middleware owija w `try` cały dalszy potok: wyjątki rzucone w handlerach API (Carter/MediatR) propagują do tego middleware (o ile odpowiedź HTTP jeszcze się nie rozpoczęła).

**Zachowanie:**

- **`InvokeAsync`** — `try` / `catch` wokół `await _next(context)`; w `catch` wywoływane jest mapowanie na odpowiedź JSON.
- Jeśli **`Response.HasStarted`** — middleware **nie nadpisuje** odpowiedzi (unikanie uszkodzenia strumienia).

**Format odpowiedzi:** JSON z camelCase, postać:

`{ "errors": [ { "property": "...", "message": "..." } ] }`

**Mapowanie wyjątek → kod HTTP (skrót):**

| Wyjątek | HTTP |
|--------|------|
| `FluentValidation.ValidationException` | 400 — lista błędów z walidatora (`PropertyName` → `property`) |
| `EmptyValueException`, `InvalidFormatException` | 400 |
| `DuplicateValueException` | 409 Conflict |
| `EntityNotFoundException` | 404 |
| pozostałe | 500 — ogólny komunikat; wyjątek logowany jako błąd |

**Uwaga dla Blazor Server:** ten middleware dotyczy żądań HTTP przechodzących przez pipeline hosta (w tym wywołań **`HttpClient`** do `/api/...`). Błędy renderowania komponentów Razor lub wyjątki po rozpoczęciu odpowiedzi mogą **nie** przejść tą samą ścieżką — UI korzysta z **`ApiErrorResponseParser`** przy odczycie treści odpowiedzi API.

---

## 13. Narzędzia deweloperskie

| Narzędzie | Zastosowanie |
|-------------|----------------|
| `dotnet build` / `dotnet run` | build i uruchomienie hosta |
| `dotnet ef migrations add` / `database update` | migracje (z `--startup-project` wskazującym na host) |
| Docker Compose | Postgres + RabbitMQ (+ opcjonalnie cała aplikacja w profilu `full`) |
| Swagger UI | podgląd i test API w Development |
| DBeaver (lub inny klient SQL) | podgląd tabel i schematów PostgreSQL — zob. `README.md` (sekcja „Podgląd bazy w DBeaver”) |

---

## 14. Testy

Projekty `*.Tests` (xUnit, FluentAssertions w zależności od modułu) — testy domeny i handlerów.

---

*Ten dokument ma charakter szkoleniowy i może być rozszerzany razem z rozwojem kodu.*
