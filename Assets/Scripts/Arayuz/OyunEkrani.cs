using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OyunEkrani
{
    private const float TahtaBoyu = 1000f;
    private const float UstButonBoyu = 150f;
    private const float UstSiraY = 710f;
    private const int SonSaniyeler = 10;
    private static readonly Vector2 BastanKonumu = new Vector2(280f, UstSiraY);
    private static readonly Vector2 IpucuKonumu = new Vector2(-280f, UstSiraY);
    private const string OynanisMetni =
        "Parmağını sürükleyip dikdörtgen çiz. İçinde tek sayı olsun, alanı o sayıya eşit olsun. Silmek için dokun.";

    private readonly TextMeshProUGUI baslik;
    private readonly TextMeshProUGUI aciklama;
    private readonly TextMeshProUGUI puanYazisi;
    private readonly TextMeshProUGUI sureYazisi;
    private int gosterilenSaniye = -1;
    private int hedefSure;
    private readonly Ziplama puanZiplamasi;
    private readonly GameObject tuvalObjesi;
    private readonly GameObject bastan;
    private readonly GameObject ipucu;

    public RectTransform Tahta { get; }

    public event Action AyarlarAcildi;
    public event Action GeriBasildi;
    public event Action BastanBasildi;
    public event Action IpucuBasildi;

    public OyunEkrani(Sprite ayarlarIkonu)
    {
        ArayuzKurucu.OlaySistemi();
        Transform tuval = ArayuzKurucu.Tuval("Tuval").transform;
        tuvalObjesi = tuval.gameObject;
        SolarakGiris.Ekle(tuvalObjesi);

        var arkaPlan = ArayuzKurucu.Resim("ArkaPlan", tuval, null, Renkler.ArkaPlan);
        ArayuzKurucu.Doldur(arkaPlan.rectTransform);

        Tahta = ArayuzKurucu.Kutu("Tahta", tuval);
        ArayuzKurucu.Ortala(Tahta, 0f, 0f, TahtaBoyu, TahtaBoyu);
        ArayuzKurucu.AltTuval(Tahta);

        baslik = ArayuzKurucu.Yazi("Baslik", tuval, "", 80f, Renkler.Yazi);
        ArayuzKurucu.Ortala(baslik.rectTransform, 0f, UstSiraY, 1000f, 120f);

        aciklama = ArayuzKurucu.Yazi("Aciklama", tuval, "", 40f, Renkler.SolukYazi);
        ArayuzKurucu.Ortala(aciklama.rectTransform, 0f, -700f, 960f, 180f);

        puanYazisi = ArayuzKurucu.Yazi("Puan", tuval, "", 44f, Renkler.Seri);
        ArayuzKurucu.Ortala(puanYazisi.rectTransform, -190f, 548f, 280f, 60f);
        puanZiplamasi = puanYazisi.gameObject.AddComponent<Ziplama>();
        ArayuzKurucu.AltTuval(puanYazisi);

        sureYazisi = ArayuzKurucu.Yazi("Sure", tuval, "", 44f, Renkler.SolukYazi);
        ArayuzKurucu.Ortala(sureYazisi.rectTransform, 170f, 548f, 380f, 60f);
        ArayuzKurucu.AltTuval(sureYazisi);

        Button ayarlar = AyarlarButonu.Kur(tuval, ayarlarIkonu);
        ((RectTransform)ayarlar.transform).anchoredPosition = new Vector2(440f, UstSiraY);
        ayarlar.onClick.AddListener(() => AyarlarAcildi?.Invoke());

        Button geri = OkButonu.Kur("GeriButonu", tuval, false, UstButonBoyu, Renkler.Panel);
        ((RectTransform)geri.transform).anchoredPosition = new Vector2(-440f, UstSiraY);
        geri.onClick.AddListener(() => GeriBasildi?.Invoke());

        bastan = BastanButonu.Kur(tuval, BastanKonumu, () => BastanBasildi?.Invoke()).gameObject;
        ipucu = IkonButonu.Kur("IpucuButonu", tuval, IpucuKonumu, AmpulIkonu.Al(), () => IpucuBasildi?.Invoke()).gameObject;
        GuvenliAlan.Uygula(tuval);
    }

    public bool Gorunur => tuvalObjesi.activeSelf;

    public void Goster()
    {
        tuvalObjesi.SetActive(true);
    }

    public void Gizle()
    {
        tuvalObjesi.SetActive(false);
    }

    public Transform Kok => tuvalObjesi.transform;

    public void BolumuHazirla(string baslikMetni, int yeniHedefSure)
    {
        hedefSure = yeniHedefSure;
        gosterilenSaniye = -1;
        foreach (Transform eski in Tahta)
            UnityEngine.Object.Destroy(eski.gameObject);

        baslik.text = baslikMetni;
        baslik.color = Renkler.Yazi;
        aciklama.text = OynanisMetni;
        bastan.SetActive(true);
        ipucu.SetActive(true);
        PuaniGoster(0, false);
        SureyiGoster(0f);
    }

    public void PuaniGoster(int puan, bool zipla)
    {
        puanYazisi.text = puan + " puan";
        if (zipla)
            puanZiplamasi.Basla();
    }

    public void SureyiGoster(float saniye)
    {
        int tamSaniye = Mathf.FloorToInt(saniye);
        if (tamSaniye == gosterilenSaniye)
            return;

        gosterilenSaniye = tamSaniye;
        sureYazisi.text = HedefliSure.Yaz(saniye, hedefSure);
        sureYazisi.color = Renkler.SolukYazi;
    }

    public void GeriSayimGoster(float kalan)
    {
        int tamSaniye = Mathf.CeilToInt(kalan);
        if (tamSaniye == gosterilenSaniye)
            return;

        gosterilenSaniye = tamSaniye;
        sureYazisi.text = SureBicimi.Yaz(tamSaniye);
        sureYazisi.color = tamSaniye <= SonSaniyeler ? Renkler.Hata : Renkler.Yazi;
    }

    public void IpucuGoster(bool gorunur)
    {
        ipucu.SetActive(gorunur);
    }

    public void KazanmayiGoster()
    {
        baslik.text = "Tebrikler!";
        baslik.color = Renkler.Dogru;
        aciklama.text = "";
        bastan.SetActive(false);
        ipucu.SetActive(false);
    }
}
