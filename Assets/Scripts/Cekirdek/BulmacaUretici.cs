using System;
using System.Collections.Generic;

public static class BulmacaUretici
{
    private const int EnFazlaDeneme = 2000;
    private const int EnAzKare = 2;
    private const int EnAzGizliAday = 2;
    private const int GizliEnAzAlan = 3;

    public static Bulmaca Uret(TahtaSekli sekil, int seed, int kareSayisi = 0, int gizliSayisi = 0, bool duvarli = false)
    {
        var rastgele = new RastgeleUretec(seed);

        for (int deneme = 0; deneme < EnFazlaDeneme; deneme++)
        {
            Bulmaca aday = AdayUret(sekil, rastgele, kareSayisi, gizliSayisi, duvarli);
            if (aday != null && Cozucu.TekCozumluMu(aday))
                return aday;
        }

        throw new InvalidOperationException("Tek cozumlu bulmaca bulunamadi. Sekil: " + sekil.Ad + sekil.Boyut + ", seed: " + seed);
    }

    private static Bulmaca AdayUret(TahtaSekli sekil, RastgeleUretec rastgele, int kareSayisi, int gizliSayisi, bool duvarli)
    {
        List<Dikdortgen> parcalar = TahtaBolucu.Bol(sekil, rastgele, kareSayisi > 0);
        var konumlar = new List<(int x, int y)>();
        foreach (Dikdortgen d in parcalar)
            konumlar.Add((d.X + rastgele.Sayi(d.En), d.Y + rastgele.Sayi(d.Boy)));

        var kareler = new HashSet<int>();
        if (kareSayisi > 0)
        {
            List<int> adaylar = KareAdaylari(parcalar);
            if (adaylar.Count < EnAzKare)
                return null;

            Karistir(adaylar, rastgele);
            for (int i = 0; i < Math.Min(kareSayisi, adaylar.Count - 1); i++)
                kareler.Add(adaylar[i]);
        }

        var gizliler = new HashSet<int>();
        if (gizliSayisi > 0)
        {
            List<int> adaylar = GizliAdaylari(parcalar, kareler);
            if (adaylar.Count < Math.Max(EnAzGizliAday, gizliSayisi))
                return null;

            Karistir(adaylar, rastgele);
            for (int i = 0; i < gizliSayisi; i++)
                gizliler.Add(adaylar[i]);
        }

        var ipuclari = new List<Ipucu>();
        for (int i = 0; i < parcalar.Count; i++)
            ipuclari.Add(new Ipucu(konumlar[i].x, konumlar[i].y, parcalar[i].Alan, kareler.Contains(i), gizliler.Contains(i)));
        var bulmaca = new Bulmaca(sekil, ipuclari);
        return duvarli ? DuvarYerlestirici.Yerlestir(bulmaca, parcalar, rastgele) : bulmaca;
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

    private static List<int> GizliAdaylari(List<Dikdortgen> parcalar, HashSet<int> kareler)
    {
        var adaylar = new List<int>();
        for (int i = 0; i < parcalar.Count; i++)
        {
            if (!kareler.Contains(i) && parcalar[i].Alan >= GizliEnAzAlan)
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
