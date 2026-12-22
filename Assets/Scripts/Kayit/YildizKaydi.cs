using UnityEngine;

public static class YildizKaydi
{
    private const string Anahtar = "yildiz_";

    public static Yildizlar Al(int bolumSirasi)
    {
        return (Yildizlar)PlayerPrefs.GetInt(Anahtar + bolumSirasi, 0);
    }

    public static Yildizlar Ekle(int bolumSirasi, Yildizlar kazanilan)
    {
        Yildizlar eski = Al(bolumSirasi);
        PlayerPrefs.SetInt(Anahtar + bolumSirasi, (int)(eski | kazanilan));
        PlayerPrefs.Save();
        return kazanilan & ~eski;
    }

    public static int Toplam()
    {
        int toplam = 0;
        for (int sira = 0; sira <= IlerlemeKaydi.EnIleri; sira++)
            toplam += YildizHesabi.Say(Al(sira));
        return toplam;
    }
}
