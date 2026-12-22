namespace Hotelmanagement;

public class Doppelzimmer : Zimmer
{
    public bool HatZustellbett { get; }

    public Doppelzimmer(int nummer, decimal grundpreis, bool hatZustellbett) : base(nummer, grundpreis)
    {
        HatZustellbett = hatZustellbett;
    }

    // TODO B1 b)
}
