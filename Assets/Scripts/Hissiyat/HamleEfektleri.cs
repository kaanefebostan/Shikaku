public class HamleEfektleri
{
    private const float DogruSarsinti = 8f;
    private const float YanlisSarsinti = 8f;
    private const int ParcacikAdedi = 15;

    private readonly Sallanma sallanma;
    private readonly ParcacikSacici sacici;

    public HamleEfektleri(Sallanma sallanma, ParcacikSacici sacici)
    {
        this.sallanma = sallanma;
        this.sacici = sacici;
    }

    public void Oynat(DikdortgenGorunumu gorunum, Dikdortgen d, bool dogru)
    {
        gorunum.Canlandir();
        sallanma.Salla(dogru ? DogruSarsinti : YanlisSarsinti);
        if (dogru)
            sacici.Sac(d, ParcacikAdedi);
    }
}
