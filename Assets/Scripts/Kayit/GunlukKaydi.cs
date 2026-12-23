using UnityEngine;

public static class GunlukKaydi
{
    private const string SonGunAnahtari = "gunlukSonGun";
    private const string SeriAnahtari = "gunlukSeri";

    private static int SonGun => PlayerPrefs.GetInt(SonGunAnahtari, -10);

    public static bool Acik => IlerlemeKaydi.EnIleri >= GunlukBulmaca.AcilisBolumu;

    public static bool CozulduMu(int gun)
    {
        return SonGun == gun;
    }

    public static int Seri(int bugun)
    {
        int son = SonGun;
        return son == bugun || son == bugun - 1 ? PlayerPrefs.GetInt(SeriAnahtari, 0) : 0;
    }

    public static void Bitir(int gun)
    {
        int son = SonGun;
        if (son >= gun)
            return;

        int seri = son == gun - 1 ? PlayerPrefs.GetInt(SeriAnahtari, 0) + 1 : 1;
        PlayerPrefs.SetInt(SeriAnahtari, seri);
        PlayerPrefs.SetInt(SonGunAnahtari, gun);
        PlayerPrefs.Save();
    }
}
