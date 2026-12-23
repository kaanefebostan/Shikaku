using UnityEngine;

public static class ElIkonu
{
    private static readonly Vector2 ParmakUstu = new Vector2(0.02f, 0.36f);
    private static readonly Vector2 ParmakAlti = new Vector2(0.02f, -0.02f);
    private const float ParmakYaricapi = 0.085f;
    private static readonly Vector2 BasparmakUcu = new Vector2(-0.27f, 0.02f);
    private static readonly Vector2 BasparmakKoku = new Vector2(-0.14f, -0.16f);
    private const float BasparmakYaricapi = 0.07f;
    private const float AvucSol = -0.17f;
    private const float AvucSag = 0.21f;
    private const float AvucUst = 0.02f;
    private const float AvucAlt = -0.44f;
    private const float AvucKosesi = 0.1f;

    public static readonly Vector2 UcNoktasi = new Vector2(0.52f, 0.95f);

    private static Sprite sekil;

    public static Sprite Al()
    {
        if (sekil == null)
            sekil = IkonCizici.Olustur(Icinde);
        return sekil;
    }

    private static bool Icinde(Vector2 nokta)
    {
        return KapsulIcinde(nokta, ParmakAlti, ParmakUstu, ParmakYaricapi)
            || KapsulIcinde(nokta, BasparmakKoku, BasparmakUcu, BasparmakYaricapi)
            || AvucIcinde(nokta);
    }

    private static bool AvucIcinde(Vector2 nokta)
    {
        float x = Mathf.Clamp(nokta.x, AvucSol + AvucKosesi, AvucSag - AvucKosesi);
        float y = Mathf.Clamp(nokta.y, AvucAlt + AvucKosesi, AvucUst - AvucKosesi);
        return Vector2.Distance(nokta, new Vector2(x, y)) <= AvucKosesi;
    }

    private static bool KapsulIcinde(Vector2 nokta, Vector2 a, Vector2 b, float yaricap)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(nokta - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(nokta, a + ab * t) <= yaricap;
    }
}
