public class Bolum
{
    public readonly TahtaSekli Sekil;
    public readonly int Seed;
    public readonly int KareSayisi;
    public readonly int GizliSayisi;

    public Bolum(TahtaSekli sekil, int seed, int kareSayisi = 0, int gizliSayisi = 0)
    {
        Sekil = sekil;
        Seed = seed;
        KareSayisi = kareSayisi;
        GizliSayisi = gizliSayisi;
    }

    public Bulmaca BulmacaUret()
    {
        return BulmacaUretici.Uret(Sekil, Seed, KareSayisi, GizliSayisi);
    }
}
