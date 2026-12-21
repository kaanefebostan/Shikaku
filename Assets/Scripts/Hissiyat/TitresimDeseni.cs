using System;

public class TitresimDeseni
{
    private const float GucAyarliSureSiddeti = 0.6f;
    private const int EnYuksekGuc = 255;
    private const int YanlisAraligi = 50;
    private const int BitisAraligi = 60;

    public long[] Sureler { get; }
    public int[] Gucler { get; }

    private TitresimDeseni(long[] sureler, int guc)
    {
        Sureler = sureler;
        Gucler = new int[sureler.Length];
        for (int i = 1; i < sureler.Length; i += 2)
            Gucler[i] = guc;
    }

    public static TitresimDeseni Olustur(TitresimTuru tur, float siddet, bool gucAyarlanabilir)
    {
        float s = gucAyarlanabilir ? GucAyarliSureSiddeti : siddet;
        int guc = Math.Max(1, Math.Min(EnYuksekGuc, (int)Math.Round(EnYuksekGuc * siddet)));
        return new TitresimDeseni(SureleriHesapla(tur, s), guc);
    }

    private static long[] SureleriHesapla(TitresimTuru tur, float s)
    {
        switch (tur)
        {
            case TitresimTuru.Tik:
                return new long[] { 0, Ms(3, 9, s) };
            case TitresimTuru.Eslesme:
                return new long[] { 0, Ms(8, 17, s) };
            case TitresimTuru.Dogru:
                return new long[] { 0, Ms(15, 45, s) };
            case TitresimTuru.Yanlis:
                long kisa = Ms(10, 25, s);
                return new long[] { 0, kisa, YanlisAraligi, kisa };
            default:
                long vurus = Ms(20, 40, s);
                return new long[] { 0, vurus, BitisAraligi, vurus, BitisAraligi, Ms(80, 170, s) };
        }
    }

    private static long Ms(int taban, int artis, float s)
    {
        return (long)Math.Round(taban + artis * s);
    }
}
