using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlbumEkrani
{
    private const int EnUstSira = 8;
    private const int Sutun = 3;
    private const float Aralik = 30f;
    private const float UstButonBoyu = 150f;
    private const float GorunumEni = 1000f;
    private const float GorunumBoyu = 1480f;

    private readonly GameObject tuval;
    private readonly ScrollRect kaydirma;
    private readonly RectTransform icerik;
    private readonly TextMeshProUGUI sayiYazisi;
    private readonly Func<int, Texture2D> hazirResim;
    private readonly List<Texture2D> geciciResimler = new List<Texture2D>();

    public bool Acik => tuval.activeSelf;

    public event Action<int> BolumSecildi;
    public event Action Kapandi;

    public AlbumEkrani(Func<int, Texture2D> hazirResim)
    {
        this.hazirResim = hazirResim;
        Canvas kanvas = ArayuzKurucu.Tuval("AlbumTuvali");
        kanvas.sortingOrder = EnUstSira;
        tuval = kanvas.gameObject;

        var arkaPlan = ArayuzKurucu.Resim("ArkaPlan", tuval.transform, null, Renkler.ArkaPlan);
        arkaPlan.raycastTarget = true;
        ArayuzKurucu.Doldur(arkaPlan.rectTransform);

        var baslik = ArayuzKurucu.Yazi("Baslik", tuval.transform, "Albüm", 80f, Renkler.Yazi);
        ArayuzKurucu.Ortala(baslik.rectTransform, 0f, 800f, 600f, 120f);
        sayiYazisi = ArayuzKurucu.Yazi("Sayi", tuval.transform, "", 42f, Renkler.SolukYazi);
        ArayuzKurucu.Ortala(sayiYazisi.rectTransform, 0f, 710f, 600f, 60f);

        Button geri = OkButonu.Kur("AlbumGeri", tuval.transform, false, UstButonBoyu, Renkler.Panel);
        ((RectTransform)geri.transform).anchoredPosition = new Vector2(-440f, 800f);
        geri.onClick.AddListener(Kapat);

        var gorunum = ArayuzKurucu.Resim("Gorunum", tuval.transform, null, Color.clear);
        gorunum.raycastTarget = true;
        ArayuzKurucu.Ortala(gorunum.rectTransform, 0f, -80f, GorunumEni, GorunumBoyu);
        gorunum.gameObject.AddComponent<RectMask2D>();

        icerik = ArayuzKurucu.Kutu("Icerik", gorunum.transform);
        icerik.anchorMin = new Vector2(0f, 1f);
        icerik.anchorMax = new Vector2(1f, 1f);
        icerik.pivot = new Vector2(0.5f, 1f);
        icerik.anchoredPosition = Vector2.zero;

        kaydirma = gorunum.gameObject.AddComponent<ScrollRect>();
        kaydirma.viewport = gorunum.rectTransform;
        kaydirma.content = icerik;
        kaydirma.horizontal = false;
        kaydirma.movementType = ScrollRect.MovementType.Elastic;

        tuval.SetActive(false);
    }

    public void Ac()
    {
        Yenile();
        tuval.SetActive(true);
        kaydirma.verticalNormalizedPosition = 1f;
    }

    public void Kapat()
    {
        tuval.SetActive(false);
        Temizle();
        Kapandi?.Invoke();
    }

    private void Yenile()
    {
        Temizle();
        List<int> siralar = GosterilecekBolumler(out int bitenSayisi);
        sayiYazisi.text = bitenSayisi + " resim";

        int satirSayisi = (siralar.Count + Sutun - 1) / Sutun;
        icerik.sizeDelta = new Vector2(0f, satirSayisi * (AlbumKutusu.Boy + Aralik));

        for (int i = 0; i < siralar.Count; i++)
        {
            int sira = siralar[i];
            Bolum bolum = BolumListesi.Hepsi[sira];
            bool bitti = IlerlemeKaydi.BittiMi(sira);
            float x = (i % Sutun - (Sutun - 1) / 2f) * (AlbumKutusu.En + Aralik);
            float y = -(i / Sutun) * (AlbumKutusu.Boy + Aralik) - AlbumKutusu.Boy / 2f;
            AlbumKutusu.Kur(icerik, new Vector2(x, y), sira, bolum.Sekil, bitti ? Resim(sira, bolum) : null,
                bitti, RekorKaydi.Al(sira), () => BolumSecildi?.Invoke(sira));
        }
    }

    private static List<int> GosterilecekBolumler(out int bitenSayisi)
    {
        var siralar = new List<int>();
        for (int i = 0; i < BolumListesi.Hepsi.Count; i++)
        {
            if (IlerlemeKaydi.BittiMi(i))
                siralar.Add(i);
        }
        bitenSayisi = siralar.Count;

        int siradaki = IlerlemeKaydi.EnIleri;
        if (!IlerlemeKaydi.BittiMi(siradaki))
            siralar.Add(siradaki);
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

    private void Temizle()
    {
        foreach (Transform eski in icerik)
            UnityEngine.Object.Destroy(eski.gameObject);
        foreach (Texture2D gecici in geciciResimler)
            UnityEngine.Object.Destroy(gecici);
        geciciResimler.Clear();
    }
}
