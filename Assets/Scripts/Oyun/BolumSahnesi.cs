using UnityEngine;

public class BolumSahnesi
{
    public IzgaraOlcusu Olcu { get; }
    public IzgaraCizici Izgara { get; }
    public DikdortgenCizici Dikdortgenler { get; }
    public SayiCizici Sayilar { get; }
    public SecimCizici Secim { get; }
    public IpucuVerici Ipucu { get; }
    public OgreticiAkisi Ogretici { get; }
    public BitisResmi BitisResmi { get; }
    public IsikDalgasi IsikDalgasi { get; }
    public HamleEfektleri Efektler { get; }

    public BolumSahnesi(RectTransform tahta, Bulmaca bulmaca, TahtaDurumu durum, BolumResmi resim,
        bool ogreticiGerekli, Sallanma sallanma, Titresim titresim)
    {
        var olcu = new IzgaraOlcusu(tahta, bulmaca.Boyut);
        Olcu = olcu;
        Izgara = new IzgaraCizici(tahta, olcu, bulmaca.Sekil);
        Dikdortgenler = new DikdortgenCizici(tahta, olcu, bulmaca, resim);
        new DuvarCizici(tahta, olcu, bulmaca);
        Ipucu = new IpucuVerici(bulmaca, durum, new IpucuGosterimi(tahta, olcu));
        Sayilar = new SayiCizici(tahta, olcu, bulmaca);
        Secim = new SecimCizici(tahta, olcu, bulmaca);
        Ogretici = ogreticiGerekli ? new OgreticiAkisi(tahta, olcu, bulmaca, Ipucu) : null;
        BitisResmi = new BitisResmi(tahta, bulmaca.Sekil, resim);
        IsikDalgasi = ArayuzKurucu.Kutu("IsikDalgasi", tahta).gameObject.AddComponent<IsikDalgasi>();
        IsikDalgasi.Kur(bulmaca.Sekil);
        ArayuzKurucu.Doldur(IsikDalgasi.rectTransform);
        Efektler = new HamleEfektleri(
            sallanma,
            new ParcacikSacici(tahta, olcu, resim),
            new SeriYazisi(tahta, olcu),
            titresim);
    }
}
