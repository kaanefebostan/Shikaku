using System.Collections.Generic;
using UnityEngine;

public class BolumResmi
{
    private const int HucrePikseli = 16;
    private const float EnAzParlaklik = 0.45f;

    private readonly int boyut;
    private readonly bool gecici;
    private readonly Color32[] pikseller;

    public Texture2D Doku { get; }

    public BolumResmi(Texture2D hazirResim, Bolum bolum)
    {
        boyut = bolum.Sekil.Boyut;
        gecici = hazirResim == null;
        Doku = gecici ? YerTutucuResim.Uret(boyut, bolum.Seed) : hazirResim;

        pikseller = ResimOkuyucu.PikselleriOku(Doku);

        int beklenen = boyut * HucrePikseli;
        if (Doku.width != beklenen || Doku.height != beklenen)
            Debug.LogWarning(Doku.name + " " + beklenen + "x" + beklenen + " olmali, ama "
                + Doku.width + "x" + Doku.height + ".");
    }

    public Rect Parca(Dikdortgen d)
    {
        return Parca(d, boyut);
    }

    public static Rect Parca(Dikdortgen d, int boyut)
    {
        float hucre = 1f / boyut;
        return new Rect(
            d.X * hucre,
            1f - (d.Y + d.Boy) * hucre,
            d.En * hucre,
            d.Boy * hucre);
    }

    public Color BaskinRenk(Dikdortgen d)
    {
        Rect parca = Parca(d);
        int x0 = Mathf.Clamp(Mathf.RoundToInt(parca.xMin * Doku.width), 0, Doku.width - 1);
        int x1 = Mathf.Clamp(Mathf.RoundToInt(parca.xMax * Doku.width), x0 + 1, Doku.width);
        int y0 = Mathf.Clamp(Mathf.RoundToInt(parca.yMin * Doku.height), 0, Doku.height - 1);
        int y1 = Mathf.Clamp(Mathf.RoundToInt(parca.yMax * Doku.height), y0 + 1, Doku.height);

        var sayilar = new Dictionary<int, int>();
        Color32 baskin = pikseller[y0 * Doku.width + x0];
        int enCok = 0;
        for (int y = y0; y < y1; y++)
        {
            for (int x = x0; x < x1; x++)
            {
                Color32 piksel = pikseller[y * Doku.width + x];
                int anahtar = (piksel.r << 16) | (piksel.g << 8) | piksel.b;
                sayilar.TryGetValue(anahtar, out int adet);
                sayilar[anahtar] = ++adet;
                if (adet > enCok)
                {
                    enCok = adet;
                    baskin = piksel;
                }
            }
        }
        return Aydinlat(baskin);
    }

    private static Color Aydinlat(Color renk)
    {
        Color.RGBToHSV(renk, out float ton, out float doygunluk, out float parlaklik);
        return Color.HSVToRGB(ton, doygunluk, Mathf.Max(parlaklik, EnAzParlaklik));
    }

    public Color32 RastgeleRenk(Dikdortgen d, System.Random rastgele)
    {
        Rect parca = Parca(d);
        int x = (int)((parca.x + rastgele.NextDouble() * parca.width) * Doku.width);
        int y = (int)((parca.y + rastgele.NextDouble() * parca.height) * Doku.height);
        x = Mathf.Clamp(x, 0, Doku.width - 1);
        y = Mathf.Clamp(y, 0, Doku.height - 1);
        return pikseller[y * Doku.width + x];
    }

    public void Temizle()
    {
        if (gecici)
            Object.Destroy(Doku);
    }
}
