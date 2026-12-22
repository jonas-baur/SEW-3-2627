namespace Hotelmanagement;

public class Rechnung
{
    // TODO B3 b): Felder für beide Assoziationen anlegen

    // TODO B3 b): Eigenschaften vervollständigen
    public Gast Gast
    {
        get { throw new NotImplementedException(); }
    }

    public IReadOnlyList<IVerrechenbar> Positionen
    {
        get { throw new NotImplementedException(); }
    }

    public Rechnung(Gast gast)
    {
        // TODO B3 b): Gast prüfen und setzen
    }

    public bool Hinzufuegen(IVerrechenbar position)
    {
        // TODO B3 b)
        throw new NotImplementedException();
    }

    public decimal BerechneSumme()
    {
        // TODO B3 b)
        throw new NotImplementedException();
    }
}
