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
    private const int AcilmaParcacigi = 18;

    private readonly Sallanma sallanma;
    private readonly ParcacikSacici sacici;
    private readonly SeriYazisi seriYazisi;
    private readonly Titresim titresim;

    public HamleEfektleri(Sallanma sallanma, ParcacikSacici sacici, SeriYazisi seriYazisi, Titresim titresim)
    {
        this.sallanma = sallanma;
        this.sacici = sacici;
        this.seriYazisi = seriYazisi;
        this.titresim = titresim;
    }

    public void Dogru(DikdortgenGorunumu gorunum, Dikdortgen d, int seri, bool seriBuyudu)
    {
        int seviye = Math.Max(1, seri);
        titresim.Titret(TitresimTuru.Dogru);
        gorunum.Canlandir();
        sallanma.Salla(TemelSarsinti + SeriSarsintisi * Math.Min(seviye, EnBuyukSarsintiSerisi));
        sacici.Sac(d, TemelParcacik + SeriParcacigi * Math.Min(seviye, EnBuyukParcacikSerisi));

        if (seriBuyudu)
            seriYazisi.Goster(d, seri);
    }

    public void GizliAcildi(Ipucu ipucu)
    {
        var hucre = new Dikdortgen(ipucu.X, ipucu.Y, 1, 1);
        titresim.Titret(TitresimTuru.Eslesme);
        sacici.Sac(hucre, AcilmaParcacigi);
        seriYazisi.Ekle(hucre, "Açıldı: " + ipucu.Sayi, Renkler.Gizli);
    }

    public void PuanGoster(Dikdortgen d, int fark)
    {
        if (fark > 0)
            seriYazisi.Ekle(d, "+" + fark, Renkler.Dogru);
        else if (fark < 0)
            seriYazisi.Ekle(d, "−" + (-fark), Renkler.Hata);
    }

    public void Yanlis(DikdortgenGorunumu gorunum)
    {
        titresim.Titret(TitresimTuru.Yanlis);
        gorunum.Canlandir();
        sallanma.Salla(YanlisSarsinti);
    }
}
