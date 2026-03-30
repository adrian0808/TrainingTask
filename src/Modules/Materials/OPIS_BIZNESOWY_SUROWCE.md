# Opis biznesowy modułu Surowce (Materials)

## 1. Kontekst i cel

Moduł **Surowce** odpowiada za katalog materiałów/surowców przyjmowanych w punkcie skupu. Definiuje, *co* można dostarczać i rozliczać (np. miedź, aluminium, stal, tworzywa). Jest samodzielnym kontekstem domenowym – nie zależy od Klientów ani Dostaw.

---

## 2. Słownik pojęć

| Pojęcie | Opis |
|--------|------|
| **Surowiec (Material)** | Typ materiału w katalogu – ma nazwę, kod, jednostkę miary oraz flagę aktywności. |
| **Kod surowca** | Unikalny identyfikator biznesowy (np. `CU-001`, `AL-002`). Używany do szybkiej identyfikacji i integracji. |
| **Jednostka miary** | W jakich jednostkach wyrażana jest ilość: kg, t (tona), szt. itd. |
| **Aktywny** | Tylko aktywne surowce są dostępne do wyboru przy rejestracji dostaw; nieaktywne pozostają w historii. |

---

## 3. Agregat: Material (Surowiec)

**Korzeń agregatu:** `Material` (Materials.Domain).

### 3.1 Atrybuty

| Atrybut | Typ | Wymagania |
|---------|-----|-----------|
| Id | Guid | Unikalny identyfikator (klucz agregatu). |
| Name | string | Nazwa surowca, nie pusta. |
| Code | string | Kod surowca, unikalny w systemie, nie pusty. |
| Unit | string | Jednostka miary (np. "kg", "t", "szt."), nie pusta. |
| IsActive | bool | Czy surowiec jest aktywny (domyślnie true). |

### 3.2 Value objects (propozycja)

- **MaterialCode** – kod surowca: nie pusty, opcjonalnie format (np. tylko znaki alfanumeryczne i `-`). Unikalność sprawdza aplikacja (repozytorium).
- **UnitOfMeasure** – jednostka miary: nie pusta, z z góry zdefiniowanej listy lub dowolny string (w zależności od wymagań).

Dla prostoty w pierwszej iteracji można trzymać `Code` i `Unit` jako zwykłe `string` z walidacją w konstruktorze (analogicznie do PESEL/Email u Klienta).

### 3.3 Reguły biznesowe

1. **Tworzenie**
   - Nazwa, kod i jednostka nie mogą być puste (po odcięciu białych znaków).
   - Kod musi być unikalny w systemie (sprawdzenie w repozytorium przed utworzeniem).
   - Nowy surowiec jest domyślnie aktywny (`IsActive = true`).

2. **Edycja**
   - Można zmieniać nazwę, jednostkę oraz flagę IsActive.
   - Kod po utworzeniu jest niezmienny (stabilny identyfikator biznesowy) – albo: dopuszczalna zmiana kodu z zachowaniem historii (do decyzji).

3. **Dezaktywacja (soft delete)**
   - Zamiast fizycznego usuwania: ustawienie `IsActive = false`.
   - Nieaktywne surowce nie pojawiają się na liście „do wyboru” przy nowych dostawach, ale pozostają w zapisach historycznych.

4. **Unikalność kodu**
   - Sprawdzana przy tworzeniu (Create) oraz ewentualnie przy aktualizacji (Update), jeśli kod będzie edytowalny.

---

## 4. Operacje (Use cases)

| Operacja | Opis | Wejście | Wyjście |
|----------|------|---------|---------|
| **Utwórz surowiec** | Dodanie nowego typu surowca do katalogu. | Name, Code, Unit | Id utworzonego surowca |
| **Aktualizuj surowiec** | Zmiana nazwy, jednostki lub flagi IsActive. | Id, Name, Unit, IsActive | – |
| **Oznacz jako nieaktywny** | Soft delete – ustawienie IsActive = false. | Id | – |
| **Pobierz surowiec po Id** | Szczegóły jednego surowca (np. do edycji / podglądu). | Id | DTO lub null |
| **Pobierz listę surowców** | Wszystkie lub tylko aktywne, do list rozwijanych i listingu. | (opcjonalnie: tylko aktywne) | Lista DTO |

---

## 5. Eventy domenowe (opcjonalnie)

W pierwszej iteracji moduł może być bez eventów. Jeśli w przyszłości inne moduły mają reagować na zmiany katalogu:

- **MaterialCreatedEvent** – po utworzeniu surowca (Id, Code, Name, Unit).
- **MaterialDeactivatedEvent** – po ustawieniu IsActive = false (Id, Code).

---

## 6. Warstwy i projekty (zgodnie z Customers)

| Warstwa | Projekt | Zawartość |
|---------|---------|-----------|
| **Domain** | Materials.Domain | Agregat `Material`, value objects (MaterialCode, UnitOfMeasure – lub string z walidacją), interfejs `IMaterialRepository`. |
| **Shared** | Materials.Shared | DTO: `MaterialDto` (Id, Name, Code, Unit, IsActive). Eventy: np. MaterialCreatedEvent, MaterialDeactivatedEvent (jeśli potrzebne). |
| **InternalShared** | Materials.InternalShared | Komendy: CreateMaterialCommand, UpdateMaterialCommand, DeactivateMaterialCommand (lub UpdateMaterialCommand z IsActive=false). Zapytania: GetMaterialByIdQuery, GetAllMaterialsQuery (z opcją OnlyActive). |
| **Application** | Materials.Application | Handlery komend i zapytań, mapowanie Material → MaterialDto (Mapster), endpointy Carter (CRUD). |
| **Infrastructure** | Materials.Infrastructure | Implementacja IMaterialRepository (EF Core + PostgreSQL), konfiguracja encji Material. |
| **Tests** | Materials.Tests | Testy jednostkowe domeny (Material), value objects, handlerów – xUnit, FluentAssertions, MaterialBuilder. |

---

## 7. API (Minimal / Carter)

- `GET /api/materials` – lista surowców (query: `?activeOnly=true/false`).
- `GET /api/materials/{id}` – surowiec po Id (404 gdy brak).
- `POST /api/materials` – utworzenie (body: Name, Code, Unit).
- `PUT /api/materials/{id}` – aktualizacja (body: Name, Unit, IsActive).
- `DELETE /api/materials/{id}` – soft delete (ustawienie IsActive = false); alternatywnie tylko PUT z IsActive=false.

---

## 8. Persystencja (EF Core)

- **Tabela:** `Materials` (lub `Materials_Materials` jeśli konwencja z prefiksem).
- **Kolumny:** Id (PK, Guid), Name, Code (unique index), Unit, IsActive, (opcjonalnie RowVersion/ConcurrencyToken).
- **Indeks:** unikalny na `Code`.

---

## 9. Kolejność implementacji

1. **Materials.Domain** – agregat `Material`, value objects (lub walidacja w konstruktorze), `IMaterialRepository`.
2. **Materials.Shared** – `MaterialDto`, ewentualnie eventy.
3. **Materials.InternalShared** – komendy i zapytania.
4. **Materials.Application** – handlery, Mapster config, Carter endpointy.
5. **Materials.Infrastructure** – repozytorium EF Core, rejestracja w DI.
6. **Materials.Tests** – testy jednostkowe (Material, handlery), MaterialBuilder.
7. Rejestracja modułu w `Program.cs` / `ServiceCollectionExtension` (jeśli używane).

---

## 10. Decyzje do potwierdzenia

- **Kod surowca** – czy po utworzeniu ma być nieedytowalny (rekomendowane), czy można go zmieniać?
- **Jednostka miary** – stała lista (enum/słownik) czy dowolny string z walidacją długości?
- **DELETE** – czy osobny endpoint DELETE (soft delete), czy tylko PUT z IsActive=false?
- **Eventy** – czy w pierwszej wersji w ogóle publikować MaterialCreated / MaterialDeactivated?

Po zatwierdzeniu powyższego opisu można przejść do implementacji krok po kroku według punktu 9.
