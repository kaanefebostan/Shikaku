public class Bolum
{
    public readonly TahtaSekli Sekil;
    public readonly int Seed;

    public Bolum(TahtaSekli sekil, int seed)
    {
        Sekil = sekil;
        Seed = seed;
    }

    public Bulmaca BulmacaUret()
    {
        return BulmacaUretici.Uret(Sekil, Seed);
    }
}
