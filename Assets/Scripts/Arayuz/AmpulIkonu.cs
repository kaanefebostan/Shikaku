using UnityEngine;

public static class AmpulIkonu
{
    private static readonly Vector2 CamMerkezi = new Vector2(0f, 0.08f);
    private const float CamYaricapi = 0.23f;
    private const float BoyunYarimEni = 0.1f;
    private const float BoyunAlti = -0.21f;
    private const float DuyYarimEni = 0.075f;
    private const float DuyUstu = -0.245f;
    private const float DuyAlti = -0.31f;

    private static Sprite sekil;

    public static Sprite Al()
    {
        if (sekil == null)
            sekil = IkonCizici.Olustur(Icinde);
        return sekil;
    }

    private static bool Icinde(Vector2 nokta)
    {
        if (Vector2.Distance(nokta, CamMerkezi) <= CamYaricapi)
            return true;
        if (Mathf.Abs(nokta.x) <= BoyunYarimEni && nokta.y >= BoyunAlti && nokta.y <= CamMerkezi.y)
            return true;
        return Mathf.Abs(nokta.x) <= DuyYarimEni && nokta.y <= DuyUstu && nokta.y >= DuyAlti;
    }
}
