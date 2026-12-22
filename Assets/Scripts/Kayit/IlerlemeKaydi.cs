using UnityEngine;

public static class IlerlemeKaydi
{
    private const string BittiAnahtari = "bitti_";
    private const string EnIleriAnahtari = "enIleri";

    public static int EnIleri => PlayerPrefs.GetInt(EnIleriAnahtari, 0);

    public static bool BittiMi(int bolumSirasi)
    {
        return PlayerPrefs.GetInt(BittiAnahtari + bolumSirasi, 0) == 1;
    }

    public static void Bitir(int bolumSirasi, int bolumSayisi)
    {
        PlayerPrefs.SetInt(BittiAnahtari + bolumSirasi, 1);
        int sonraki = Mathf.Min(bolumSirasi + 1, bolumSayisi - 1);
        if (sonraki > EnIleri)
            PlayerPrefs.SetInt(EnIleriAnahtari, sonraki);
        PlayerPrefs.Save();
    }
}
