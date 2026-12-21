using UnityEngine;
using UnityEngine.UI;

public static class AyarlarButonu
{
    private const float Boyut = 120f;
    private const float CizgiEni = 64f;
    private const float CizgiBoyu = 8f;
    private const float DugmeBoyu = 24f;

    public static Button Kur(Transform ust, Sprite ikon)
    {
        Button buton = ArayuzKurucu.Buton("AyarlarButonu", ust, Renkler.Panel);
        ((RectTransform)buton.transform).sizeDelta = new Vector2(Boyut, Boyut);

        if (ikon != null)
        {
            var resim = ArayuzKurucu.Resim("Ikon", buton.transform, ikon, Renkler.Yazi);
            resim.type = Image.Type.Simple;
            resim.preserveAspect = true;
            ArayuzKurucu.Ortala(resim.rectTransform, 0f, 0f, Boyut * 0.6f, Boyut * 0.6f);
            return buton;
        }

        Cizgi(buton.transform, 16f, 12f);
        Cizgi(buton.transform, -16f, -12f);
        return buton;
    }

    private static void Cizgi(Transform ust, float y, float dugmeX)
    {
        var cizgi = ArayuzKurucu.Resim("Cizgi", ust, SekilUretici.Dolu(), Renkler.Yazi);
        ArayuzKurucu.Ortala(cizgi.rectTransform, 0f, y, CizgiEni, CizgiBoyu);

        var dugme = ArayuzKurucu.Resim("Dugme", ust, SekilUretici.Daire(), Renkler.Yazi);
        dugme.type = Image.Type.Simple;
        ArayuzKurucu.Ortala(dugme.rectTransform, dugmeX, y, DugmeBoyu, DugmeBoyu);
    }
}
