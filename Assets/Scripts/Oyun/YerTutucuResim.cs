using UnityEngine;

public static class YerTutucuResim
{
    private const int HucrePikseli = 16;
    private const int SeritKalinligi = 6;

    private static readonly Color32[] Palet =
    {
        new Color32(0x4A, 0x2A, 0x6A, 255),
        new Color32(0x7B, 0x3F, 0x7A, 255),
        new Color32(0xC2, 0x57, 0x7A, 255),
        new Color32(0xFF, 0x8A, 0x5B, 255),
        new Color32(0xFF, 0xB3, 0x47, 255),
        new Color32(0x8E, 0xCA, 0xE6, 255),
        new Color32(0x1F, 0x4E, 0x79, 255),
        new Color32(0x6A, 0x99, 0x4E, 255)
    };

    public static Texture2D Uret(int boyut, int seed)
    {
        int kenar = boyut * HucrePikseli;
        int renkKaymasi = new RastgeleUretec(seed).Sayi(Palet.Length);
        var pikseller = new Color32[kenar * kenar];

        for (int y = 0; y < kenar; y++)
        {
            for (int x = 0; x < kenar; x++)
            {
                int serit = (x + y) / SeritKalinligi;
                pikseller[y * kenar + x] = Palet[(serit + renkKaymasi) % Palet.Length];
            }
        }

        var doku = new Texture2D(kenar, kenar, TextureFormat.RGBA32, false);
        doku.filterMode = FilterMode.Point;
        doku.wrapMode = TextureWrapMode.Clamp;
        doku.SetPixels32(pikseller);
        doku.Apply();
        return doku;
    }
}
