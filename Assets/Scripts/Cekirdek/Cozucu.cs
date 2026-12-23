using System.Collections.Generic;

public class Cozucu
{
    private readonly int boyut;
    private readonly bool[,] dolu;
    private readonly List<Dikdortgen>[,] adaylar;
    private int bulunan;
    private int sinir;
    private readonly List<Dikdortgen> yol = new List<Dikdortgen>();
    private readonly List<List<Dikdortgen>> cozumler = new List<List<Dikdortgen>>();

    private Cozucu(Bulmaca bulmaca)
    {
        boyut = bulmaca.Boyut;
        dolu = bulmaca.Sekil.BoslukHaritasi();
        adaylar = new List<Dikdortgen>[boyut, boyut];

        for (int y = 0; y < boyut; y++)
        {
            for (int x = 0; x < boyut; x++)
                adaylar[x, y] = AdaylariBul(bulmaca, x, y);
        }
    }

    public static bool TekCozumluMu(Bulmaca bulmaca)
    {
        return CozumSay(bulmaca, 2) == 1;
    }

    public static List<Dikdortgen> IlkCozum(Bulmaca bulmaca)
    {
        var cozucu = new Cozucu(bulmaca) { sinir = 1 };
        cozucu.Ara(0);
        return cozucu.cozumler.Count > 0 ? cozucu.cozumler[0] : null;
    }

    public static List<List<Dikdortgen>> Cozumler(Bulmaca bulmaca, int sinir)
    {
        var cozucu = new Cozucu(bulmaca) { sinir = sinir };
        cozucu.Ara(0);
        return cozucu.cozumler;
    }

    public static int CozumSay(Bulmaca bulmaca, int sinir)
    {
        var cozucu = new Cozucu(bulmaca) { sinir = sinir };
        cozucu.Ara(0);
        return cozucu.bulunan;
    }

    private List<Dikdortgen> AdaylariBul(Bulmaca bulmaca, int x, int y)
    {
        var liste = new List<Dikdortgen>();
        for (int boy = 1; y + boy <= boyut; boy++)
        {
            for (int en = 1; x + en <= boyut; en++)
            {
                var aday = new Dikdortgen(x, y, en, boy);
                if (bulmaca.DogruMu(aday))
                    liste.Add(aday);
            }
        }
        return liste;
    }

    private void Ara(int sira)
    {
        while (sira < boyut * boyut && dolu[sira % boyut, sira / boyut])
            sira++;

        if (sira == boyut * boyut)
        {
            bulunan++;
            cozumler.Add(new List<Dikdortgen>(yol));
            return;
        }

        foreach (Dikdortgen aday in adaylar[sira % boyut, sira / boyut])
        {
            if (!BosMu(aday))
                continue;

            Isaretle(aday, true);
            yol.Add(aday);
            Ara(sira + aday.En);
            yol.RemoveAt(yol.Count - 1);
            Isaretle(aday, false);

            if (bulunan >= sinir)
                return;
        }
    }

    private bool BosMu(Dikdortgen d)
    {
        for (int y = d.Y; y < d.Y + d.Boy; y++)
        {
            for (int x = d.X; x < d.X + d.En; x++)
            {
                if (dolu[x, y])
                    return false;
            }
        }
        return true;
    }

    private void Isaretle(Dikdortgen d, bool deger)
    {
        for (int y = d.Y; y < d.Y + d.Boy; y++)
        {
            for (int x = d.X; x < d.X + d.En; x++)
                dolu[x, y] = deger;
        }
    }
}
