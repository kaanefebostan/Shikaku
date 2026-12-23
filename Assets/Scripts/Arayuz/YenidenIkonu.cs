using UnityEngine;

public static class YenidenIkonu
{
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
            sekil = IkonCizici.Olustur(nokta => Halkada(nokta) || Okta(nokta));
        return sekil;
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
