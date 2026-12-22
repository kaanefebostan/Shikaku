using System.Collections.Generic;

public static class MantikOlcer
{
    public const int Cozulemez = -1;
    private const int EnBuyukBoyut = 8;

    public static int Zorluk(Bulmaca bulmaca)
    {
        if (bulmaca.Boyut > EnBuyukBoyut)
            return Cozulemez;

        List<ulong>[] secenekler = Secenekler(bulmaca);
        int zorluk = 0;
        while (AcikVar(secenekler, out int acikAdedi))
        {
            zorluk += acikAdedi;
            if (!Daralt(secenekler))
                return Cozulemez;
        }
        return zorluk;
    }

    private static List<ulong>[] Secenekler(Bulmaca bulmaca)
    {
        int n = bulmaca.Boyut;
        var secenekler = new List<ulong>[bulmaca.Ipuclari.Count];
        for (int i = 0; i < secenekler.Length; i++)
        {
            Ipucu ipucu = bulmaca.Ipuclari[i];
            secenekler[i] = new List<ulong>();
            for (int x = 0; x < n; x++)
            for (int y = 0; y < n; y++)
            for (int en = 1; x + en <= n; en++)
            for (int boy = 1; y + boy <= n; boy++)
            {
                var aday = new Dikdortgen(x, y, en, boy);
                if (aday.Icerir(ipucu.X, ipucu.Y) && bulmaca.DogruMu(aday))
                    secenekler[i].Add(Maske(aday, n));
            }
        }
        return secenekler;
    }

    private static bool AcikVar(List<ulong>[] secenekler, out int acikAdedi)
    {
        acikAdedi = 0;
        foreach (List<ulong> liste in secenekler)
        {
            if (liste.Count > 1)
                acikAdedi++;
        }
        return acikAdedi > 0;
    }

    private static bool Daralt(List<ulong>[] secenekler)
    {
        int adet = secenekler.Length;
        var kesin = new ulong[adet];
        var olasi = new ulong[adet];
        for (int i = 0; i < adet; i++)
        {
            kesin[i] = ulong.MaxValue;
            foreach (ulong maske in secenekler[i])
            {
                kesin[i] &= maske;
                olasi[i] |= maske;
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
            int silinen = secenekler[i].RemoveAll(m => (m & yasak) != 0 || (m & zorunlu) != zorunlu);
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
