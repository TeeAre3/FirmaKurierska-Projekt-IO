# FirmaKurierska-Projekt-IO
## Testy i dokumentacja (etap 3)

Uruchomienie testów jednostkowych i funkcjonalnych:

    dotnet test

Wygenerowana dokumentacja kodu (z komentarzy XML) znajduje się w `docs/dokumentacja/` (otwórz `index.html`).
Ponowne wygenerowanie:

    dotnet tool install -g docfx
    docfx metadata docfx/docfx.json
    docfx build docfx/docfx.json

Testy w `tests/Kurier.Domain.Tests`: `PrzesylkaTests` (wzorzec Stan), `ScenariuszeUzyciaTests` (testy funkcjonalne UC-04 i UC-12), `KalkulatorCenyTests` (funkcja wyceny napisana metodą TDD, historia commitów red → green → refactor).

Dokumentację najlepiej oglądać przez lokalny serwer (na `file://` menu się nie wyświetla):

    docfx serve docs/dokumentacja

Następnie otwórz `http://localhost:8080`.
