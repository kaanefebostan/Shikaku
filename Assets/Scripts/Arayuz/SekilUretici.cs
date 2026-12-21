using UnityEngine;

public static class SekilUretici
{
    private const int Boyut = 64;
    private const int Yaricap = 24;
    private const int CizgiKalinligi = 7;

    private static Sprite dolu;
    private static Sprite cerceve;
    private static Sprite daire;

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
