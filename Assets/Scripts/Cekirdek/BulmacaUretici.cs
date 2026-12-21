using System;
using System.Collections.Generic;

public static class BulmacaUretici
{
    private const int EnFazlaDeneme = 2000;
    private const int EnAzKare = 2;

    public static Bulmaca Uret(TahtaSekli sekil, int seed, int kareSayisi = 0)
    {
        var rastgele = new RastgeleUretec(seed);

        for (int deneme = 0; deneme < EnFazlaDeneme; deneme++)
        {
            Bulmaca aday = AdayUret(sekil, rastgele, kareSayisi);
            if (aday != null && Cozucu.TekCozumluMu(aday))
                return aday;
        }

        throw new InvalidOperationException("Tek cozumlu bulmaca bulunamadi. Sekil: " + sekil.Ad + sekil.Boyut + ", seed: " + seed);
    }

    private static Bulmaca AdayUret(TahtaSekli sekil, RastgeleUretec rastgele, int kareSayisi)
    {
        List<Dikdortgen> parcalar = TahtaBolucu.Bol(sekil, rastgele, kareSayisi > 0);
        var konumlar = new List<(int x, int y)>();
        foreach (Dikdortgen d in parcalar)
            konumlar.Add((d.X + rastgele.Sayi(d.En), d.Y + rastgele.Sayi(d.Boy)));

        var kareler = new HashSet<int>();
        if (kareSayisi > 0)
        {
            List<int> adaylar = KareAdaylari(parcalar);
            if (adaylar.Count < Math.Min(EnAzKare, kareSayisi))
                return null;

            Karistir(adaylar, rastgele);
            for (int i = 0; i < Math.Min(kareSayisi, adaylar.Count); i++)
                kareler.Add(adaylar[i]);
        }

        var ipuclari = new List<Ipucu>();
        for (int i = 0; i < parcalar.Count; i++)
            ipuclari.Add(new Ipucu(konumlar[i].x, konumlar[i].y, parcalar[i].Alan, kareler.Contains(i)));
        return new Bulmaca(sekil, ipuclari);
    }

    private static List<int> KareAdaylari(List<Dikdortgen> parcalar)
    {
        var adaylar = new List<int>();
        for (int i = 0; i < parcalar.Count; i++)
        {
            if (parcalar[i].KareMi && parcalar[i].En > 1)
                adaylar.Add(i);
        }
        return adaylar;
    }

    private static void Karistir(List<int> liste, RastgeleUretec rastgele)
    {
        for (int i = liste.Count - 1; i > 0; i--)
        {
            int j = rastgele.Sayi(i + 1);
            (liste[i], liste[j]) = (liste[j], liste[i]);
        }
    }
}
