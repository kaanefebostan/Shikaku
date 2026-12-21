using UnityEngine;
using UnityEngine.UI;

public static class AyarlarButonu
{
    private const float Boyut = 150f;
    private const float IkonOrani = 0.72f;

    public static Button Kur(Transform ust, Sprite ikon)
    {
        Button buton = ArayuzKurucu.Buton("AyarlarButonu", ust, Renkler.Panel);
        ((RectTransform)buton.transform).sizeDelta = new Vector2(Boyut, Boyut);

        var resim = ArayuzKurucu.Resim("Ikon", buton.transform, ikon != null ? ikon : SekilUretici.Cark(), Renkler.Yazi);
        resim.type = Image.Type.Simple;
        resim.preserveAspect = true;
        ArayuzKurucu.Ortala(resim.rectTransform, 0f, 0f, Boyut * IkonOrani, Boyut * IkonOrani);
        return buton;
    }
}
