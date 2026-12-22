using UnityEngine;

public static class YildizSekli
{
    private const int Boyut = 128;
    private const int KoseSayisi = 5;
    private const float DisOran = 0.37f;
    private const float IcOran = 0.2f;
    private const float Yuvarlama = 11f;
    private const float AltGolge = 0.84f;
    private const float HaleGucu = 0.55f;

    private static Sprite sekil;
    private static Sprite hale;

    public static Sprite Al()
    {
        if (sekil == null)
            sekil = Olustur(YildizPikseli);
        return sekil;
    }

    public static Sprite Hale()
    {
        if (hale == null)
            hale = Olustur(HalePikseli);
        return hale;
    }

    private static Sprite Olustur(System.Func<Vector2, Vector2[], Color> piksel)
    {
        Vector2[] koseler = Koseler();
        var doku = new Texture2D(Boyut, Boyut, TextureFormat.RGBA32, false);
        doku.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < Boyut; y++)
        {
            for (int x = 0; x < Boyut; x++)
                doku.SetPixel(x, y, piksel(new Vector2(x + 0.5f, y + 0.5f), koseler));
        }
        doku.Apply();
        return Sprite.Create(doku, new Rect(0, 0, Boyut, Boyut), new Vector2(0.5f, 0.5f));
    }

    private static Color YildizPikseli(Vector2 nokta, Vector2[] koseler)
    {
        float uzaklik = IsaretliUzaklik(nokta, koseler) - Yuvarlama;
        float gorunurluk = Mathf.Clamp01(0.5f - uzaklik);
        float parlaklik = Mathf.Lerp(AltGolge, 1f, nokta.y / Boyut);
        return new Color(parlaklik, parlaklik, parlaklik, gorunurluk);
    }

    private static Color HalePikseli(Vector2 nokta, Vector2[] koseler)
    {
        float uzaklik = Vector2.Distance(nokta, new Vector2(Boyut / 2f, Boyut / 2f)) / (Boyut / 2f);
        float gorunurluk = Mathf.Clamp01(1f - uzaklik);
        return new Color(1f, 1f, 1f, gorunurluk * gorunurluk * HaleGucu);
    }

    private static Vector2[] Koseler()
    {
        var koseler = new Vector2[KoseSayisi * 2];
        var merkez = new Vector2(Boyut / 2f, Boyut / 2f - Boyut * 0.025f);
        for (int i = 0; i < koseler.Length; i++)
        {
            float oran = i % 2 == 0 ? DisOran : IcOran;
            float aci = Mathf.PI / 2f + i * Mathf.PI / KoseSayisi;
            koseler[i] = merkez + new Vector2(Mathf.Cos(aci), Mathf.Sin(aci)) * Boyut * oran;
        }
        return koseler;
    }

    private static float IsaretliUzaklik(Vector2 p, Vector2[] koseler)
    {
        float enYakin = float.MaxValue;
        bool icinde = false;
        for (int i = 0, j = koseler.Length - 1; i < koseler.Length; j = i++)
        {
            Vector2 a = koseler[i];
            Vector2 b = koseler[j];
            Vector2 kenar = a - b;
            float t = Mathf.Clamp01(Vector2.Dot(p - b, kenar) / kenar.sqrMagnitude);
            enYakin = Mathf.Min(enYakin, Vector2.Distance(p, b + kenar * t));
            if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x)
                icinde = !icinde;
        }
        return icinde ? -enYakin : enYakin;
    }
}
