using UnityEngine;

public static class Renkler
{
    public static readonly Color ArkaPlan = new Color32(0x0E, 0x12, 0x30, 255);
    public static readonly Color Panel = new Color32(0x18, 0x1E, 0x48, 255);
    public static readonly Color BosKare = new Color32(0x1D, 0x24, 0x56, 255);
    public static readonly Color Yazi = new Color32(0xEE, 0xF0, 0xFF, 255);
    public static readonly Color SolukYazi = new Color32(0x9A, 0xA3, 0xD6, 255);
    public static readonly Color Dogru = new Color32(0x7C, 0xF5, 0xB0, 255);
    public static readonly Color Hata = new Color32(0xFF, 0x5D, 0x73, 255);
    public static readonly Color Secim = new Color32(0x7A, 0xA2, 0xFF, 255);
    public static readonly Color EtiketZemini = new Color32(0x08, 0x0A, 0x20, 217);
    public static readonly Color SayiZemini = new Color32(0x0A, 0x0C, 0x28, 153);
    public static readonly Color Seri = new Color32(0xFF, 0xCF, 0x5C, 255);
    public static readonly Color Karartma = new Color32(0x07, 0x09, 0x20, 204);
    public static readonly Color ButonYazisi = new Color32(0x06, 0x28, 0x1A, 255);
    public static readonly Color Turuncu = new Color32(0xFF, 0xB3, 0x47, 255);
    public static readonly Color KareSayi = new Color32(0xFF, 0x9F, 0x43, 255);
    public static readonly Color Gizli = new Color32(0xC4, 0x9B, 0xFF, 255);
    public static readonly Color GizliHalka = new Color32(0x3A, 0x2F, 0x6B, 255);
    public static readonly Color OynaYazisi = new Color32(0x4A, 0x2A, 0x12, 255);

    public static Color Saydam(Color renk, float saydamlik)
    {
        renk.a = saydamlik;
        return renk;
    }
}
