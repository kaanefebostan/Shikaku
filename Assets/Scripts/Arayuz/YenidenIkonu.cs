using UnityEngine;

public static class YenidenIkonu
{
    private const int Boyut = 128;
    private const int Ornek = 4;
    private const float Yaricap = 0.3f;
    private const float Kalinlik = 0.1f;
    private const float BoslukBasi = 35f;
    private const float BoslukSonu = 105f;
    private const float OkBoyu = 0.2f;
    private const float OkEni = 0.17f;

    private static Sprite sekil;

    public static Sprite Al()
    {
        if (sekil == null)
            sekil = Olustur();
        return sekil;
    }

    private static Sprite Olustur()
    {
        var doku = new Texture2D(Boyut, Boyut, TextureFormat.RGBA32, false);
        doku.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < Boyut; y++)
        {
            for (int x = 0; x < Boyut; x++)
                doku.SetPixel(x, y, new Color(1f, 1f, 1f, Kaplama(x, y)));
        }
        doku.Apply();
        return Sprite.Create(doku, new Rect(0, 0, Boyut, Boyut), new Vector2(0.5f, 0.5f));
    }

    private static float Kaplama(int x, int y)
    {
        int dolu = 0;
        for (int i = 0; i < Ornek; i++)
        {
            for (int j = 0; j < Ornek; j++)
            {
                var nokta = new Vector2((x + (i + 0.5f) / Ornek) / Boyut - 0.5f, (y + (j + 0.5f) / Ornek) / Boyut - 0.5f);
                if (Halkada(nokta) || Okta(nokta))
                    dolu++;
            }
        }
        return dolu / (float)(Ornek * Ornek);
    }

    private static bool Halkada(Vector2 nokta)
    {
        float yarim = Kalinlik / 2f;
        if (Vector2.Distance(nokta, Kenar(BoslukSonu)) <= yarim)
            return true;
        if (Mathf.Abs(nokta.magnitude - Yaricap) > yarim)
            return false;
        float aci = Mathf.Repeat(Mathf.Atan2(nokta.y, nokta.x) * Mathf.Rad2Deg, 360f);
        return aci < BoslukBasi || aci > BoslukSonu;
    }

    private static bool Okta(Vector2 nokta)
    {
        float radyan = BoslukBasi * Mathf.Deg2Rad;
        Vector2 merkez = Kenar(BoslukBasi);
        var yon = new Vector2(-Mathf.Sin(radyan), Mathf.Cos(radyan));
        var dik = new Vector2(Mathf.Cos(radyan), Mathf.Sin(radyan));
        Vector2 uc = merkez + yon * OkBoyu;
        Vector2 a = merkez + dik * OkEni;
        Vector2 b = merkez - dik * OkEni;
        return Taraf(nokta, a, b) * Taraf(uc, a, b) >= 0f
            && Taraf(nokta, b, uc) * Taraf(a, b, uc) >= 0f
            && Taraf(nokta, uc, a) * Taraf(b, uc, a) >= 0f;
    }

    private static Vector2 Kenar(float aci)
    {
        float radyan = aci * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(radyan), Mathf.Sin(radyan)) * Yaricap;
    }

    private static float Taraf(Vector2 p, Vector2 a, Vector2 b)
    {
        return (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
    }
}
