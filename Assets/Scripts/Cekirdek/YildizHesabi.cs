using System;

public static class YildizHesabi
{
    public const int YildizSayisi = 3;
    private const double HucreBasinaSaniye = 1.5;

    public static int HedefSure(int hucreSayisi)
    {
        return (int)Math.Round(hucreSayisi * HucreBasinaSaniye, MidpointRounding.AwayFromZero);
    }

    public static bool HedefteMi(float saniye, int hedefSure)
    {
        return Math.Floor(saniye) <= hedefSure;
    }

    public static Yildizlar Hesapla(bool hatasiz, float saniye, int hucreSayisi)
    {
        Yildizlar sonuc = Yildizlar.Bitti;
        if (hatasiz)
            sonuc |= Yildizlar.Hatasiz;
        if (HedefteMi(saniye, HedefSure(hucreSayisi)))
            sonuc |= Yildizlar.Hizli;
        return sonuc;
    }

    public static int Say(Yildizlar yildizlar)
    {
        int adet = 0;
        for (int bit = (int)yildizlar; bit != 0; bit &= bit - 1)
            adet++;
        return adet;
    }
}
