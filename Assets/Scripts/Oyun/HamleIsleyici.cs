using System;
using System.Collections.Generic;
using UnityEngine;

public class HamleIsleyici
{
    private readonly Bulmaca bulmaca;
    private readonly TahtaDurumu durum;
    private readonly BolumSahnesi sahne;
    private readonly BolumSayaci sayac;
    private readonly Titresim titresim;
    private readonly SeriSayaci seri = new SeriSayaci();
    private readonly GizliSayilar gizliler;
    private int sonAlan;
    private bool sonDogru;

    public event Action Bitti;

    public HamleIsleyici(Bulmaca bulmaca, TahtaDurumu durum, BolumSahnesi sahne, BolumSayaci sayac, Titresim titresim)
    {
        this.bulmaca = bulmaca;
        this.durum = durum;
        this.sahne = sahne;
        this.sayac = sayac;
        this.titresim = titresim;
        gizliler = new GizliSayilar(bulmaca);
        sahne.Sayilar.HalkalariDoldur(gizliler, 0);
    }

    public void SecimBasladi()
    {
        sahne.Ogretici?.Duraklat();
        sayac.Baslat();
        sonAlan = 0;
        sonDogru = false;
        if (durum.YanlislariSil())
            TahtayiYenile();
    }

    public void SecimiGoster(Dikdortgen secim)
    {
        sahne.Secim.Goster(secim);
        AlanTitresimi(secim);
        if (bulmaca.DogruMu(secim))
            sahne.Sayilar.Vurgula(secim);
        else
            sahne.Sayilar.VurguyuKaldir();
    }

    public void SecimiGizle()
    {
        sahne.Secim.Gizle();
        sahne.Sayilar.VurguyuKaldir();
        sahne.Ogretici?.Surdur();
    }

    public void HucreyeDokun(Vector2Int hucre)
    {
        sahne.Ipucu.Gizle();
        sayac.Baslat();
        if (durum.HucredekiniSil(hucre.x, hucre.y))
        {
            titresim.Titret(TitresimTuru.Tik);
            seri.Sifirla();
            TahtayiYenile();
            return;
        }

        var tekHucre = new Dikdortgen(hucre.x, hucre.y, 1, 1);
        List<Ipucu> hucredekiler = bulmaca.Icindekiler(tekHucre);
        if (hucredekiler.Count == 1 && bulmaca.GizliMi(hucredekiler[0]))
        {
            titresim.Titret(TitresimTuru.Tik);
            sahne.Sayilar.Salla(hucredekiler[0]);
            return;
        }

        if (durum.CizilebilirMi(tekHucre) && bulmaca.DogruMu(tekHucre))
            Yerlestir(tekHucre);
    }

    public void Yerlestir(Dikdortgen yeni)
    {
        sahne.Ipucu.Gizle();
        sahne.Ogretici?.HamleYapildi(yeni);
        durum.Yerlestir(yeni);
        TahtayiYenile();
        EfektOynat(yeni);
        GizlileriIlerlet();

        if (!durum.BittiMi())
            return;

        foreach (Ipucu ipucu in gizliler.Ilerle(int.MaxValue))
            sahne.Sayilar.Ac(ipucu);
        sahne.Sayilar.Yenile(durum.Dikdortgenler);
        Bitti?.Invoke();
    }

    private void TahtayiYenile()
    {
        sahne.Dikdortgenler.Yenile(durum.Dikdortgenler);
        sahne.Sayilar.Yenile(durum.Dikdortgenler);
    }

    private void AlanTitresimi(Dikdortgen secim)
    {
        bool dogru = bulmaca.DogruMu(secim);
        if (secim.Alan == sonAlan && dogru == sonDogru)
            return;

        sonAlan = secim.Alan;
        sonDogru = dogru;
        titresim.Titret(dogru ? TitresimTuru.Eslesme : TitresimTuru.Tik);
    }

    private void EfektOynat(Dikdortgen yeni)
    {
        DikdortgenGorunumu gorunum = sahne.Dikdortgenler.Gorunum(yeni);
        if (bulmaca.DogruMu(yeni))
        {
            bool seriBuyudu = seri.DogruHamle(bulmaca.Icindekiler(yeni)[0]);
            sahne.Efektler.Dogru(gorunum, yeni, seri.Seri, seriBuyudu);
            if (seriBuyudu)
                sahne.Efektler.PuanGoster(yeni, sayac.Dogru(yeni.Alan, seri.Seri));
        }
        else
        {
            seri.Sifirla();
            sahne.Efektler.Yanlis(gorunum);
            sahne.Efektler.PuanGoster(yeni, -sayac.Yanlis());
        }
    }

    private void GizlileriIlerlet()
    {
        sahne.Sayilar.HalkalariDoldur(gizliler, seri.ToplamDogru);
        foreach (Ipucu ipucu in gizliler.Ilerle(seri.ToplamDogru))
        {
            sahne.Sayilar.Ac(ipucu);
            sahne.Efektler.GizliAcildi(ipucu);
        }
        sahne.Sayilar.Yenile(durum.Dikdortgenler);
    }
}
