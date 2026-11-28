# Wzorzec projektowy: Stan (State)

## 1. Wybrany wzorzec

**Stan (State)**, wzorzec z katalogu Refactoring.Guru ([opis wzorca](https://refactoring.guru/pl/design-patterns/state)). Pozwala obiektowi zmieniać zachowanie w zależności od jego stanu wewnętrznego, tak że z zewnątrz wygląda to, jakby obiekt zmieniał klasę.

## 2. Problem, który rozwiązuje

Przesyłka w naszym systemie przechodzi przez cykl życia opisany w modelu procesu: od złożenia zlecenia i płatności, przez odbiór od nadawcy, magazyn i trasę doręczenia, aż do doręczenia, zwrotu albo anulowania. To, jakie operacje są dozwolone, zależy od aktualnego statusu przesyłki, na przykład:

- Klient może anulować zlecenie tylko przed odbiorem paczki przez kuriera (US-04).
- Paczkę można przypisać do trasy doręczenia dopiero po przyjęciu w magazynie (US-06, US-08), a po pierwszej nieudanej próbie wraca ona do ponownego przydziału (US-06, US-09).
- Zwrot do nadawcy jest możliwy dopiero po dwóch nieudanych próbach doręczenia (US-11, założenia w `wymagania.md`).
- Odbiór można potwierdzić tylko wtedy, gdy paczka jest w doręczeniu (US-10).

Prosta implementacja opiera się na polu `status` i instrukcjach `switch` / `if` w każdej metodzie. Prowadzi to do:

- reguł biznesowych rozproszonych po wielu metodach i powtarzalności kodu,
- konieczności zmian w każdej metodzie przy dodaniu nowego statusu,
- ryzyka niedozwolonych przejść (np. doręczenie anulowanej paczki), co łamie wymaganie spójności danych (NFR-09),
- trudnego testowania logiki.

## 3. Jak wzorzec rozwiązuje ten problem

Każdy status przesyłki jest osobną klasą. Klasa ta wie, jakie operacje są w danym statusie dozwolone i jaki status następuje po każdej z nich. Przesyłka nie zawiera instrukcji `switch`: deleguje wywołania do bieżącego stanu. Operacje niedozwolone są odrzucane w jednym miejscu wyjątkiem.

| Rola we wzorcu | Klasa | Odpowiedzialność |
|---|---|---|
| Kontekst | `Przesylka` | Przechowuje dane przesyłki i referencję do bieżącego stanu, deleguje operacje do stanu, prowadzi historię zmian statusu. |
| Stan (klasa abstrakcyjna) | `StanPrzesylki` | Deklaruje wszystkie operacje, domyślnie każdą odrzuca wyjątkiem. |
| Stany konkretne | `OczekujeNaPlatnosc`, `Oplacona`, `PrzydzielonaDoOdbioru`, `OdebranaOdNadawcy`, `WMagazynie`, `WDoreczeniu`, `PoNieudanejProbie`, `ZwrotZlecony`, `Doreczona`, `ZwroconaDoNadawcy`, `Anulowana` | Nadpisują tylko operacje dozwolone w danym statusie i ustawiają następny stan. |

Klasy pomocnicze: `ZmianaStatusu` (wpis historii) i `NiedozwolonaOperacjaException` (błąd niedozwolonej operacji).

## 4. Miejsce w systemie

Wzorzec stosujemy w warstwie domenowej backendu (C# / .NET 10), czyli w kontenerze Backend API z diagramu architektury. Z klasy `Przesylka` korzystają moduły:

- **Zlecenia i Płatności**: potwierdzenie lub odrzucenie płatności, anulowanie zlecenia,
- **Trasy i Kurierzy**: przydział kuriera do odbioru, przypisanie do trasy, zlecenie zwrotu,
- **Magazyn**: przyjęcie paczki, przyjęcie zwrotu,
- **Śledzenie**: aktualny status i historia zmian statusu (US-05).

Klasa domenowa nie zależy od bazy danych, konsoli, plików ani interfejsu użytkownika. Dzięki temu można ją testować bez infrastruktury, a zapis do bazy (EF Core) obsłuży warstwa infrastruktury w kolejnych etapach.

## 5. Dlaczego Stan, a nie inne rozwiązania

| Rozwiązanie | Dlaczego nie |
|---|---|
| Pole `enum` + `switch` w każdej metodzie | Reguły rozproszone po wielu metodach, każdy nowy status wymaga zmian w całej klasie. |
| Strategia (Strategy) | Strategię wybiera z zewnątrz klient, a zmiana algorytmu nie jest następstwem operacji. U nas to sama przesyłka przechodzi do następnego statusu, a stany znają swoich następców. |
| Obserwator (Observer) | Dobrze nadaje się do powiadomień o zmianie statusu (SMS / e-mail), ale nie rozwiązuje kontroli dozwolonych przejść. Można go dołożyć jeżeli zostanie uznany za niezbędny. |
| Łańcuch zobowiązań (Chain of Responsibility) | Przekazuje żądanie wzdłuż kolejnych obsługujących. Nie odpowiada logice cyklu życia z jednym bieżącym statusem. |

## 6. Tabela przejść

| Stan | Operacja | Warunek | Stan następny | Historyjka |
|---|---|---|---|---|
| Oczekuje na płatność | `PotwierdzPlatnosc(numer)` | nadanie numeru przesyłki | Opłacona | US-03, US-15 |
| Oczekuje na płatność | `OdrzucPlatnosc()` | | Anulowana | US-03, US-15 |
| Oczekuje na płatność | `Anuluj()` | | Anulowana | US-04 |
| Opłacona | `PrzydzielKurieraDoOdbioru(kurier)` | | Przydzielona do odbioru | US-06 |
| Opłacona | `Anuluj()` | | Anulowana | US-04 |
| Przydzielona do odbioru | `RejestrujOdbiorOdNadawcy()` | | Odebrana od nadawcy | US-07 |
| Przydzielona do odbioru | `Anuluj()` | | Anulowana | US-04 |
| Odebrana od nadawcy | `PrzyjmijWMagazynie()` | | W magazynie | US-08 |
| W magazynie | `PrzypiszDoTrasy()` | | W doręczeniu | US-06 |
| W doręczeniu | `PotwierdzDoreczenie()` | | Doręczona | US-10 |
| W doręczeniu | `RejestrujNieudanaProbe()` | licznik prób + 1 | Po nieudanej próbie | US-09 |
| Po nieudanej próbie | `PrzypiszDoTrasy()` | licznik < 2 | W doręczeniu | US-06, US-09 |
| Po nieudanej próbie | `ZlecZwrot()` | licznik >= 2 | Zwrot zlecony | US-11 |
| Zwrot zlecony | `PrzyjmijZwrot()` | | Zwrócona do nadawcy | US-11 |

Każda operacja spoza tabeli kończy się wyjątkiem `NiedozwolonaOperacjaException`.