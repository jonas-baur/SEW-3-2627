namespace Hotelmanagement;

public class Suite : Zimmer
{
    public int AnzahlRaeume { get; }

    public Suite(int nummer, decimal grundpreis, int anzahlRaeume) : base(nummer, grundpreis)
    {
        AnzahlRaeume = anzahlRaeume;
    }

    // TODO B1 b)
}
