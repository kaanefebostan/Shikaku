using UnityEngine;

public static class AyarKaydi
{
    private const string TitresimAnahtari = "titresimSiddeti";

    public static float TitresimSiddeti
    {
        get => PlayerPrefs.GetFloat(TitresimAnahtari, Titresim.VarsayilanSiddet);
        set
        {
            PlayerPrefs.SetFloat(TitresimAnahtari, Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }
    }
}
