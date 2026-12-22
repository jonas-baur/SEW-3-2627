namespace Hotelmanagement;

// TODO B3 a): Interface IVerrechenbar realisieren
public class Konsumation
{
    public string Artikel { get; }
    public int Menge { get; }
    public decimal Einzelpreis { get; }

    public Konsumation(string artikel, int menge, decimal einzelpreis)
    {
        Artikel = artikel;
        Menge = menge;
        Einzelpreis = einzelpreis;
    }

    // TODO B3 a): Bezeichnung und BerechneBetrag
}
