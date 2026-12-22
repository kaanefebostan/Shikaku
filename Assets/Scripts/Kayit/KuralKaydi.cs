using UnityEngine;

public static class KuralKaydi
{
    private const string Anahtar = "kuralGoruldu_";

    public static bool GorulduMu(KuralTuru kural)
    {
        return PlayerPrefs.GetInt(Anahtar + kural, 0) == 1;
    }

    public static void Kaydet(KuralTuru kural)
    {
        PlayerPrefs.SetInt(Anahtar + kural, 1);
        PlayerPrefs.Save();
    }
}
