public class Bolum
{
    public readonly TahtaSekli Sekil;
    public readonly int Seed;
    public readonly int KareSayisi;

    public Bolum(TahtaSekli sekil, int seed, int kareSayisi = 0)
    {
        Sekil = sekil;
        Seed = seed;
        KareSayisi = kareSayisi;
    }

    public Bulmaca BulmacaUret()
    {
        return BulmacaUretici.Uret(Sekil, Seed, KareSayisi);
    }
}
