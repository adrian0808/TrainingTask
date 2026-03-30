# TrainingTask — opis biznesowy

Aplikacja szkoleniowa symuluje **prosty system wspierający punkt skupu surowców wtórnych** (np. metale). Użytkownik pracuje na **kartotekach**: klientów, surowców i dostaw — w jednym miejscu, z spójnym modelem danych i integracją przez zdarzenia.

---

## Kontekst biznesowy

- **Punkt skupu** rejestruje **klientów** (dostawców), prowadzi **katalog surowców** oraz rejestruje **dostawy** (co, ile i kiedy dostarczono).
- Dane mogą być **aktualizowane**, dostawy **anulowane lub kończone**; klienci mogą być **ukrywani** (soft delete) i **przywracani** — zgodnie z typowymi wymaganiami „widoczności” w kartotece.

---

## Moduł: Klienci (Customers)

**Cel:** prowadzenie kartoteki osób/firm dostarczających materiał.

**Przykładowe dane:**

- imię, nazwisko  
- **PESEL** (walidacja formatu i sumy kontrolnej)  
- kontakt: telefon, e-mail  
- adres (ulica, miasto, kod pocztowy)  
- **licznik dostaw** — informacja pomocnicza (ile dostaw jest powiązanych z klientem w logice biznesowej; aktualizacja może następować w reakcji na zdarzenia z modułu dostaw)

**Funkcje:**

- lista z **paginacją**, sortowaniem i filtrowaniem po kolumnach  
- **dodawanie** klienta (formularz w dialogu)  
- **edycja**  
- **ukrycie** klienta (soft delete) / **przywrócenie** przy pokazaniu ukrytych  

---

## Moduł: Surowce (Materials)

**Cel:** katalog typów materiałów przyjmowanych w punkcie (np. miedź, stal).

**Przykładowe dane:**

- nazwa  
- **unikalny kod** biznesowy  
- **jednostka miary** (kg, tona, sztuka, m³, itd.)  
- flaga **aktywny / nieaktywny** (nieaktywny może być wyłączony z wyboru przy nowych dostawach)

**Funkcje:**

- lista / filtr widoku  
- **dodawanie** i **edycja** surowca  
- **dezaktywacja** (soft delete w sensie biznesowym)  

---

## Moduł: Dostawy (Deliveries)

**Cel:** rejestracja pojedynczej dostawy: **kto** dostarczył, **kiedy**, **jakie pozycje** (surowiec + ilość).

**Stany (przykładowo):**

- zarejestrowana  
- anulowana  
- zakończona  

**Funkcje:**

- lista dostaw z podstawowymi informacjami  
- **tworzenie** dostawy z wieloma pozycjami  
- **anulowanie**, **przywrócenie** (w ramach dozwolonych reguł), **zakończenie**  
- **szczegóły** wybranej dostawy  

Zmiany w dostawach mogą powodować **zdarzenia domenowe** konsumowane przez inne moduły (np. aktualizacja liczników u klienta lub ilości przyjętej u surowca) — realizowane asynchronicznie przez **kolejkę** (RabbitMQ) i **outbox**, aby nie tracić spójności przy awarii sieci.

---

## Integracja między modułami (z punktu widzenia biznesu)

- Utworzenie lub zmiana dostawy generuje **zdarzenia**, które inne moduły wykorzystują do utrzymania **spójnych podsumowań** (np. ile dostaw ma klient, ile łącznie przyjęto danego surowca).
- Użytkownik końcowy pracuje na **kartotekach**; szczegóły techniczne integracji są ukryte pod warstwą aplikacji.

---

## Dane startowe (demo)

Przy pierwszym uruchomieniu na **pustej bazie** (w wybranych środowiskach) aplikacja może wstawić **przykładowych klientów, surowce i dostawy**, aby od razu pokazać działanie list i formularzy — bez ręcznego wypełniania całej kartoteki.

---

## Uwaga szkoleniowa

Aplikacja celowo łączy **realistyczne reguły** (PESEL, unikalność kodu surowca, spójność dostaw) z **prostym UI** (Blazor), aby ćwiczyć architekturę modułową, walidację, persystencję i komunikację asynchroniczną — bez pełnego wdrożenia systemu ERP.

---

*Szczegóły techniczne: `TECHNICAL.md`. Uruchomienie i DBeaver: `README.md`.*
