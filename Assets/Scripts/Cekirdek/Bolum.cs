public class Bolum
{
    public readonly TahtaSekli Sekil;
    public readonly int Seed;
    public readonly int KareSayisi;
    public readonly int GizliSayisi;
    public readonly bool Duvarli;

    public Bolum(TahtaSekli sekil, int seed, int kareSayisi = 0, int gizliSayisi = 0, bool duvarli = false)
    {
        Sekil = sekil;
        Seed = seed;
        KareSayisi = kareSayisi;
        GizliSayisi = gizliSayisi;
        Duvarli = duvarli;
    }

    public Bulmaca BulmacaUret()
    {
        return BulmacaUretici.Uret(Sekil, Seed, KareSayisi, GizliSayisi, Duvarli);
    }
}
