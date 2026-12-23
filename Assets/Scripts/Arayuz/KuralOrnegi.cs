using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class KuralOrnegi
{
    private const float SayiBoyu = 170f;
    private const float KucukHucre = 46f;
    private const float HucreAraligi = 6f;

    public static void Kur(Transform ust, KuralTuru kural)
    {
        if (kural == KuralTuru.Kare)
            KareKur(ust);
        else if (kural == KuralTuru.Gizli)
            GizliKur(ust);
        else
            DuvarKur(ust);
    }

    private static void KareKur(Transform ust)
    {
        var cerceve = ArayuzKurucu.Resim("Cerceve", ust, SekilUretici.Cerceve(), Renkler.KareSayi);
        ArayuzKurucu.Ortala(cerceve.rectTransform, -270f, 0f, SayiBoyu * 0.8f, SayiBoyu * 0.8f);
        Yazi(ust, "4", 96f, Renkler.KareSayi, -270f, 0f);

        Bloklar(ust, 2, 2, 20f, Renkler.Dogru);
        Yazi(ust, "olur", 40f, Renkler.Dogru, 20f, -110f);

        Bloklar(ust, 4, 1, 250f, Renkler.Hata);
        Yazi(ust, "olmaz", 40f, Renkler.Hata, 250f, -110f);
    }

    private static void GizliKur(Transform ust)
    {
        Halka(ust, -260f, 0.3f);
        Halka(ust, 0f, 0.7f);
        Yazi(ust, "?", 80f, Renkler.Gizli, -260f, 0f);
        Yazi(ust, "?", 80f, Renkler.Gizli, 0f, 0f);
        Yazi(ust, "5", 96f, Renkler.Gizli, 260f, 0f);
        Yazi(ust, "Açıldı!", 40f, Renkler.Gizli, 260f, -110f);
    }

    private static void DuvarKur(Transform ust)
    {
        Bloklar(ust, 2, 2, -200f, Renkler.Hata);
        DuvarCiz(ust, -200f);
        Yazi(ust, "olmaz", 40f, Renkler.Hata, -200f, -110f);

        Bloklar(ust, 1, 2, 174f, Renkler.Dogru);
        Bloklar(ust, 1, 2, 226f, Renkler.Secim);
        DuvarCiz(ust, 200f);
        Yazi(ust, "olur", 40f, Renkler.Dogru, 200f, -110f);
    }

    private static void DuvarCiz(Transform ust, float x)
    {
        var duvar = ArayuzKurucu.Resim("Duvar", ust, SekilUretici.Dolu(), Renkler.Duvar);
        ArayuzKurucu.Ortala(duvar.rectTransform, x, 0f, 12f, 2f * (KucukHucre + HucreAraligi) + 12f);
    }

    private static void Bloklar(Transform ust, int en, int boy, float x, Color renk)
    {
        float adim = KucukHucre + HucreAraligi;
        for (int i = 0; i < en; i++)
        {
            for (int j = 0; j < boy; j++)
            {
                var hucre = ArayuzKurucu.Resim("Hucre", ust, SekilUretici.Dolu(), renk);
                hucre.pixelsPerUnitMultiplier = 3f;
                ArayuzKurucu.Ortala(hucre.rectTransform,
                    x + (i - (en - 1) / 2f) * adim,
                    (j - (boy - 1) / 2f) * adim,
                    KucukHucre, KucukHucre);
            }
        }
    }

    private static void Halka(Transform ust, float x, float doluluk)
    {
        var zemin = ArayuzKurucu.Resim("HalkaZemini", ust, SekilUretici.Halka(), Renkler.GizliHalka);
        zemin.type = Image.Type.Simple;
        ArayuzKurucu.Ortala(zemin.rectTransform, x, 0f, SayiBoyu, SayiBoyu);

        var halka = ArayuzKurucu.Resim("Halka", ust, SekilUretici.Halka(), Renkler.Gizli);
        halka.type = Image.Type.Filled;
        halka.fillMethod = Image.FillMethod.Radial360;
        halka.fillOrigin = (int)Image.Origin360.Top;
        halka.fillAmount = doluluk;
        ArayuzKurucu.Ortala(halka.rectTransform, x, 0f, SayiBoyu, SayiBoyu);
    }

    private static TextMeshProUGUI Yazi(Transform ust, string metin, float boyut, Color renk, float x, float y)
    {
        var yazi = ArayuzKurucu.Yazi("Yazi", ust, metin, boyut, renk);
        ArayuzKurucu.Ortala(yazi.rectTransform, x, y, 220f, 120f);
        return yazi;
    }
}
