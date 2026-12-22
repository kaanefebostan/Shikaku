using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BaslangicEkrani
{
    private const float VitrinBoyu = 640f;
    private const float ButonEni = 600f;
    private const float ButonBoyu = 200f;
    private const float YaziKaymasi = 4f;
    private const float KucukButonX = 210f;
    private const float KucukButonEni = 380f;
    private const float KucukButonBoyu = 140f;

    private readonly GameObject tuval;
    private readonly TextMeshProUGUI yildizSayisi;

    public event Action OynaBasildi;
    public event Action AlbumBasildi;
    public event Action BolumlerBasildi;

    public BaslangicEkrani(Sprite oynaGorseli)
    {
        ArayuzKurucu.OlaySistemi();
        tuval = ArayuzKurucu.Tuval("BaslangicTuvali").gameObject;
        SolarakGiris.Ekle(tuval);
        Transform ust = tuval.transform;

        var arkaPlan = ArayuzKurucu.Resim("ArkaPlan", ust, null, Renkler.ArkaPlan);
        ArayuzKurucu.Doldur(arkaPlan.rectTransform);

        var baslik = ArayuzKurucu.Yazi("Baslik", ust, "Shikaku", 170f, Renkler.Yazi);
        ArayuzKurucu.Ortala(baslik.rectTransform, 0f, 680f, 1000f, 220f);

        var altBaslik = ArayuzKurucu.Yazi("AltBaslik", ust, "Bulmacayı çöz, gizli resmi aç", 48f, Renkler.SolukYazi);
        ArayuzKurucu.Ortala(altBaslik.rectTransform, 0f, 540f, 1000f, 80f);

        RectTransform vitrin = ArayuzKurucu.Kutu("Vitrin", ust);
        ArayuzKurucu.Ortala(vitrin, 0f, 80f, VitrinBoyu, VitrinBoyu);
        new VitrinTahtasi(vitrin);

        OynaButonuKur(ust, oynaGorseli);
        KucukButon(ust, "BolumlerButonu", "Bölümler", -KucukButonX, () => BolumlerBasildi?.Invoke());
        KucukButon(ust, "AlbumButonu", "Albüm", KucukButonX, () => AlbumBasildi?.Invoke());
        yildizSayisi = YildizRozeti(ust);
        YildizlariYaz();
        GuvenliAlan.Uygula(ust);
    }

    public void Goster()
    {
        YildizlariYaz();
        tuval.SetActive(true);
    }

    public void Gizle()
    {
        tuval.SetActive(false);
    }

    private static TextMeshProUGUI YildizRozeti(Transform ust)
    {
        var rozet = ArayuzKurucu.Resim("YildizRozeti", ust, SekilUretici.Dolu(), Renkler.Panel).rectTransform;
        ArayuzKurucu.Ortala(rozet, 380f, 860f, 240f, 100f);

        var yildiz = ArayuzKurucu.Resim("Yildiz", rozet, YildizSekli.Al(), Renkler.Seri);
        ArayuzKurucu.Ortala(yildiz.rectTransform, -62f, 2f, 84f, 84f);

        TextMeshProUGUI sayi = ArayuzKurucu.Yazi("Sayi", rozet, "", 56f, Renkler.Yazi);
        ArayuzKurucu.Ortala(sayi.rectTransform, 30f, 0f, 130f, 90f);
        return sayi;
    }

    private void YildizlariYaz()
    {
        yildizSayisi.text = YildizKaydi.Toplam().ToString();
    }

    private static void KucukButon(Transform ust, string ad, string metin, float x, Action basildi)
    {
        Button buton = ArayuzKurucu.Buton(ad, ust, Renkler.Panel);
        ArayuzKurucu.Ortala((RectTransform)buton.transform, x, -740f, KucukButonEni, KucukButonBoyu);
        buton.onClick.AddListener(() => basildi());

        var yazi = ArayuzKurucu.Yazi("Yazi", buton.transform, metin, 60f, Renkler.Yazi);
        ArayuzKurucu.Doldur(yazi.rectTransform);
    }

    private void OynaButonuKur(Transform ust, Sprite gorsel)
    {
        bool gorselVar = gorsel != null;
        Button buton = ArayuzKurucu.Buton("OynaButonu", ust, gorselVar ? Color.white : Renkler.Turuncu);
        ArayuzKurucu.Ortala((RectTransform)buton.transform, 0f, -520f, ButonEni, ButonBoyu);
        buton.onClick.AddListener(() => OynaBasildi?.Invoke());

        if (gorselVar)
        {
            buton.image.sprite = gorsel;
            buton.image.type = Image.Type.Simple;
            buton.image.preserveAspect = true;
        }

        var yazi = ArayuzKurucu.Yazi("Yazi", buton.transform, "Oyna", 92f, Renkler.OynaYazisi);
        ArayuzKurucu.Doldur(yazi.rectTransform);
        yazi.rectTransform.anchoredPosition = new Vector2(0f, YaziKaymasi);
    }
}
