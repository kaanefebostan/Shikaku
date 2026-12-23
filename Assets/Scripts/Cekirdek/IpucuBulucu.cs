using System.Collections.Generic;

public static class IpucuBulucu
{
    public static bool Bul(Bulmaca bulmaca, IReadOnlyList<Dikdortgen> cozum, IReadOnlyList<Dikdortgen> konanlar,
        out IpucuHamlesi hamle)
    {
        foreach (Dikdortgen konan in konanlar)
        {
            if (bulmaca.DogruMu(konan) && !Icerir(cozum, konan))
            {
                hamle = new IpucuHamlesi(konan, true);
                return true;
            }
        }

        bool bulundu = false;
        Dikdortgen secilen = default;
        int enAzAday = int.MaxValue;
        foreach (Dikdortgen hedef in cozum)
        {
            if (Icerir(konanlar, hedef))
                continue;

            List<Ipucu> icindekiler = bulmaca.Icindekiler(hedef);
            if (icindekiler.Count != 1 || bulmaca.GizliMi(icindekiler[0]))
                continue;

            int aday = AdaySayisi(bulmaca, icindekiler[0], konanlar);
            if (aday < enAzAday || (aday == enAzAday && hedef.Alan < secilen.Alan))
            {
                enAzAday = aday;
                secilen = hedef;
                bulundu = true;
            }
        }

        hamle = new IpucuHamlesi(secilen, false);
        return bulundu;
    }

    private static int AdaySayisi(Bulmaca bulmaca, Ipucu ipucu, IReadOnlyList<Dikdortgen> konanlar)
    {
        int n = bulmaca.Boyut;
        int sayi = 0;
        for (int x = 0; x < n; x++)
        for (int y = 0; y < n; y++)
        for (int en = 1; x + en <= n; en++)
        for (int boy = 1; y + boy <= n; boy++)
        {
            var aday = new Dikdortgen(x, y, en, boy);
            if (aday.Icerir(ipucu.X, ipucu.Y) && bulmaca.DogruMu(aday) && !Cakisiyor(aday, konanlar))
                sayi++;
        }
        return sayi;
    }

    private static bool Cakisiyor(Dikdortgen aday, IReadOnlyList<Dikdortgen> konanlar)
    {
        foreach (Dikdortgen konan in konanlar)
        {
            if (konan.Cakisir(aday))
                return true;
        }
        return false;
    }

    private static bool Icerir(IReadOnlyList<Dikdortgen> liste, Dikdortgen aranan)
    {
        foreach (Dikdortgen d in liste)
        {
            if (d.Equals(aranan))
                return true;
        }
        return false;
    }
}
