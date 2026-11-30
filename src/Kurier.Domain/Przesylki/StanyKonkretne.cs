namespace Kurier.Domain.Przesylki;

internal sealed class OczekujeNaPlatnosc : StanPrzesylki
{
    public override string Nazwa => "Oczekuje na płatność";

    public override void PotwierdzPlatnosc(Przesylka przesylka, string numerPrzesylki)
    {
        WymagajTekstu(numerPrzesylki, nameof(numerPrzesylki));
        przesylka.NadajNumer(numerPrzesylki);
        przesylka.UstawStan(new Oplacona(), nameof(PotwierdzPlatnosc));
    }

    public override void OdrzucPlatnosc(Przesylka przesylka)
        => przesylka.UstawStan(new Anulowana(), nameof(OdrzucPlatnosc));

    public override void Anuluj(Przesylka przesylka)
        => przesylka.UstawStan(new Anulowana(), nameof(Anuluj));
}

internal sealed class Oplacona : StanPrzesylki
{
    public override string Nazwa => "Opłacona";

    public override void PrzydzielKurieraDoOdbioru(Przesylka przesylka, string kurier)
    {
        WymagajTekstu(kurier, nameof(kurier));
        przesylka.PrzydzielKuriera(kurier);
        przesylka.UstawStan(new PrzydzielonaDoOdbioru(), nameof(PrzydzielKurieraDoOdbioru));
    }

    public override void Anuluj(Przesylka przesylka)
        => przesylka.UstawStan(new Anulowana(), nameof(Anuluj));
}

internal sealed class PrzydzielonaDoOdbioru : StanPrzesylki
{
    public override string Nazwa => "Przydzielona do odbioru";

    public override void RejestrujOdbiorOdNadawcy(Przesylka przesylka)
        => przesylka.UstawStan(new OdebranaOdNadawcy(), nameof(RejestrujOdbiorOdNadawcy));

    public override void Anuluj(Przesylka przesylka)
        => przesylka.UstawStan(new Anulowana(), nameof(Anuluj));
}

internal sealed class OdebranaOdNadawcy : StanPrzesylki
{
    public override string Nazwa => "Odebrana od nadawcy";

    public override void PrzyjmijWMagazynie(Przesylka przesylka)
        => przesylka.UstawStan(new WMagazynie(), nameof(PrzyjmijWMagazynie));
}

internal sealed class WMagazynie : StanPrzesylki
{
    public override string Nazwa => "W magazynie";

    public override void PrzypiszDoTrasy(Przesylka przesylka)
        => przesylka.UstawStan(new WDoreczeniu(), nameof(PrzypiszDoTrasy));
}

internal sealed class WDoreczeniu : StanPrzesylki
{
    public override string Nazwa => "W doręczeniu";

    public override void PotwierdzDoreczenie(Przesylka przesylka)
        => przesylka.UstawStan(new Doreczona(), nameof(PotwierdzDoreczenie));

    public override void RejestrujNieudanaProbe(Przesylka przesylka)
    {
        przesylka.ZwiekszLicznikProb();
        przesylka.UstawStan(new PoNieudanejProbie(), nameof(RejestrujNieudanaProbe));
    }
}

internal sealed class PoNieudanejProbie : StanPrzesylki
{
    public override string Nazwa => "Po nieudanej próbie doręczenia";

    public override void PrzypiszDoTrasy(Przesylka przesylka)
    {
        if (przesylka.LiczbaNieudanychProb >= Przesylka.MaksymalnaLiczbaProb)
        {
            throw Niedozwolona(
                nameof(PrzypiszDoTrasy),
                $"Wykorzystano już {Przesylka.MaksymalnaLiczbaProb} próby doręczenia, paczka musi zostać zwrócona.");
        }

        przesylka.UstawStan(new WDoreczeniu(), nameof(PrzypiszDoTrasy));
    }

    public override void ZlecZwrot(Przesylka przesylka)
    {
        if (przesylka.LiczbaNieudanychProb < Przesylka.MaksymalnaLiczbaProb)
        {
            throw Niedozwolona(
                nameof(ZlecZwrot),
                $"Zwrot jest możliwy dopiero po {Przesylka.MaksymalnaLiczbaProb} nieudanych próbach doręczenia.");
        }

        przesylka.UstawStan(new ZwrotZlecony(), nameof(ZlecZwrot));
    }
}

internal sealed class ZwrotZlecony : StanPrzesylki
{
    public override string Nazwa => "Zwrot zlecony";

    public override void PrzyjmijZwrot(Przesylka przesylka)
        => przesylka.UstawStan(new ZwroconaDoNadawcy(), nameof(PrzyjmijZwrot));
}

internal sealed class Doreczona : StanPrzesylki
{
    public override string Nazwa => "Doręczona";

    public override bool CzyKoncowy => true;
}

internal sealed class ZwroconaDoNadawcy : StanPrzesylki
{
    public override string Nazwa => "Zwrócona do nadawcy";

    public override bool CzyKoncowy => true;
}

internal sealed class Anulowana : StanPrzesylki
{
    public override string Nazwa => "Anulowana";

    public override bool CzyKoncowy => true;
}
