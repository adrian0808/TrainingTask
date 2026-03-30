# TrainingTask – API punktu skupu

Modularny monolit: moduły Customers, Materials, Deliveries. REST API z CQRS (MediatR), FluentValidation, MassTransit/RabbitMQ, interfejs Blazor Server.

---

## Wymagania

- **.NET SDK 9** (`dotnet --version`)
- **Docker Desktop** (zalecane dla PostgreSQL i RabbitMQ) **albo** ręcznie: **PostgreSQL 16+** oraz **RabbitMQ 3** z portami jak w `docker-compose.yml`

---

## Dokumentacja dodatkowa

| Plik | Treść |
|------|--------|
| `docs/TECHNICAL.md` | Architektura, middleware, MassTransit, EF, Carter |
| `docs/BUSINESS.md` | Kontekst biznesowy punktu skupu |

---

## 1. Uruchomienie aplikacji

Polecenia `docker compose` uruchamiaj z **katalogu z plikiem `docker-compose.yml`** (ten sam folder co `TrainingTask.sln` i `src/`). Poniżej: **Opcja A** — host lokalnie (`dotnet run`), baza i kolejka w Dockerze; **Opcja B** — cały stos w kontenerach.

### Opcja A: Aplikacja lokalnie + PostgreSQL i RabbitMQ w Dockerze (zalecane)

1. Uruchom **Docker Desktop**.
2. Uruchom kontenery (wystarczą Postgres i RabbitMQ — usługa `app` jest w profilu `full` i nie startuje przy zwykłym `up`):

   ```bash
   docker compose up -d
   ```

   Równoważnie możesz wskazać tylko bazy:

   ```bash
   docker compose up -d postgres rabbitmq
   ```

   Uruchomi to **PostgreSQL** (`localhost:5432`, użytkownik/hasło/baza: `postgres` / `postgres` / `TrainingTask`) oraz **RabbitMQ** (AMQP `5672`, panel **http://localhost:15672**, login/hasło: `guest` / `guest`).

   > Kontener aplikacji (`app`) startuje dopiero z `--profile full` — do pracy szkoleniowej wystarczy host uruchomiony lokalnie przez `dotnet run` oraz baza i kolejka z compose.

3. (Opcjonalnie) `docker compose ps` — oczekiwany stan: `Up` dla `postgres` i `rabbitmq`.

4. Uruchom host aplikacji. Z katalogu z plikiem `.sln`:

   ```bash
   dotnet run --project TrainingTask/TrainingTask.csproj
   ```

   Albo wejdź do podfolderu projektu hosta i uruchom:

   ```bash
   cd TrainingTask
   dotnet run
   ```

5. W przeglądarce (domyślne porty z profilu **https** w `launchSettings.json` hosta):

   - **HTTPS:** `https://localhost:7250`
   - **HTTP:** `http://localhost:5157`
   - W środowisku **Development** dostępny jest **Swagger** (ścieżka w `Program.cs`; często `/swagger`).

### Opcja B: Cały stos w Dockerze

1. Uruchom Docker Desktop.
2. Uruchom wszystkie usługi (aplikacja + PostgreSQL + RabbitMQ):

   ```bash
   docker compose --profile full up -d
   ```

3. Pierwszy build obrazu aplikacji może zająć kilka minut.
4. W przeglądarce: **Swagger** i API pod **http://localhost:8080** (np. `http://localhost:8080/swagger`).

### Connection string

Host domyślnie czyta `ConnectionStrings:DefaultConnection` z `TrainingTask/appsettings.json` — wartość jest zgodna z kontenerem Postgres z compose. Inne dane: zmień wpis lub ustaw zmienną środowiskową `ConnectionStrings__DefaultConnection`. Pełna tabela kluczy: sekcja [Konfiguracja](#4-konfiguracja).

### RabbitMQ (Development)

W `appsettings.Development.json` host RabbitMQ to zwykle `localhost` z poświadczeniami `guest` — zgodne z kontenerem z compose.

### Podgląd bazy w DBeaver

[DBeaver](https://dbeaver.io/) (np. **Community**) to darmowy klient SQL — wygodny do sprawdzania danych i schematu.

1. **Database → New Database Connection** → **PostgreSQL** → **Next**.
2. Ustawienia (zgodne z domyślnym Dockerem / `appsettings.json`): **Host** `localhost`, **Port** `5432`, **Database** `TrainingTask`, **Username** `postgres`, **Password** `postgres`.
3. **Test Connection** (pierwszy raz: pobranie sterowników JDBC — zaakceptuj), potem **Finish**.

**Gdzie są tabele:** EF Core używa **osobnych schematów**, nie tylko `public`. W drzewie rozwiń **Schemas**, m.in.:

- **`customer`** — m.in. `Customers`, `OutboxMessages`
- **`delivery`** — dostawy i outbox modułu Deliveries
- **`materials`** — surowce i outbox modułu Materials

Tabele historii migracji mają nazwy w stylu `__CustomersMigrationsHistory`. Pusty schemat **`public`** przy danych w modułach jest normalny. Upewnij się, że łączysz się do tej samej instancji Postgresa co aplikacja (np. ten sam port co w compose).

### Middleware i MassTransit (skrót)

- **`ExceptionHandlingMiddleware`** — dla wywołań API mapuje wyjątki na JSON z listą błędów i odpowiedni kod HTTP. Szczegóły: `docs/TECHNICAL.md` (sekcja 12).
- **MassTransit + RabbitMQ** — integracja modułów przez kolejkę; konsumenci w `*.Application`, publikacja z outboxu przez `IEventPublisher`. Bez działającego RabbitMQ na `localhost:5672` ta część nie zadziała. Opis: `docs/TECHNICAL.md` (sekcje 8 i 9).

### Migracje EF i dane demonstracyjne

Przy `ASPNETCORE_ENVIRONMENT=Development` (lub `Docker`) host przy starcie stara się zastosować **migracje** dla modułów (Customers, Deliveries, Materials) — wymagane jest działające połączenie z PostgreSQL.

Ręcznie (dostosuj ścieżki do swojej maszyny):

```bash
dotnet ef database update --project src/Modules/Customers/Customers.Infrastructure/Customers.Infrastructure.csproj --startup-project TrainingTask/TrainingTask.csproj --context CustomersDbContext
```

Analogicznie: `DeliveriesDbContext`, `MaterialsDbContext`.

Przy **pustej** tabeli surowców, w **Development** / **Docker**, host może **jednorazowo** zaseedować przykładowe dane — logika w `DemoDataSeedingExtensions` w projekcie hosta.

---

## 2. Używanie API

### Swagger UI

1. Otwórz Swagger (adres z sekcji uruchomienia).
2. Rozwiń endpoint (np. `POST /api/customers`).
3. **Try it out** → uzupełnij body → **Execute**.

### Endpointy

#### Customers (`/api/customers`)

| Metoda | Endpoint | Opis |
|--------|----------|------|
| GET | `/` | Lista wszystkich klientów |
| GET | `/{id}` | Klient po ID |
| POST | `/` | Utworzenie klienta |
| PUT | `/{id}` | Aktualizacja klienta |
| DELETE | `/{id}` | Usunięcie (soft delete) |

**Przykład POST – utworzenie klienta:**

```json
{
  "firstName": "Jan",
  "lastName": "Kowalski",
  "pesel": "44051401359",
  "phoneNumber": "123456789",
  "street": "ul. Testowa 1",
  "city": "Warszawa",
  "postalCode": "00-001",
  "email": "jan.kowalski@example.com"
}
```

#### Materials (`/api/materials`)

| Metoda | Endpoint | Opis |
|--------|----------|------|
| GET | `/units` | Lista jednostek miary (Kg, Ton, Szt, M3) |
| GET | `/` | Lista surowców (parametr `activeOnly`) |
| GET | `/{id}` | Surowiec po ID |
| POST | `/` | Utworzenie surowca |
| PUT | `/{id}` | Aktualizacja surowca |
| DELETE | `/{id}` | Dezaktywacja (soft delete) |

**Przykład POST – utworzenie surowca:**

```json
{
  "name": "Miedź",
  "code": "CU-001",
  "unit": "Kg"
}
```

#### Deliveries (`/api/deliveries`)

| Metoda | Endpoint | Opis |
|--------|----------|------|
| GET | `/statuses` | Lista statusów dostaw |
| GET | `/` | Lista dostaw (parametr `status`) |
| GET | `/{id}` | Dostawa po ID |
| POST | `/` | Utworzenie dostawy |
| PUT | `/{id}` | Aktualizacja dostawy |
| DELETE | `/{id}` | Anulowanie dostawy |

**Przykład POST – utworzenie dostawy:**

```json
{
  "customerId": "00000000-0000-0000-0000-000000000001",
  "deliveryDate": "2025-03-15T10:00:00Z",
  "items": [
    {
      "materialId": "00000000-0000-0000-0000-000000000002",
      "quantity": 100.5
    }
  ]
}
```

### Format błędów

Odpowiedzi błędów API mają ujednolicony format:

```json
{
  "errors": [
    {
      "property": "FirstName",
      "message": "Imię jest wymagane."
    }
  ]
}
```

| Kod HTTP | Znaczenie |
|----------|-----------|
| 400 | Błąd walidacji |
| 404 | Nie znaleziono encji |
| 409 | Konflikt (np. duplikat PESEL/kodu) |

---

## 3. Monitorowanie

### Logi aplikacji

- **Lokalnie:** konsola, w której uruchomiono `dotnet run`.
- **Docker (profil `full`):** `docker logs trainingtask-app -f` (`-f` — na żywo).

### RabbitMQ Management UI

1. **http://localhost:15672**
2. `guest` / `guest`
3. M.in. **Queues**, **Connections**, **Exchanges**

### Docker — status i logi

```bash
docker compose ps
```

```bash
docker logs trainingtask-postgres -f
docker logs trainingtask-rabbitmq -f
docker logs trainingtask-app -f
```

### Zasoby kontenerów

```bash
docker stats
```

---

## 4. Konfiguracja

### appsettings.json (host `TrainingTask`)

| Klucz | Opis | Domyślnie |
|-------|------|-----------|
| `ConnectionStrings:DefaultConnection` | PostgreSQL | `Host=localhost;Port=5432;Database=TrainingTask;Username=postgres;Password=postgres` |
| `RabbitMQ:Host` | Host RabbitMQ | `localhost` |
| `RabbitMQ:Username` | Użytkownik | `guest` |
| `RabbitMQ:Password` | Hasło | `guest` |

### appsettings.Development.json

Nadpisuje ustawienia w środowisku Development.

### appsettings.Docker.json

Przy `ASPNETCORE_ENVIRONMENT=Docker` (aplikacja w kontenerze): hosty `postgres` / `rabbitmq` zamiast `localhost`.

---

## 5. Zatrzymywanie i czyszczenie

```bash
docker compose down
```

Usunięcie wolumenów z danymi:

```bash
docker compose down -v
```

---

## 6. Rozwiązywanie problemów

| Problem | Co sprawdzić |
|---------|----------------|
| Brak połączenia z bazą | `docker compose ps`, czy Postgres jest `Up`; czy port **5432** jest wolny i to ta sama instancja co w `ConnectionStrings` |
| Migracje nie działają | PostgreSQL na `localhost:5432`; connection string; w logach komunikaty o migracjach |
| Pusta lista mimo danych w DB | W DBeaverze / zapytaniach: schematy **`customer`**, **`delivery`**, **`materials`** — nie tylko `public` |
| MassTransit / kolejka | RabbitMQ na **localhost:5672**; panel **15672**; kontener `rabbitmq` |
| Port zajęty (5432, 5672, 8080) | Zmiana mapowania portów w `docker-compose.yml` (np. `"15432:5432"`) |
| Blokada plików przy buildzie | Zatrzymaj uruchomioną instancję aplikacji i zbuduj ponownie |

**Szczegóły:** `docker ps`, `netstat` (Windows: `netstat -an | findstr 5432`).

---

## 7. Testy jednostkowe

Z katalogu z plikiem rozwiązania:

```bash
dotnet test
```

---

*Projekt ma charakter szkoleniowy.*
