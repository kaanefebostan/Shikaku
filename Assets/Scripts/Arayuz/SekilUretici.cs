using UnityEngine;

public static class SekilUretici
{
    private const int Boyut = 64;
    private const int Yaricap = 24;
    private const int CizgiKalinligi = 7;

    private static Sprite dolu;
    private static Sprite cerceve;
    private static Sprite daire;
    private static Sprite cark;
    private static Sprite halka;

    public static Sprite Dolu()
    {
        if (dolu == null)
            dolu = Uret(Yaricap, false);
        return dolu;
    }

    public static Sprite Cerceve()
    {
        if (cerceve == null)
            cerceve = Uret(Yaricap, true);
        return cerceve;
    }

    public static Sprite Daire()
    {
        if (daire == null)
            daire = Uret(Boyut / 2, false);
        return daire;
    }

    public static Sprite Halka()
    {
        if (halka == null)
            halka = HalkaUret();
        return halka;
    }

    public static Sprite Cark()
    {
        if (cark == null)
            cark = CarkUret();
        return cark;
    }

    private static Sprite Uret(int yaricap, bool sadeceKenar)
    {
        var doku = new Texture2D(Boyut, Boyut, TextureFormat.RGBA32, false);
        doku.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < Boyut; y++)
        {
            for (int x = 0; x < Boyut; x++)
            {
                float uzaklik = KenaraUzaklik(x + 0.5f, y + 0.5f, yaricap);
                float gorunurluk = Mathf.Clamp01(0.5f - uzaklik);
                if (sadeceKenar)
                    gorunurluk *= Mathf.Clamp01(uzaklik + CizgiKalinligi + 0.5f);
                doku.SetPixel(x, y, new Color(1f, 1f, 1f, gorunurluk));
            }
        }
        doku.Apply();

        return Sprite.Create(
            doku,
            new Rect(0, 0, Boyut, Boyut),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            Vector4.one * yaricap);
    }

    private static Sprite HalkaUret()
    {
        const int kenar = 128;
        const float kalinlik = 11f;

        var doku = new Texture2D(kenar, kenar, TextureFormat.RGBA32, false);
        doku.wrapMode = TextureWrapMode.Clamp;
        float yari = kenar / 2f;

        for (int y = 0; y < kenar; y++)
        {
            for (int x = 0; x < kenar; x++)
            {
                float dx = x + 0.5f - yari;
                float dy = y + 0.5f - yari;
                float uzaklik = Mathf.Sqrt(dx * dx + dy * dy);
                float gorunurluk = Mathf.Clamp01(yari - 1f - uzaklik + 0.5f)
                    * Mathf.Clamp01(uzaklik - (yari - 1f - kalinlik) + 0.5f);
                doku.SetPixel(x, y, new Color(1f, 1f, 1f, gorunurluk));
            }
        }
        doku.Apply();

        return Sprite.Create(doku, new Rect(0, 0, kenar, kenar), new Vector2(0.5f, 0.5f), 100f);
    }

    private static Sprite CarkUret()
    {
        const int kenar = 128;
        const int disSayisi = 8;
        const float govde = 0.36f;
        const float dis = 0.47f;
        const float delik = 0.15f;

        var doku = new Texture2D(kenar, kenar, TextureFormat.RGBA32, false);
        doku.wrapMode = TextureWrapMode.Clamp;
        float yari = kenar / 2f;

        for (int y = 0; y < kenar; y++)
        {
            for (int x = 0; x < kenar; x++)
            {
                float dx = x + 0.5f - yari;
                float dy = y + 0.5f - yari;
                float uzaklik = Mathf.Sqrt(dx * dx + dy * dy);
                float aci = Mathf.Atan2(dy, dx);
                float disOrani = Mathf.Clamp01((Mathf.Cos(aci * disSayisi) - 0.1f) * 4f);
                float sinir = Mathf.Lerp(govde, dis, disOrani) * kenar;
                float gorunurluk = Mathf.Clamp01(sinir - uzaklik + 0.5f)
                    * Mathf.Clamp01(uzaklik - delik * kenar + 0.5f);
                doku.SetPixel(x, y, new Color(1f, 1f, 1f, gorunurluk));
            }
        }
        doku.Apply();

        return Sprite.Create(doku, new Rect(0, 0, kenar, kenar), new Vector2(0.5f, 0.5f), 100f);
    }

    private static float KenaraUzaklik(float x, float y, int yaricap)
    {
        float yari = Boyut / 2f;
        float dx = Mathf.Abs(x - yari) - (yari - yaricap);
        float dy = Mathf.Abs(y - yari) - (yari - yaricap);
        float disari = new Vector2(Mathf.Max(dx, 0f), Mathf.Max(dy, 0f)).magnitude;
        float iceri = Mathf.Min(Mathf.Max(dx, dy), 0f);
        return disari + iceri - yaricap;
    }
}
