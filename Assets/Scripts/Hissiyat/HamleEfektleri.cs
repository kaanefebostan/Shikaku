public class HamleEfektleri
{
    private const float DogruSarsinti = 8f;
    private const float YanlisSarsinti = 8f;

    private readonly Sallanma sallanma;

    public HamleEfektleri(Sallanma sallanma)
    {
        this.sallanma = sallanma;
    }

    public void Oynat(DikdortgenGorunumu gorunum, bool dogru)
    {
        gorunum.Canlandir();
        sallanma.Salla(dogru ? DogruSarsinti : YanlisSarsinti);
    }
}
