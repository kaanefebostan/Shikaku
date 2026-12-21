using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OyunEkrani
{
    private const float TahtaBoyu = 1000f;
    private const float UstButonBoyu = 150f;
    private const string OynanisMetni =
        "Parmağını sürükleyip dikdörtgen çiz. İçinde tek sayı olsun, alanı o sayıya eşit olsun. Silmek için dokun.";

    private readonly TextMeshProUGUI baslik;
    private readonly TextMeshProUGUI aciklama;
    private readonly Button devamButonu;
    private readonly TextMeshProUGUI devamYazisi;
    private readonly GameObject tuvalObjesi;

    public RectTransform Tahta { get; }

    public event Action DevamEdildi;
    public event Action AyarlarAcildi;
    public event Action GeriBasildi;

    public OyunEkrani(Sprite ayarlarIkonu)
    {
        ArayuzKurucu.OlaySistemi();
        Transform tuval = ArayuzKurucu.Tuval("Tuval").transform;
        tuvalObjesi = tuval.gameObject;

        var arkaPlan = ArayuzKurucu.Resim("ArkaPlan", tuval, null, Renkler.ArkaPlan);
        ArayuzKurucu.Doldur(arkaPlan.rectTransform);

        Tahta = ArayuzKurucu.Kutu("Tahta", tuval);
        ArayuzKurucu.Ortala(Tahta, 0f, 0f, TahtaBoyu, TahtaBoyu);

        baslik = ArayuzKurucu.Yazi("Baslik", tuval, "", 80f, Renkler.Yazi);
        ArayuzKurucu.Ortala(baslik.rectTransform, 0f, 640f, 1000f, 120f);

        aciklama = ArayuzKurucu.Yazi("Aciklama", tuval, "", 40f, Renkler.SolukYazi);
        ArayuzKurucu.Ortala(aciklama.rectTransform, 0f, -640f, 960f, 180f);

        devamButonu = ArayuzKurucu.Buton("DevamButonu", tuval, Renkler.Dogru);
        ArayuzKurucu.Ortala((RectTransform)devamButonu.transform, 0f, -800f, 660f, 180f);
        devamButonu.onClick.AddListener(() => DevamEdildi?.Invoke());

        devamYazisi = ArayuzKurucu.Yazi("Yazi", devamButonu.transform, "", 60f, Renkler.ButonYazisi);
        ArayuzKurucu.Doldur(devamYazisi.rectTransform);

        Button ayarlar = AyarlarButonu.Kur(tuval, ayarlarIkonu);
        ((RectTransform)ayarlar.transform).anchoredPosition = new Vector2(440f, 640f);
        ayarlar.onClick.AddListener(() => AyarlarAcildi?.Invoke());

        Button geri = OkButonu.Kur("GeriButonu", tuval, false, UstButonBoyu, Renkler.Panel);
        ((RectTransform)geri.transform).anchoredPosition = new Vector2(-440f, 640f);
        geri.onClick.AddListener(() => GeriBasildi?.Invoke());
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

    public void BolumuHazirla(int bolumNo, int bolumSayisi)
    {
        foreach (Transform eski in Tahta)
            UnityEngine.Object.Destroy(eski.gameObject);

        baslik.text = "Bölüm " + bolumNo + " / " + bolumSayisi;
        baslik.color = Renkler.Yazi;
        aciklama.text = OynanisMetni;
        devamButonu.gameObject.SetActive(false);
    }

    public void KazanmayiGoster(bool sonBolum)
    {
        baslik.text = "Tebrikler!";
        baslik.color = Renkler.Dogru;
        aciklama.text = sonBolum ? "Bütün bölümleri bitirdin!" : "Bulmacayı çözdün.";
        devamYazisi.text = sonBolum ? "Baştan başla" : "Sonraki bölüm";
        devamButonu.gameObject.SetActive(true);
    }
}
