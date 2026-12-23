using System;

public static class GunlukBulmaca
{
    private const int SiraBaslangici = 50000;
    public const int AcilisBolumu = 5;
    private static readonly DateTime Baslangic = new DateTime(2026, 1, 1);

    public static int Gun(DateTime tarih)
    {
        return Math.Max(0, (int)(tarih.Date - Baslangic).TotalDays);
    }

    public static int Sira(int gun)
    {
        return SiraBaslangici + gun;
    }

    public static bool GunlukMu(int sira)
    {
        return sira >= SiraBaslangici;
    }

    public static int SiradanGun(int sira)
    {
        return sira - SiraBaslangici;
    }
}
