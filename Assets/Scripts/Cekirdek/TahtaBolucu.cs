using System;
using System.Collections.Generic;

public static class TahtaBolucu
{
    private const int EnBuyukAlan = 8;
    private const int BuyukKareKenari = 3;
    private const int BuyukKareIcinBoyut = 7;

    public static List<Dikdortgen> Bol(TahtaSekli sekil, RastgeleUretec rastgele, bool buyukKare = false)
    {
        int boyut = sekil.Boyut;
        bool[,] dolu = sekil.BoslukHaritasi();
        var parcalar = new List<Dikdortgen>();

        for (int y = 0; y < boyut; y++)
        {
            for (int x = 0; x < boyut; x++)
            {
                if (dolu[x, y])
                    continue;

                List<Dikdortgen> secenekler = Secenekler(dolu, boyut, x, y, buyukKare && boyut >= BuyukKareIcinBoyut);
                Dikdortgen secilen = secenekler.Count > 0
                    ? rastgele.Sec(secenekler)
                    : new Dikdortgen(x, y, 1, 1);

                Doldur(dolu, secilen);
                parcalar.Add(secilen);
            }
        }
        return parcalar;
    }

    private static List<Dikdortgen> Secenekler(bool[,] dolu, int boyut, int x, int y, bool buyukKare)
    {
        int alanSiniri = Math.Min(boyut + 2, EnBuyukAlan);
        int bosEn = boyut - x;
        var secenekler = new List<Dikdortgen>();
        for (int boy = 1; y + boy <= boyut; boy++)
        {
            bosEn = BosGenislik(dolu, x, y + boy - 1, bosEn);
            for (int en = 1; en <= bosEn; en++)
            {
                int alan = en * boy;
                bool buyukKareMi = buyukKare && en == BuyukKareKenari && boy == BuyukKareKenari;
                if (alan >= 2 && (alan <= alanSiniri || buyukKareMi))
                    secenekler.Add(new Dikdortgen(x, y, en, boy));
            }
        }
        return secenekler;
    }

    private static int BosGenislik(bool[,] dolu, int x, int y, int enFazla)
    {
        int en = 0;
        while (en < enFazla && !dolu[x + en, y])
            en++;
        return en;
    }

    private static void Doldur(bool[,] dolu, Dikdortgen d)
    {
        for (int y = d.Y; y < d.Y + d.Boy; y++)
        {
            for (int x = d.X; x < d.X + d.En; x++)
                dolu[x, y] = true;
        }
    }
}
