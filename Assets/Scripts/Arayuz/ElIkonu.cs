using UnityEngine;

public static class ElIkonu
{
    private const int Boyut = 192;
    private const int Ornek = 4;
    private const float Kontur = 0.032f;
    private const float IcCizgi = 0.011f;

    private static readonly Color Dolgu = Color.white;
    private static readonly Color Golge = new Color(0.84f, 0.87f, 0.96f, 1f);
    private static readonly Color Cizgi = new Color(0.1f, 0.11f, 0.24f, 1f);
    private static readonly Color Manset = new Color(0.55f, 0.72f, 1f, 1f);

    private static readonly Vector2 ParmakAlti = new Vector2(0.0f, -0.04f);
    private static readonly Vector2 ParmakUstu = new Vector2(0.0f, 0.3f);
    private const float ParmakYaricapi = 0.082f;
    private static readonly Vector2[] KivrikBas = { new Vector2(0.07f, -0.07f), new Vector2(0.07f, -0.165f), new Vector2(0.07f, -0.255f) };
    private static readonly Vector2[] KivrikSon = { new Vector2(0.2f, -0.07f), new Vector2(0.205f, -0.165f), new Vector2(0.19f, -0.255f) };
    private const float KivrikYaricapi = 0.068f;
    private static readonly Vector2 BasparmakKoku = new Vector2(-0.08f, -0.2f);
    private static readonly Vector2 BasparmakUcu = new Vector2(-0.19f, -0.08f);
    private const float BasparmakYaricapi = 0.068f;
    private static readonly Vector2 AvucMerkezi = new Vector2(0.03f, -0.2f);
    private static readonly Vector2 AvucYarisi = new Vector2(0.16f, 0.17f);
    private const float AvucKosesi = 0.09f;
    private static readonly Vector2 MansetMerkezi = new Vector2(0.03f, -0.405f);
    private static readonly Vector2 MansetYarisi = new Vector2(0.165f, 0.055f);
    private const float MansetKosesi = 0.03f;

    public static readonly Vector2 UcNoktasi = new Vector2(0.5f, 0.5f + 0.3f + ParmakYaricapi + Kontur * 0.5f);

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
                doku.SetPixel(x, y, Ortala(x, y));
        }
        doku.Apply();
        return Sprite.Create(doku, new Rect(0, 0, Boyut, Boyut), new Vector2(0.5f, 0.5f));
    }

    private static Color Ortala(int x, int y)
    {
        Color toplam = Color.clear;
        for (int i = 0; i < Ornek; i++)
        {
            for (int j = 0; j < Ornek; j++)
            {
                var nokta = new Vector2((x + (i + 0.5f) / Ornek) / Boyut - 0.5f, (y + (j + 0.5f) / Ornek) / Boyut - 0.5f);
                Color renk = Renk(nokta);
                toplam += new Color(renk.r * renk.a, renk.g * renk.a, renk.b * renk.a, renk.a);
            }
        }
        toplam /= Ornek * Ornek;
        return toplam.a > 0f ? new Color(toplam.r / toplam.a, toplam.g / toplam.a, toplam.b / toplam.a, toplam.a) : Color.clear;
    }

    private static Color Renk(Vector2 p)
    {
        float manset = KutuUzakligi(p, MansetMerkezi, MansetYarisi, MansetKosesi);
        float el = ElUzakligi(p);
        float hepsi = Mathf.Min(el, manset);
        if (hepsi > Kontur)
            return Color.clear;
        if (hepsi > 0f)
            return Cizgi;
        if (manset <= 0f)
            return Mathf.Abs(manset) < IcCizgi || Mathf.Abs(el) < IcCizgi ? Cizgi : Manset;
        if (IcCizgiMi(p))
            return Cizgi;

        float golge = Mathf.Clamp01((0.15f - p.y) * 1.6f + (p.x - 0.05f) * 0.8f);
        return Color.Lerp(Dolgu, Golge, golge);
    }

    private static float ElUzakligi(Vector2 p)
    {
        float d = Kapsul(p, ParmakAlti, ParmakUstu, ParmakYaricapi);
        d = Mathf.Min(d, KutuUzakligi(p, AvucMerkezi, AvucYarisi, AvucKosesi));
        d = Mathf.Min(d, Kapsul(p, BasparmakKoku, BasparmakUcu, BasparmakYaricapi));
        for (int i = 0; i < KivrikBas.Length; i++)
            d = Mathf.Min(d, Kapsul(p, KivrikBas[i], KivrikSon[i], KivrikYaricapi));
        return d;
    }

    private static bool IcCizgiMi(Vector2 p)
    {
        for (int i = 1; i < KivrikBas.Length; i++)
        {
            float kenar = Kapsul(p, KivrikBas[i], KivrikSon[i], KivrikYaricapi);
            if (Mathf.Abs(kenar) < IcCizgi && p.y > KivrikBas[i].y && p.x > KivrikBas[i].x - 0.02f)
                return true;
        }

        float parmak = Kapsul(p, ParmakAlti, ParmakUstu, ParmakYaricapi);
        if (Mathf.Abs(parmak) < IcCizgi && p.x > 0.03f && p.y < 0.0f && p.y > -0.08f)
            return true;

        float basparmak = Kapsul(p, BasparmakKoku, BasparmakUcu, BasparmakYaricapi);
        return Mathf.Abs(basparmak) < IcCizgi && p.x > -0.12f && p.y > -0.2f;
    }

    private static float Kapsul(Vector2 p, Vector2 a, Vector2 b, float yaricap)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t) - yaricap;
    }

    private static float KutuUzakligi(Vector2 p, Vector2 merkez, Vector2 yari, float kose)
    {
        Vector2 q = new Vector2(Mathf.Abs(p.x - merkez.x), Mathf.Abs(p.y - merkez.y)) - yari + new Vector2(kose, kose);
        return new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - kose;
    }
}
