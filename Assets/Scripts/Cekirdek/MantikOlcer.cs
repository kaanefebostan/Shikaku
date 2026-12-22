using System.Collections.Generic;

public static class MantikOlcer
{
    public const int Cozulemez = -1;
    private const int EnBuyukBoyut = 8;

    private readonly struct Aday
    {
        public readonly ulong Maske;
        public readonly Dikdortgen Alan;

        public Aday(ulong maske, Dikdortgen alan)
        {
            Maske = maske;
            Alan = alan;
        }
    }

    public static int Zorluk(Bulmaca bulmaca)
    {
        return Zorluk(bulmaca, out _);
    }

    public static int Zorluk(Bulmaca bulmaca, out List<Dikdortgen> cozum)
    {
        cozum = null;
        if (bulmaca.Boyut > EnBuyukBoyut)
            return Cozulemez;

        List<Aday>[] secenekler = Secenekler(bulmaca);
        int zorluk = 0;
        while (AcikVar(secenekler, out int acikAdedi))
        {
            zorluk += acikAdedi;
            if (!Daralt(secenekler))
                return Cozulemez;
        }

        cozum = new List<Dikdortgen>();
        foreach (List<Aday> liste in secenekler)
        {
            if (liste.Count == 0)
                return Cozulemez;
            cozum.Add(liste[0].Alan);
        }
        return zorluk;
    }

    private static List<Aday>[] Secenekler(Bulmaca bulmaca)
    {
        int n = bulmaca.Boyut;
        var secenekler = new List<Aday>[bulmaca.Ipuclari.Count];
        for (int i = 0; i < secenekler.Length; i++)
        {
            Ipucu ipucu = bulmaca.Ipuclari[i];
            secenekler[i] = new List<Aday>();
            for (int x = 0; x < n; x++)
            for (int y = 0; y < n; y++)
            for (int en = 1; x + en <= n; en++)
            for (int boy = 1; y + boy <= n; boy++)
            {
                var aday = new Dikdortgen(x, y, en, boy);
                if (aday.Icerir(ipucu.X, ipucu.Y) && bulmaca.DogruMu(aday))
                    secenekler[i].Add(new Aday(Maske(aday, n), aday));
            }
        }
        return secenekler;
    }

    private static bool AcikVar(List<Aday>[] secenekler, out int acikAdedi)
    {
        acikAdedi = 0;
        foreach (List<Aday> liste in secenekler)
        {
            if (liste.Count > 1)
                acikAdedi++;
        }
        return acikAdedi > 0;
    }

    private static bool Daralt(List<Aday>[] secenekler)
    {
        int adet = secenekler.Length;
        var kesin = new ulong[adet];
        var olasi = new ulong[adet];
        for (int i = 0; i < adet; i++)
        {
            kesin[i] = ulong.MaxValue;
            foreach (Aday aday in secenekler[i])
            {
                kesin[i] &= aday.Maske;
                olasi[i] |= aday.Maske;
            }
        }

        bool degisti = false;
        for (int i = 0; i < adet; i++)
        {
            ulong yasak = 0;
            ulong digerleri = 0;
            for (int j = 0; j < adet; j++)
            {
                if (j == i)
                    continue;
                yasak |= kesin[j];
                digerleri |= olasi[j];
            }

            ulong zorunlu = olasi[i] & ~digerleri;
            int silinen = secenekler[i].RemoveAll(a => (a.Maske & yasak) != 0 || (a.Maske & zorunlu) != zorunlu);
            degisti |= silinen > 0;
        }
        return degisti;
    }

    private static ulong Maske(Dikdortgen d, int n)
    {
        ulong maske = 0;
        for (int x = d.X; x < d.X + d.En; x++)
        for (int y = d.Y; y < d.Y + d.Boy; y++)
            maske |= 1UL << (y * n + x);
        return maske;
    }
}
