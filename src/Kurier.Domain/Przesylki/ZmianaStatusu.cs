namespace Kurier.Domain.Przesylki;

/// <summary>Wpis w historii zmian statusu przesyłki.</summary>
/// <param name="ZeStatusu">Nazwa statusu, z którego przesyłka przeszła.</param>
/// <param name="NaStatus">Nazwa statusu, do którego przesyłka przeszła.</param>
/// <param name="Operacja">Nazwa operacji, która wywołała zmianę statusu.</param>
public sealed record ZmianaStatusu(string ZeStatusu, string NaStatus, string Operacja);
