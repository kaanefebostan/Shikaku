using System;
using UnityEngine;
using UnityEngine.UI;

public static class TamEkran
{
    public const float AlanY = -80f;
    public const float AlanEni = 1000f;
    public const float AlanBoyu = 1480f;
    private const float GeriButonBoyu = 150f;

    public static GameObject Kur(string ad, string baslikMetni, int sira, string geriAdi, Action geri)
    {
        Canvas kanvas = ArayuzKurucu.Tuval(ad);
        kanvas.sortingOrder = sira;
        GameObject tuval = kanvas.gameObject;
        SolarakGiris.Ekle(tuval);

        var arkaPlan = ArayuzKurucu.Resim("ArkaPlan", tuval.transform, null, Renkler.ArkaPlan);
        arkaPlan.raycastTarget = true;
        ArayuzKurucu.Doldur(arkaPlan.rectTransform);

        var baslik = ArayuzKurucu.Yazi("Baslik", tuval.transform, baslikMetni, 80f, Renkler.Yazi);
        ArayuzKurucu.Ortala(baslik.rectTransform, 0f, 800f, 600f, 120f);

        Button geriButonu = OkButonu.Kur(geriAdi, tuval.transform, false, GeriButonBoyu, Renkler.Panel);
        ((RectTransform)geriButonu.transform).anchoredPosition = new Vector2(-440f, 800f);
        geriButonu.onClick.AddListener(() => geri());
        return tuval;
    }
}
