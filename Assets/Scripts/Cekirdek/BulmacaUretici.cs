using System;
using System.Collections.Generic;

public static class BulmacaUretici
{
    private const int EnFazlaDeneme = 2000;

    public static Bulmaca Uret(TahtaSekli sekil, int seed)
    {
        var rastgele = new RastgeleUretec(seed);

        for (int deneme = 0; deneme < EnFazlaDeneme; deneme++)
        {
            Bulmaca aday = AdayUret(sekil, rastgele);
            if (Cozucu.TekCozumluMu(aday))
                return aday;
        }

        throw new InvalidOperationException("Tek cozumlu bulmaca bulunamadi. Sekil: " + sekil.Ad + sekil.Boyut + ", seed: " + seed);
    }

    private static Bulmaca AdayUret(TahtaSekli sekil, RastgeleUretec rastgele)
    {
        var ipuclari = new List<Ipucu>();
        foreach (Dikdortgen d in TahtaBolucu.Bol(sekil, rastgele))
        {
            int x = d.X + rastgele.Sayi(d.En);
            int y = d.Y + rastgele.Sayi(d.Boy);
            ipuclari.Add(new Ipucu(x, y, d.Alan));
        }
        return new Bulmaca(sekil, ipuclari);
    }
}
