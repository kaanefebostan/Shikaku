using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AyarlarEkrani
{
    private const int EnUstSira = 10;
    private const int Adim = 5;
    private const float KartEni = 940f;
    private const float KartBoyu = 1040f;
    private const float DeneButonEni = 164f;
    private const float DeneAraligi = 12f;

    private static readonly (string ad, TitresimTuru tur)[] Denemeler =
    {
        ("Tık", TitresimTuru.Tik),
        ("Eşleşme", TitresimTuru.Eslesme),
        ("Doğru", TitresimTuru.Dogru),
        ("Yanlış", TitresimTuru.Yanlis),
        ("Bitiş", TitresimTuru.Bitis)
    };

    private readonly GameObject tuval;
    private readonly Titresim titresim;
    private readonly Slider kaydirici;
    private readonly TextMeshProUGUI degerYazisi;

    public event Action Kapandi;

    public AyarlarEkrani(Titresim titresim)
    {
        this.titresim = titresim;
        Canvas kanvas = ArayuzKurucu.Tuval("AyarlarTuvali");
        kanvas.sortingOrder = EnUstSira;
        tuval = kanvas.gameObject;

        var karartma = ArayuzKurucu.Resim("Karartma", tuval.transform, null, Renkler.Karartma);
        karartma.raycastTarget = true;
        ArayuzKurucu.Doldur(karartma.rectTransform);

        Transform kart = ArayuzKurucu.Resim("Kart", tuval.transform, SekilUretici.Dolu(), Renkler.Panel).transform;
        ArayuzKurucu.Ortala((RectTransform)kart, 0f, 0f, KartEni, KartBoyu);

        Yazi(kart, "Ayarlar", 72f, Renkler.Yazi, 420f, TextAlignmentOptions.Center);
        Yazi(kart, "Titreşim şiddeti", 46f, Renkler.Yazi, 270f, TextAlignmentOptions.Left);
        degerYazisi = Yazi(kart, "", 46f, Renkler.Dogru, 270f, TextAlignmentOptions.Right);

        kaydirici = KaydiriciKurucu.Kur("Siddet", kart, 0f, 100f / Adim);
        ArayuzKurucu.Ortala((RectTransform)kaydirici.transform, 0f, 170f, KartEni - 120f, 80f);
        kaydirici.onValueChanged.AddListener(SiddetDegisti);

        Yazi(kart, "Dene", 46f, Renkler.Yazi, 40f, TextAlignmentOptions.Left);
        DeneButonlariniKur(kart);

        Yazi(kart, NotMetni(), 34f, Renkler.SolukYazi, -200f, TextAlignmentOptions.Center).rectTransform.sizeDelta =
            new Vector2(KartEni - 120f, 150f);

        Button tamam = ArayuzKurucu.Buton("Tamam", kart, Renkler.Dogru);
        ArayuzKurucu.Ortala((RectTransform)tamam.transform, 0f, -410f, 420f, 130f);
        ArayuzKurucu.Doldur(ArayuzKurucu.Yazi("Yazi", tamam.transform, "Tamam", 52f, Renkler.ButonYazisi).rectTransform);
        tamam.onClick.AddListener(Kapat);

        tuval.SetActive(false);
    }

    public void Ac()
    {
        kaydirici.SetValueWithoutNotify(Mathf.Round(titresim.Siddet * 100f / Adim));
        DegeriYaz();
        tuval.SetActive(true);
    }

    private void Kapat()
    {
        tuval.SetActive(false);
        Kapandi?.Invoke();
    }

    private void SiddetDegisti(float deger)
    {
        titresim.Siddet = deger * Adim / 100f;
        AyarKaydi.TitresimSiddeti = titresim.Siddet;
        DegeriYaz();
        titresim.Titret(TitresimTuru.Tik);
    }

    private void DegeriYaz()
    {
        int yuzde = Mathf.RoundToInt(titresim.Siddet * 100f);
        degerYazisi.text = yuzde == 0 ? "Kapalı"
            : yuzde < 35 ? "Hafif %" + yuzde
            : yuzde < 70 ? "Orta %" + yuzde
            : "Güçlü %" + yuzde;
    }

    private void DeneButonlariniKur(Transform kart)
    {
        float toplamEn = Denemeler.Length * DeneButonEni + (Denemeler.Length - 1) * DeneAraligi;
        for (int i = 0; i < Denemeler.Length; i++)
        {
            TitresimTuru tur = Denemeler[i].tur;
            Button buton = ArayuzKurucu.Buton("Dene " + tur, kart, Renkler.BosKare);
            float x = -toplamEn / 2f + DeneButonEni / 2f + i * (DeneButonEni + DeneAraligi);
            ArayuzKurucu.Ortala((RectTransform)buton.transform, x, -50f, DeneButonEni, 110f);
            ArayuzKurucu.Doldur(ArayuzKurucu.Yazi("Yazi", buton.transform, Denemeler[i].ad, 34f, Renkler.Yazi).rectTransform);
            buton.onClick.AddListener(() => titresim.Titret(tur));
        }
    }

    private TextMeshProUGUI Yazi(Transform ust, string metin, float boyut, Color renk, float y, TextAlignmentOptions hiza)
    {
        var yazi = ArayuzKurucu.Yazi("Yazi", ust, metin, boyut, renk);
        yazi.alignment = hiza;
        ArayuzKurucu.Ortala(yazi.rectTransform, 0f, y, KartEni - 120f, 90f);
        return yazi;
    }

    private string NotMetni()
    {
        if (Application.isEditor)
            return "Bilgisayarda titreşim yok. Sarı etiket, telefonun titreyeceği anı ve gücü gösterir.";
        if (!titresim.TelefondaVar)
            return "Bu cihazda titreşim yok.";
        return titresim.GucAyarlanabilir
            ? "Telefonun titreşim gücünü destekliyor."
            : "Bu telefonda güç ayarı yok. Şiddet, titreşimin süresini değiştirir.";
    }
}
