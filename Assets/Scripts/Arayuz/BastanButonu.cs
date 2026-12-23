using System;
using UnityEngine;
using UnityEngine.UI;

public static class BastanButonu
{
    private const float Boyut = 150f;
    private const float IkonOrani = 0.8f;

    public static Button Kur(Transform ust, Vector2 konum, Action basildi)
    {
        Button buton = ArayuzKurucu.Buton("BastanButonu", ust, Renkler.Panel);
        ArayuzKurucu.Ortala((RectTransform)buton.transform, konum.x, konum.y, Boyut, Boyut);

        var ikon = ArayuzKurucu.Resim("Ikon", buton.transform, YenidenIkonu.Al(), Renkler.Yazi);
        ikon.type = Image.Type.Simple;
        ikon.preserveAspect = true;
        ArayuzKurucu.Ortala(ikon.rectTransform, 0f, 0f, Boyut * IkonOrani, Boyut * IkonOrani);

        buton.onClick.AddListener(() => basildi());
        return buton;
    }
}
