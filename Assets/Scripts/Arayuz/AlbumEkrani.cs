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
    private const float BaslikBoyu = 110f;
    private const float PosterEni = 960f;
    private const float PosterBoyu = PosterEni / PosterGorunumu.Oran;

    private readonly GameObject tuval;
    private readonly KaydirmaliAlan alan;
    private readonly TextMeshProUGUI sayiYazisi;
    private readonly Func<int, Texture2D> hazirResim;
    private readonly Func<int, Texture2D> posterResmi;
    private readonly PosterEkrani posterEkrani = new PosterEkrani();
    private readonly List<Texture2D> geciciResimler = new List<Texture2D>();

    public bool Acik => tuval.activeSelf;

    public event Action<int> BolumSecildi;
    public event Action Kapandi;

    public AlbumEkrani(Func<int, Texture2D> hazirResim, Func<int, Texture2D> posterResmi)
    {
        this.hazirResim = hazirResim;
        this.posterResmi = posterResmi;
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

    public void Geri()
    {
        if (posterEkrani.Acik)
            posterEkrani.Kapat();
        else
            Kapat();
    }

    public void Kapat()
    {
        posterEkrani.Kapat();
        tuval.SetActive(false);
        ResimleriSil();
        alan.Temizle(0f);
        Kapandi?.Invoke();
    }

    private void Yenile()
    {
        ResimleriSil();
        var gruplar = new List<(int grup, List<int> siralar)>();
        int enIleri = IlerlemeKaydi.EnIleri;
        int biten = 0;
        float boy = 0f;
        for (int grup = 0; grup <= Temalar.Grup(enIleri); grup++)
        {
            List<int> siralar = GrupSiralari(grup, enIleri);
            if (siralar.Count == 0)
                continue;

            biten += TemaKaydi.Biten(grup);
            gruplar.Add((grup, siralar));
            boy += GrupBoyu(grup, siralar.Count);
        }

        sayiYazisi.text = biten + " resim";
        alan.Temizle(boy);
        float y = 0f;
        foreach (var (grup, siralar) in gruplar)
            y = GrupKur(grup, siralar, y);
    }

    private static List<int> GrupSiralari(int grup, int enIleri)
    {
        var siralar = new List<int>();
        int ilk = Temalar.IlkSira(grup);
        for (int sira = ilk; sira < ilk + Temalar.TemaBoyu && sira <= enIleri; sira++)
        {
            if (IlerlemeKaydi.BittiMi(sira) || sira == enIleri)
                siralar.Add(sira);
        }
        return siralar;
    }

    private static float GrupBoyu(int grup, int adet)
    {
        int satir = (adet + Sutun - 1) / Sutun;
        float poster = TemaKaydi.TamamMi(grup) ? PosterBoyu + Aralik : 0f;
        return BaslikBoyu + poster + satir * (AlbumKutusu.Boy + Aralik);
    }

    private float GrupKur(int grup, List<int> siralar, float y)
    {
        bool tamam = TemaKaydi.TamamMi(grup);
        Baslik(Temalar.Ad(grup), TextAlignmentOptions.Left, Renkler.Yazi, y);
        Baslik(TemaKaydi.Biten(grup) + " / " + Temalar.TemaBoyu, TextAlignmentOptions.Right,
            tamam ? Renkler.Seri : Renkler.SolukYazi, y);
        y -= BaslikBoyu;

        if (tamam)
        {
            PosterKur(grup, y);
            y -= PosterBoyu + Aralik;
        }

        for (int i = 0; i < siralar.Count; i++)
        {
            int sira = siralar[i];
            Bolum bolum = BolumListesi.Al(sira);
            bool bitti = IlerlemeKaydi.BittiMi(sira);
            float x = (i % Sutun - (Sutun - 1) / 2f) * (AlbumKutusu.En + Aralik);
            float kutuY = y - (i / Sutun) * (AlbumKutusu.Boy + Aralik) - AlbumKutusu.Boy / 2f;
            AlbumKutusu.Kur(alan.Icerik, new Vector2(x, kutuY), sira, bolum.Sekil, bitti ? Resim(sira, bolum) : null,
                bitti, RekorKaydi.Al(sira), () => BolumSecildi?.Invoke(sira));
        }
        return y - (siralar.Count + Sutun - 1) / Sutun * (AlbumKutusu.Boy + Aralik);
    }

    private void Baslik(string metin, TextAlignmentOptions hiza, Color renk, float y)
    {
        TextMeshProUGUI yazi = ArayuzKurucu.Yazi("TemaBasligi", alan.Icerik, metin, 60f, renk);
        yazi.alignment = hiza;
        UsteYasla(yazi.rectTransform, y - BaslikBoyu / 2f, TamEkran.AlanEni - 60f, BaslikBoyu);
    }

    private void PosterKur(int grup, float y)
    {
        List<Texture2D> resimler = GrupResimleri(grup);
        Button buton = ArayuzKurucu.Buton("Poster " + Temalar.Ad(grup), alan.Icerik, Renkler.Panel);
        UsteYasla((RectTransform)buton.transform, y - PosterBoyu / 2f, PosterEni, PosterBoyu);
        RectTransform ic = ArayuzKurucu.Kutu("Ic", buton.transform);
        ArayuzKurucu.Ortala(ic, 0f, 0f, PosterEni - 30f, PosterBoyu - 30f);
        PosterGorunumu.Kur(ic, posterResmi(grup), resimler);
        buton.onClick.AddListener(() => posterEkrani.Ac(Temalar.Ad(grup), posterResmi(grup), resimler));
    }

    private List<Texture2D> GrupResimleri(int grup)
    {
        var resimler = new List<Texture2D>();
        int ilk = Temalar.IlkSira(grup);
        for (int sira = ilk; sira < ilk + Temalar.TemaBoyu; sira++)
            resimler.Add(Resim(sira, BolumListesi.Al(sira)));
        return resimler;
    }

    private static void UsteYasla(RectTransform kutu, float y, float en, float boy)
    {
        kutu.anchorMin = new Vector2(0.5f, 1f);
        kutu.anchorMax = new Vector2(0.5f, 1f);
        kutu.pivot = new Vector2(0.5f, 0.5f);
        kutu.sizeDelta = new Vector2(en, boy);
        kutu.anchoredPosition = new Vector2(0f, y);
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
