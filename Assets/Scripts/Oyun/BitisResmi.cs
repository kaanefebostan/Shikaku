using System.Collections.Generic;
using UnityEngine;

public class BitisResmi
{
    private const float AcilmaSuresi = 0.6f;

    private readonly SekilliResim gorsel;

    public BitisResmi(RectTransform tahta, TahtaSekli sekil, BolumResmi resim)
    {
        gorsel = ArayuzKurucu.Kutu("BitisResmi", tahta).gameObject.AddComponent<SekilliResim>();
        gorsel.raycastTarget = false;
        ArayuzKurucu.Doldur(gorsel.rectTransform);
        gorsel.Kur(resim.Doku, HucreParcalari(sekil, resim));
        gorsel.gameObject.SetActive(false);
    }

    public void Ac()
    {
        gorsel.gameObject.SetActive(true);
        gorsel.canvasRenderer.SetAlpha(0f);
        gorsel.CrossFadeAlpha(1f, AcilmaSuresi, false);
    }

    private static List<Rect> HucreParcalari(TahtaSekli sekil, BolumResmi resim)
    {
        var parcalar = new List<Rect>();
        for (int y = 0; y < sekil.Boyut; y++)
        {
            for (int x = 0; x < sekil.Boyut; x++)
            {
                if (sekil.Var(x, y))
                    parcalar.Add(resim.Parca(new Dikdortgen(x, y, 1, 1)));
            }
        }
        return parcalar;
    }
}
