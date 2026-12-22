using UnityEngine;

public static class YildizSekli
{
    private const int Boyut = 128;
    private const int KoseSayisi = 5;
    private const float DisOran = 0.48f;
    private const float IcOran = 0.2f;

    private static Sprite sekil;

    public static Sprite Al()
    {
        if (sekil == null)
            sekil = Uret();
        return sekil;
    }

    private static Sprite Uret()
    {
        Vector2[] koseler = Koseler();
        var doku = new Texture2D(Boyut, Boyut, TextureFormat.RGBA32, false);
        doku.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < Boyut; y++)
        {
            for (int x = 0; x < Boyut; x++)
            {
                var nokta = new Vector2(x + 0.5f, y + 0.5f);
                float uzaklik = KenaraUzaklik(nokta, koseler);
                float gorunurluk = Mathf.Clamp01(IcindeMi(nokta, koseler) ? 0.5f + uzaklik : 0.5f - uzaklik);
                doku.SetPixel(x, y, new Color(1f, 1f, 1f, gorunurluk));
            }
        }
        doku.Apply();
        return Sprite.Create(doku, new Rect(0, 0, Boyut, Boyut), new Vector2(0.5f, 0.5f));
    }

    private static Vector2[] Koseler()
    {
        var koseler = new Vector2[KoseSayisi * 2];
        var merkez = new Vector2(Boyut / 2f, Boyut / 2f - Boyut * 0.03f);
        for (int i = 0; i < koseler.Length; i++)
        {
            float oran = i % 2 == 0 ? DisOran : IcOran;
            float aci = Mathf.PI / 2f + i * Mathf.PI / KoseSayisi;
            koseler[i] = merkez + new Vector2(Mathf.Cos(aci), Mathf.Sin(aci)) * Boyut * oran;
        }
        return koseler;
    }

    private static bool IcindeMi(Vector2 p, Vector2[] koseler)
    {
        bool icinde = false;
        for (int i = 0, j = koseler.Length - 1; i < koseler.Length; j = i++)
        {
            Vector2 a = koseler[i];
            Vector2 b = koseler[j];
            if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x)
                icinde = !icinde;
        }
        return icinde;
    }

    private static float KenaraUzaklik(Vector2 p, Vector2[] koseler)
    {
        float enYakin = float.MaxValue;
        for (int i = 0, j = koseler.Length - 1; i < koseler.Length; j = i++)
        {
            Vector2 kenar = koseler[i] - koseler[j];
            float t = Mathf.Clamp01(Vector2.Dot(p - koseler[j], kenar) / kenar.sqrMagnitude);
            enYakin = Mathf.Min(enYakin, Vector2.Distance(p, koseler[j] + kenar * t));
        }
        return enYakin;
    }
}
