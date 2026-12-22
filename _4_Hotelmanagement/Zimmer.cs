namespace Hotelmanagement;

public abstract class Zimmer
{
    // TODO B2 b): Feld für die Buchungen dieses Zimmers anlegen

    public int Nummer { get; }
    protected decimal Grundpreis { get; }

    // TODO B2 b): nur lesender Zugriff auf die Buchungen
    public IReadOnlyList<Buchung> Buchungen
    {
        get { throw new NotImplementedException(); }
    }

    protected Zimmer(int nummer, decimal grundpreis)
    {
        Nummer = nummer;
        Grundpreis = grundpreis;
    }

    // TODO B1 a): abstrakte Eigenschaft MaxPersonen

    // TODO B1 a): abstrakte Methode BerechneNachtpreis

    // TODO B1 a): virtuelle Methode GetBeschreibung

    // TODO B1 c): Antwort als Kommentar

    public bool IstFrei(DateTime anreise, int naechte)
    {
        // TODO B2 c)
        throw new NotImplementedException();
    }

    public Buchung? Buchen(Gast gast, DateTime anreise, int naechte, int personen)
    {
        // TODO B2 d)
        throw new NotImplementedException();
    }

    public bool Stornieren(Buchung buchung)
    {
        // TODO B2 e): implementieren und Frage als Kommentar beantworten
        throw new NotImplementedException();
    }
}
