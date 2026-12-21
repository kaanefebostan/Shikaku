using System;

public class HamleEfektleri
{
    private const int EnBuyukSarsintiSerisi = 6;
    private const int EnBuyukParcacikSerisi = 10;
    private const float TemelSarsinti = 5f;
    private const float SeriSarsintisi = 2.5f;
    private const float YanlisSarsinti = 8f;
    private const int TemelParcacik = 10;
    private const int SeriParcacigi = 5;

    private readonly Sallanma sallanma;
    private readonly ParcacikSacici sacici;
    private readonly SeriYazisi seriYazisi;

    public HamleEfektleri(Sallanma sallanma, ParcacikSacici sacici, SeriYazisi seriYazisi)
    {
        this.sallanma = sallanma;
        this.sacici = sacici;
        this.seriYazisi = seriYazisi;
    }

    public void Dogru(DikdortgenGorunumu gorunum, Dikdortgen d, int seri, bool seriBuyudu)
    {
        int seviye = Math.Max(1, seri);
        gorunum.Canlandir();
        sallanma.Salla(TemelSarsinti + SeriSarsintisi * Math.Min(seviye, EnBuyukSarsintiSerisi));
        sacici.Sac(d, TemelParcacik + SeriParcacigi * Math.Min(seviye, EnBuyukParcacikSerisi));

        if (seriBuyudu)
            seriYazisi.Goster(d, seri);
    }

    public void Yanlis(DikdortgenGorunumu gorunum)
    {
        gorunum.Canlandir();
        sallanma.Salla(YanlisSarsinti);
    }
}
