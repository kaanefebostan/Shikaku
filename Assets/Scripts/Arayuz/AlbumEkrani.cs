using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AlbumEkrani
{
    private const int EnUstSira = 8;
    private const int Sutun = 3;
    private const float Aralik = 30f;

    private readonly GameObject tuval;
    private readonly KaydirmaliAlan alan;
    private readonly TextMeshProUGUI sayiYazisi;
    private readonly Func<int, Texture2D> hazirResim;
    private readonly List<Texture2D> geciciResimler = new List<Texture2D>();

    public bool Acik => tuval.activeSelf;

    public event Action<int> BolumSecildi;
    public event Action Kapandi;

    public AlbumEkrani(Func<int, Texture2D> hazirResim)
    {
        this.hazirResim = hazirResim;
        tuval = TamEkran.Kur("AlbumTuvali", "Albüm", EnUstSira, "AlbumGeri", Kapat);
        sayiYazisi = ArayuzKurucu.Yazi("Sayi", tuval.transform, "", 42f, Renkler.SolukYazi);
        ArayuzKurucu.Ortala(sayiYazisi.rectTransform, 0f, 710f, 600f, 60f);
        alan = new KaydirmaliAlan(tuval.transform, TamEkran.AlanY, TamEkran.AlanEni, TamEkran.AlanBoyu);
        GuvenliAlan.Uygula(tuval.transform);
        tuval.SetActive(false);
    }

    public void Ac()
    {
        Yenile();
        tuval.SetActive(true);
        alan.Odakla(0f);
    }

    public void Kapat()
    {
        tuval.SetActive(false);
        ResimleriSil();
        alan.Temizle(0f);
        Kapandi?.Invoke();
    }

    private void Yenile()
    {
        ResimleriSil();
        List<int> siralar = GosterilecekBolumler(out int bitenSayisi);
        sayiYazisi.text = bitenSayisi + " resim";

        int satirSayisi = (siralar.Count + Sutun - 1) / Sutun;
        alan.Temizle(satirSayisi * (AlbumKutusu.Boy + Aralik));

        for (int i = 0; i < siralar.Count; i++)
        {
            int sira = siralar[i];
            Bolum bolum = BolumListesi.Al(sira);
            bool bitti = IlerlemeKaydi.BittiMi(sira);
            float x = (i % Sutun - (Sutun - 1) / 2f) * (AlbumKutusu.En + Aralik);
            float y = -(i / Sutun) * (AlbumKutusu.Boy + Aralik) - AlbumKutusu.Boy / 2f;
            AlbumKutusu.Kur(alan.Icerik, new Vector2(x, y), sira, bolum.Sekil, bitti ? Resim(sira, bolum) : null,
                bitti, RekorKaydi.Al(sira), () => BolumSecildi?.Invoke(sira));
        }
    }

    private static List<int> GosterilecekBolumler(out int bitenSayisi)
    {
        var siralar = new List<int>();
        int enIleri = IlerlemeKaydi.EnIleri;
        for (int i = 0; i < enIleri; i++)
        {
            if (IlerlemeKaydi.BittiMi(i))
                siralar.Add(i);
        }
        bitenSayisi = siralar.Count;

        if (!IlerlemeKaydi.BittiMi(enIleri))
            siralar.Add(enIleri);
        return siralar;
    }

    private Texture2D Resim(int sira, Bolum bolum)
    {
        Texture2D hazir = hazirResim(sira);
        if (hazir != null)
            return hazir;

        Texture2D gecici = YerTutucuResim.Uret(bolum.Sekil.Boyut, bolum.Seed);
        geciciResimler.Add(gecici);
        return gecici;
    }

    private void ResimleriSil()
    {
        foreach (Texture2D gecici in geciciResimler)
            UnityEngine.Object.Destroy(gecici);
        geciciResimler.Clear();
    }
}
