using UnityEngine;

public static class RekorKaydi
{
    private const string Anahtar = "rekor_";

    public static int Al(int bolumSirasi)
    {
        return PlayerPrefs.GetInt(Anahtar + bolumSirasi, 0);
    }

    public static bool Dene(int bolumSirasi, int puan)
    {
        if (puan <= Al(bolumSirasi))
            return false;

        PlayerPrefs.SetInt(Anahtar + bolumSirasi, puan);
        PlayerPrefs.Save();
        return true;
    }
}
