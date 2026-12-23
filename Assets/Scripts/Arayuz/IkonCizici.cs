using System;
using UnityEngine;

public static class IkonCizici
{
    private const int Boyut = 128;
    private const int Ornek = 4;

    public static Sprite Olustur(Func<Vector2, bool> icindeMi)
    {
        var doku = new Texture2D(Boyut, Boyut, TextureFormat.RGBA32, false);
        doku.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < Boyut; y++)
        {
            for (int x = 0; x < Boyut; x++)
                doku.SetPixel(x, y, new Color(1f, 1f, 1f, Kaplama(x, y, icindeMi)));
        }
        doku.Apply();
        return Sprite.Create(doku, new Rect(0, 0, Boyut, Boyut), new Vector2(0.5f, 0.5f));
    }

    private static float Kaplama(int x, int y, Func<Vector2, bool> icindeMi)
    {
        int dolu = 0;
        for (int i = 0; i < Ornek; i++)
        {
            for (int j = 0; j < Ornek; j++)
            {
                var nokta = new Vector2((x + (i + 0.5f) / Ornek) / Boyut - 0.5f, (y + (j + 0.5f) / Ornek) / Boyut - 0.5f);
                if (icindeMi(nokta))
                    dolu++;
            }
        }
        return dolu / (float)(Ornek * Ornek);
    }
}
