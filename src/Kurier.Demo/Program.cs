using System.Text;
using Kurier.Domain.Przesylki;

Console.OutputEncoding = Encoding.UTF8;

Naglowek("Scenariusz 1: doręczenie po jednej nieudanej próbie");
var p1 = new Przesylka("ZL-001");
Krok(p1, "Potwierdź płatność", () => p1.PotwierdzPlatnosc("PL0001"));
Krok(p1, "Przydziel kuriera do odbioru", () => p1.PrzydzielKurieraDoOdbioru("Jan Kowalski"));
Krok(p1, "Zarejestruj odbiór od nadawcy", () => p1.RejestrujOdbiorOdNadawcy());
Krok(p1, "Przyjmij w magazynie", () => p1.PrzyjmijWMagazynie());
Krok(p1, "Przypisz do trasy doręczenia", () => p1.PrzypiszDoTrasy());
Krok(p1, "Nieudana próba (odbiorca nieobecny)", () => p1.RejestrujNieudanaProbe());
Krok(p1, "Ponowny przydział do trasy", () => p1.PrzypiszDoTrasy());
Krok(p1, "Potwierdź doręczenie", () => p1.PotwierdzDoreczenie());
PokazHistorie(p1);

Naglowek("Scenariusz 2: dwie nieudane próby i zwrot do nadawcy");
var p2 = new Przesylka("ZL-002");
PrzygotujDoDoreczenia(p2, "PL0002");
Krok(p2, "Nieudana próba nr 1", () => p2.RejestrujNieudanaProbe());
Krok(p2, "Ponowny przydział do trasy", () => p2.PrzypiszDoTrasy());
Krok(p2, "Nieudana próba nr 2", () => p2.RejestrujNieudanaProbe());
Krok(p2, "Ponowny przydział po 2. próbie (niedozwolone)", () => p2.PrzypiszDoTrasy());
Krok(p2, "Zleć zwrot paczki", () => p2.ZlecZwrot());
Krok(p2, "Przyjmij zwrot i odeślij do nadawcy", () => p2.PrzyjmijZwrot());
PokazHistorie(p2);

Naglowek("Scenariusz 3: anulowanie zlecenia przez klienta");
var p3a = new Przesylka("ZL-003");
Krok(p3a, "Potwierdź płatność", () => p3a.PotwierdzPlatnosc("PL0003"));
Krok(p3a, "Anuluj przed odbiorem paczki", () => p3a.Anuluj());

var p3b = new Przesylka("ZL-004");
Krok(p3b, "Potwierdź płatność", () => p3b.PotwierdzPlatnosc("PL0004"));
Krok(p3b, "Przydziel kuriera do odbioru", () => p3b.PrzydzielKurieraDoOdbioru("Anna Nowak"));
Krok(p3b, "Zarejestruj odbiór od nadawcy", () => p3b.RejestrujOdbiorOdNadawcy());
Krok(p3b, "Anuluj po odbiorze paczki (niedozwolone)", () => p3b.Anuluj());

Naglowek("Scenariusz 4: nieudana płatność");
var p4 = new Przesylka("ZL-005");
Krok(p4, "Odrzuć płatność", () => p4.OdrzucPlatnosc());
Krok(p4, "Potwierdź płatność po anulowaniu (niedozwolone)", () => p4.PotwierdzPlatnosc("PL0005"));
PokazHistorie(p4);


static void Naglowek(string tekst)
{
    Console.WriteLine();
    Console.WriteLine($"=== {tekst} ===");
}

static void Krok(Przesylka przesylka, string opis, Action akcja)
{
    try
    {
        akcja();
        Console.WriteLine($"  [OK]     {opis} -> status: {przesylka.Status}");
    }
    catch (NiedozwolonaOperacjaException ex)
    {
        Console.WriteLine($"  [ODMOWA] {opis} -> {ex.Message}");
    }
}

static void PokazHistorie(Przesylka przesylka)
{
    Console.WriteLine($"  Historia zlecenia {przesylka.IdZlecenia}:");
    foreach (var zmiana in przesylka.Historia)
    {
        Console.WriteLine($"    {zmiana.ZeStatusu} -> {zmiana.NaStatus} ({zmiana.Operacja})");
    }
}

static void PrzygotujDoDoreczenia(Przesylka przesylka, string numerPrzesylki)
{
    przesylka.PotwierdzPlatnosc(numerPrzesylki);
    przesylka.PrzydzielKurieraDoOdbioru("Piotr Wiśniewski");
    przesylka.RejestrujOdbiorOdNadawcy();
    przesylka.PrzyjmijWMagazynie();
    przesylka.PrzypiszDoTrasy();
}
