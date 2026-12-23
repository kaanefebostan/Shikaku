using UnityEngine;

public static class MeydanKaydi
{
    public const int AcilisBolumu = 10;
    private const string EnIyiAnahtari = "meydanEnIyi";

    public static bool Acik => IlerlemeKaydi.EnIleri >= AcilisBolumu;

    public static int EnIyi => PlayerPrefs.GetInt(EnIyiAnahtari, 0);

    public static bool Dene(int cozulen)
    {
        if (cozulen <= EnIyi)
            return false;

        PlayerPrefs.SetInt(EnIyiAnahtari, cozulen);
        PlayerPrefs.Save();
        return true;
    }
}
