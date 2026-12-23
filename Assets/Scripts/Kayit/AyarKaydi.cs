using System;
using UnityEngine;

public static class AyarKaydi
{
    private const string TitresimAnahtari = "titresimSiddeti";
    private const string TurAnahtari = "titresimAcik_";
    private const string SesAnahtari = "sesAcik";
    private const string RenkKoruAnahtari = "renkKoru";

    public static bool SesAcik
    {
        get => PlayerPrefs.GetInt(SesAnahtari, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(SesAnahtari, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static bool RenkKoru
    {
        get => PlayerPrefs.GetInt(RenkKoruAnahtari, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(RenkKoruAnahtari, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static float TitresimSiddeti
    {
        get => PlayerPrefs.GetFloat(TitresimAnahtari, Titresim.VarsayilanSiddet);
        set
        {
            PlayerPrefs.SetFloat(TitresimAnahtari, Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }
    }

    public static bool TurAcik(TitresimTuru tur)
    {
        return PlayerPrefs.GetInt(TurAnahtari + tur, 1) == 1;
    }

    public static void TuruKaydet(TitresimTuru tur, bool acik)
    {
        PlayerPrefs.SetInt(TurAnahtari + tur, acik ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void TitresimiYukle(Titresim titresim)
    {
        titresim.Siddet = TitresimSiddeti;
        foreach (TitresimTuru tur in Enum.GetValues(typeof(TitresimTuru)))
            titresim.TuruAyarla(tur, TurAcik(tur));
    }
}
