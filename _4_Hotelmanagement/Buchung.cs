namespace Hotelmanagement;

// TODO B3 a): Interface IVerrechenbar realisieren
public class Buchung
{
    // TODO B2 a): Felder für beide Assoziationen anlegen

    public DateTime Anreise { get; }
    public int Naechte { get; }
    public int Personen { get; }

    // TODO B2 a): Eigenschaften vervollständigen
    public DateTime Abreise
    {
        get { throw new NotImplementedException(); }
    }

    public Gast Gast
    {
        get { throw new NotImplementedException(); }
    }

    public Zimmer Zimmer
    {
        get { throw new NotImplementedException(); }
    }

    public Buchung(Gast gast, Zimmer zimmer, DateTime anreise, int naechte, int personen)
    {
        // TODO B2 a): Gast und Zimmer prüfen und setzen

        Anreise = anreise;
        Naechte = naechte;
        Personen = personen;
    }

    // TODO B3 a): Bezeichnung und BerechneBetrag
}
