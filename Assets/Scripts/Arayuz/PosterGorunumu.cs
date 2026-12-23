using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class PosterGorunumu
{
    public const float Oran = 2.5f;
    private const int Sutun = 5;
    private const float Aralik = 6f;

    public static void Kur(RectTransform alan, Texture2D poster, IReadOnlyList<Texture2D> resimler)
    {
        if (poster != null)
        {
            var tek = ArayuzKurucu.Kutu("Poster", alan).gameObject.AddComponent<RawImage>();
            tek.texture = poster;
            tek.raycastTarget = false;
            ArayuzKurucu.Doldur(tek.rectTransform);
            return;
        }

        int satir = (resimler.Count + Sutun - 1) / Sutun;
        Vector2 boyut = alan.rect.size;
        float kenar = Mathf.Min((boyut.x - (Sutun - 1) * Aralik) / Sutun, (boyut.y - (satir - 1) * Aralik) / satir);
        for (int i = 0; i < resimler.Count; i++)
        {
            var parca = ArayuzKurucu.Kutu("Parca", alan).gameObject.AddComponent<RawImage>();
            parca.texture = resimler[i];
            parca.raycastTarget = false;
            float x = (i % Sutun - (Sutun - 1) / 2f) * (kenar + Aralik);
            float y = -((i / Sutun) - (satir - 1) / 2f) * (kenar + Aralik);
            ArayuzKurucu.Ortala(parca.rectTransform, x, y, kenar, kenar);
        }
    }
}
