using System;
using UnityEngine;

public class AndroidTitresim
{
    private const int TekrarYok = -1;

    private readonly AndroidJavaObject titresimci;
    private readonly AndroidJavaClass efekt;

    public bool Var { get; }
    public bool GucAyarlanabilir { get; }

    public AndroidTitresim()
    {
        if (Application.platform != RuntimePlatform.Android)
            return;

        try
        {
            AndroidJavaObject etkinlik = UnityEngine.Android.AndroidApplication.currentActivity;
            titresimci = etkinlik.Call<AndroidJavaObject>("getSystemService", "vibrator");
            efekt = new AndroidJavaClass("android.os.VibrationEffect");
            Var = titresimci != null && titresimci.Call<bool>("hasVibrator");
            GucAyarlanabilir = Var && titresimci.Call<bool>("hasAmplitudeControl");
        }
        catch (Exception hata)
        {
            Debug.LogWarning("Titresim baslatilamadi: " + hata.Message);
            Var = false;
        }
    }

    public void Titret(TitresimDeseni desen)
    {
        if (!Var)
            return;

        try
        {
            AndroidJavaObject dalga = GucAyarlanabilir
                ? efekt.CallStatic<AndroidJavaObject>("createWaveform", desen.Sureler, desen.Gucler, TekrarYok)
                : efekt.CallStatic<AndroidJavaObject>("createWaveform", desen.Sureler, TekrarYok);
            titresimci.Call("vibrate", dalga);
        }
        catch (Exception hata)
        {
            Debug.LogWarning("Titresim calismadi: " + hata.Message);
            Handheld.Vibrate();
        }
    }
}
