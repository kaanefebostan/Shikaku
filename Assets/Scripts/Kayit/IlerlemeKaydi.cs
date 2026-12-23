using UnityEngine;

public static class IlerlemeKaydi
{
    private const string BittiAnahtari = "bitti_";
    private const string EnIleriAnahtari = "enIleri";
    private const string OgreticiAnahtari = "ogreticiGoruldu";

    public static int EnIleri => PlayerPrefs.GetInt(EnIleriAnahtari, 0);

    public static bool OgreticiGoruldu
    {
        get => PlayerPrefs.GetInt(OgreticiAnahtari, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(OgreticiAnahtari, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static bool BittiMi(int bolumSirasi)
    {
        return PlayerPrefs.GetInt(BittiAnahtari + bolumSirasi, 0) == 1;
    }

    public static void Bitir(int bolumSirasi)
    {
        PlayerPrefs.SetInt(BittiAnahtari + bolumSirasi, 1);
        int sonraki = bolumSirasi + 1;
        if (sonraki > EnIleri)
            PlayerPrefs.SetInt(EnIleriAnahtari, sonraki);
        PlayerPrefs.Save();
    }
}
