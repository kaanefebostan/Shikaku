using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BitisKarti : MonoBehaviour
{
    private const float KartEni = 920f;
    private const float KartBoyu = 1560f;
    private const float IcEn = KartEni - 140f;
    private const float ResimBoyu = 240f;
    private const float IlkSatirY = 70f;
    private const float SatirAraligi = 56f;
    private const float SatirBelirme = 0.15f;
    private const float SatirBekleme = 0.12f;
    private const float SaymaSuresi = 0.6f;
    private const float AlbumEni = 400f;
    private const float PosterliAlbumEni = 760f;
    private const float AlbumBoyu = 110f;

    private RectTransform kart;
    private Esneme esneme;
    private RectTransform resimAlani;
    private RectTransform satirAlani;
    private TextMeshProUGUI bilgi;
    private TextMeshProUGUI toplam;
    private TextMeshProUGUI rekor;
    private Esneme rekorEsnemesi;
    private Ziplama toplamZiplamasi;
    private Titresim titresim;
    private YildizSirasi yildizSirasi;
    private TextMeshProUGUI devamYazisi;
    private GameObject albumButonu;
    private TextMeshProUGUI albumYazisi;
    private TextMeshProUGUI seriYazisi;

    public event Action DevamEdildi;
    public event Action AlbumAcildi;

    public static BitisKarti Kur(Transform kok, Titresim titresim)
    {
        RectTransform alan = ArayuzKurucu.Kutu("BitisKarti", kok);
        ArayuzKurucu.Doldur(alan);
        var karti = alan.gameObject.AddComponent<BitisKarti>();
        karti.titresim = titresim;
        karti.Olustur(alan);
        alan.gameObject.SetActive(false);
        return karti;
    }

    public void Goster(BitisPuani puan, float sure, int eskiRekor, bool yeniRekor,
        BolumResmi resim, TahtaSekli sekil, Yildizlar sahip, Yildizlar yeni, int hedefSure)
    {
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        esneme.Basla();

        ResmiKur(resim, sekil);
        bilgi.text = "Süre " + SureBicimi.Yaz(sure) + (eskiRekor > 0 ? "   ·   Rekor " + eskiRekor : "");
        toplam.text = "0";
        rekor.gameObject.SetActive(false);
        yildizSirasi.Hazirla(hedefSure);

        StopAllCoroutines();
        StartCoroutine(Oynat(Satirlar(puan), puan.Toplam, yeniRekor, sahip, yeni));
    }

    public void GunlukIcin(bool gunluk, int seri)
    {
        devamYazisi.text = gunluk ? "Menüye dön" : "Sonraki bölüm";
        albumButonu.SetActive(!gunluk);
        seriYazisi.gameObject.SetActive(gunluk);
        seriYazisi.text = seri + " günlük seri!";
    }

    public void PosterIcin(string temaAdi)
    {
        bool acildi = temaAdi != null;
        albumYazisi.text = acildi ? temaAdi + " posteri açıldı!" : "Albüm";
        albumYazisi.color = acildi ? Renkler.Seri : Renkler.Yazi;
        ((RectTransform)albumButonu.transform).sizeDelta = new Vector2(acildi ? PosterliAlbumEni : AlbumEni, AlbumBoyu);
    }

    public void Gizle()
    {
        gameObject.SetActive(false);
    }

    private void Olustur(RectTransform alan)
    {
        var karartma = ArayuzKurucu.Resim("Karartma", alan, null, Renkler.Karartma);
        karartma.raycastTarget = true;
        ArayuzKurucu.Doldur(karartma.rectTransform);

        kart = ArayuzKurucu.Resim("Kart", alan, SekilUretici.Dolu(), Renkler.Panel).rectTransform;
        ArayuzKurucu.Ortala(kart, 0f, 0f, KartEni, KartBoyu);
        esneme = kart.gameObject.AddComponent<Esneme>();
        esneme.enabled = false;

        Yazi(kart, "Tebrikler!", 76f, Renkler.Dogru, 0f, 690f, IcEn, TextAlignmentOptions.Center);

        resimAlani = ArayuzKurucu.Kutu("Resim", kart);
        ArayuzKurucu.Ortala(resimAlani, 0f, 510f, ResimBoyu, ResimBoyu);

        yildizSirasi = new YildizSirasi(kart, 300f);

        bilgi = Yazi(kart, "", 38f, Renkler.SolukYazi, 0f, 145f, IcEn, TextAlignmentOptions.Center);

        satirAlani = ArayuzKurucu.Kutu("Satirlar", kart);
        ArayuzKurucu.Doldur(satirAlani);

        var cizgi = ArayuzKurucu.Resim("Cizgi", kart, null, Renkler.BosKare);
        ArayuzKurucu.Ortala(cizgi.rectTransform, 0f, -200f, IcEn, 4f);
        Yazi(kart, "Toplam", 56f, Renkler.Yazi, 0f, -255f, IcEn, TextAlignmentOptions.Left);
        toplam = Yazi(kart, "0", 64f, Renkler.Seri, 0f, -255f, IcEn, TextAlignmentOptions.Right);
        toplamZiplamasi = toplam.gameObject.AddComponent<Ziplama>();

        rekor = Yazi(kart, "Yeni rekor!", 56f, Renkler.Seri, 0f, -345f, IcEn, TextAlignmentOptions.Center);
        rekorEsnemesi = rekor.gameObject.AddComponent<Esneme>();
        rekorEsnemesi.enabled = false;

        Button devam = ArayuzKurucu.Buton("DevamButonu", kart, Renkler.Dogru);
        ArayuzKurucu.Ortala((RectTransform)devam.transform, 0f, -650f, 560f, 170f);
        devamYazisi = ArayuzKurucu.Yazi("Yazi", devam.transform, "Sonraki bölüm", 60f, Renkler.ButonYazisi);
        ArayuzKurucu.Doldur(devamYazisi.rectTransform);
        devam.onClick.AddListener(() => DevamEdildi?.Invoke());

        Button album = ArayuzKurucu.Buton("KartAlbumButonu", kart, Renkler.BosKare);
        ArayuzKurucu.Ortala((RectTransform)album.transform, 0f, -470f, AlbumEni, AlbumBoyu);
        albumYazisi = ArayuzKurucu.Yazi("Yazi", album.transform, "Albüm", 52f, Renkler.Yazi);
        ArayuzKurucu.Doldur(albumYazisi.rectTransform);
        album.onClick.AddListener(() => AlbumAcildi?.Invoke());
        albumButonu = album.gameObject;

        seriYazisi = Yazi(kart, "", 56f, Renkler.Seri, 0f, -470f, IcEn, TextAlignmentOptions.Center);
        seriYazisi.gameObject.SetActive(false);
    }

    private void ResmiKur(BolumResmi resim, TahtaSekli sekil)
    {
        foreach (Transform eski in resimAlani)
            Destroy(eski.gameObject);

        var kucuk = ArayuzKurucu.Kutu("KucukResim", resimAlani).gameObject.AddComponent<SekilliResim>();
        kucuk.raycastTarget = false;
        ArayuzKurucu.Doldur(kucuk.rectTransform);
        kucuk.Kur(resim.Doku, BitisResmi.HucreParcalari(sekil));
    }

    private static List<(string ad, string deger, Color renk)> Satirlar(BitisPuani puan)
    {
        var satirlar = new List<(string, string, Color)> { ("Dikdörtgenler", "+" + puan.Taban, Renkler.Yazi) };
        if (puan.SeriBonusu > 0)
            satirlar.Add(("Seri bonusu", "+" + puan.SeriBonusu, Renkler.Seri));
        if (puan.Ceza > 0)
            satirlar.Add(("Hata cezası", "−" + puan.Ceza, Renkler.Hata));
        satirlar.Add(("Süre bonusu", "+" + puan.SureBonusu, Renkler.Yazi));
        satirlar.Add(("Hatasız bonusu", puan.HatasizBonusu > 0 ? "+" + puan.HatasizBonusu : "0",
            puan.HatasizBonusu > 0 ? Renkler.Dogru : Renkler.SolukYazi));
        return satirlar;
    }

    private IEnumerator Oynat(List<(string ad, string deger, Color renk)> satirlar, int hedef, bool yeniRekor,
        Yildizlar sahip, Yildizlar yeni)
    {
        yield return yildizSirasi.Doldur(sahip, yeni, titresim);

        foreach (Transform eski in satirAlani)
            Destroy(eski.gameObject);

        var gruplar = new List<CanvasGroup>();
        for (int i = 0; i < satirlar.Count; i++)
        {
            RectTransform satir = ArayuzKurucu.Kutu("Satir", satirAlani);
            ArayuzKurucu.Ortala(satir, 0f, IlkSatirY - i * SatirAraligi, IcEn, SatirAraligi);
            Yazi(satir, satirlar[i].ad, 44f, Renkler.Yazi, 0f, 0f, IcEn, TextAlignmentOptions.Left);
            Yazi(satir, satirlar[i].deger, 44f, satirlar[i].renk, 0f, 0f, IcEn, TextAlignmentOptions.Right);
            var grup = satir.gameObject.AddComponent<CanvasGroup>();
            grup.alpha = 0f;
            gruplar.Add(grup);
        }

        foreach (CanvasGroup grup in gruplar)
        {
            yield return new WaitForSeconds(SatirBekleme);
            titresim.Titret(TitresimTuru.Tik);
            for (float t = 0f; t < SatirBelirme; t += Time.deltaTime)
            {
                grup.alpha = t / SatirBelirme;
                yield return null;
            }
            grup.alpha = 1f;
        }

        for (float t = 0f; t < SaymaSuresi; t += Time.deltaTime)
        {
            toplam.text = Mathf.RoundToInt(hedef * t / SaymaSuresi).ToString();
            yield return null;
        }
        toplam.text = hedef.ToString();
        toplamZiplamasi.Basla();
        titresim.Titret(TitresimTuru.Dogru);

        if (!yeniRekor)
            yield break;

        yield return new WaitForSeconds(SatirBekleme);
        rekor.gameObject.SetActive(true);
        rekorEsnemesi.Basla();
        titresim.Titret(TitresimTuru.Eslesme);
    }

    private static TextMeshProUGUI Yazi(Transform ust, string metin, float boyut, Color renk, float x, float y,
        float en, TextAlignmentOptions hiza)
    {
        var yazi = ArayuzKurucu.Yazi("Yazi", ust, metin, boyut, renk);
        yazi.alignment = hiza;
        ArayuzKurucu.Ortala(yazi.rectTransform, x, y, en, 90f);
        return yazi;
    }
}
