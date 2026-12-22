using UnityEngine;

public static class HedefliSure
{
    private static readonly Color Gecti = new Color32(0x5A, 0x62, 0x96, 255);

    public static string Yaz(float saniye, int hedef)
    {
        string hedefYazisi = "/ " + SureBicimi.Yaz(hedef);
        if (!YildizHesabi.HedefteMi(saniye, hedef))
            hedefYazisi = "<s>" + hedefYazisi + "</s>";

        Color renk = YildizHesabi.HedefteMi(saniye, hedef) ? Renkler.Dogru : Gecti;
        return SureBicimi.Yaz(saniye) + " <size=75%><color=#" + ColorUtility.ToHtmlStringRGB(renk) + ">"
            + hedefYazisi + "</color></size>";
    }
}
