using System;
using System.Collections.Generic;

public static class SonsuzBolumler
{
    private const int EnAzZorluk = 28;
    private const int SekilBasinaDeneme = 300;
    private const int SeedAraligi = 100000;
    private const int SeedBaslangici = 1000000;
    private const int SiraKarismasi = 7919;

    private static readonly TahtaSekli[] SekilHavuzu =
    {
        Sekiller.Kare8, Sekiller.Kalp8, Sekiller.Hayalet8,
        Sekiller.KumSaati8, Sekiller.Yuvarlak8, Sekiller.Simit8
    };

    private static readonly (int kare, int gizli, bool duvar)[] KuralHavuzu =
    {
        (0, 0, false), (3, 0, false), (0, 2, false), (3, 2, false), (0, 0, true)
    };

    private static readonly Dictionary<int, Bolum> hazirlar = new Dictionary<int, Bolum>();
    private static readonly object kilit = new object();

    public static Bolum Al(int sira)
    {
        lock (kilit)
        {
            if (hazirlar.TryGetValue(sira, out Bolum hazir))
                return hazir;
        }

        Bolum yeni = Uret(sira);
        lock (kilit)
            hazirlar[sira] = yeni;
        return yeni;
    }

    private static Bolum Uret(int sira)
    {
        var rastgele = new RastgeleUretec(sira * SiraKarismasi);
        int ilkSekil = rastgele.Sayi(SekilHavuzu.Length);
        (int kare, int gizli, bool duvar) kural = KuralHavuzu[rastgele.Sayi(KuralHavuzu.Length)];
        int seedTabani = SeedBaslangici + (sira % SeedAraligi) * SekilBasinaDeneme * SekilHavuzu.Length;

        for (int s = 0; s < SekilHavuzu.Length; s++)
        {
            TahtaSekli sekil = SekilHavuzu[(ilkSekil + s) % SekilHavuzu.Length];
            for (int d = 0; d < SekilBasinaDeneme; d++)
            {
                int seed = seedTabani + s * SekilBasinaDeneme + d;
                Bolum aday = new Bolum(sekil, seed, kural.kare, kural.gizli, kural.duvar);
                if (UygunMu(aday))
                    return aday;
            }
        }

        throw new InvalidOperationException("Sonsuz bolum uretilemedi: " + sira);
    }

    private static bool UygunMu(Bolum aday)
    {
        Bulmaca bulmaca;
        try
        {
            bulmaca = aday.BulmacaUret();
        }
        catch (InvalidOperationException)
        {
            return false;
        }

        if (aday.KareSayisi > 0 && !KareVar(bulmaca))
            return false;
        return BulmacaDenetcisi.UygunMu(bulmaca, EnAzZorluk);
    }

    private static bool KareVar(Bulmaca bulmaca)
    {
        foreach (Ipucu ip in bulmaca.Ipuclari)
        {
            if (ip.Kare)
                return true;
        }
        return false;
    }
}
