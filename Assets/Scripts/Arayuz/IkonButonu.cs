using System;
using UnityEngine;
using UnityEngine.UI;

public static class IkonButonu
{
    private const float Boyut = 150f;
    private const float IkonOrani = 0.8f;

    public static Button Kur(string ad, Transform ust, Vector2 konum, Sprite ikon, Action basildi)
    {
        Button buton = ArayuzKurucu.Buton(ad, ust, Renkler.Panel);
        ArayuzKurucu.Ortala((RectTransform)buton.transform, konum.x, konum.y, Boyut, Boyut);

        var resim = ArayuzKurucu.Resim("Ikon", buton.transform, ikon, Renkler.Yazi);
        resim.type = Image.Type.Simple;
        resim.preserveAspect = true;
        ArayuzKurucu.Ortala(resim.rectTransform, 0f, 0f, Boyut * IkonOrani, Boyut * IkonOrani);

        buton.onClick.AddListener(() => basildi());
        return buton;
    }
}
