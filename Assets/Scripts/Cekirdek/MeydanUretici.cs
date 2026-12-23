using System;

public static class MeydanUretici
{
    private const int KolayAdet = 3;
    private const int EnAzZorluk = 8;
    private const int EnFazlaDeneme = 200;

    private static readonly TahtaSekli[] Kolaylar = { Sekiller.Kare5, Sekiller.Yuvarlak5, Sekiller.Simit5 };
    private static readonly TahtaSekli[] Ortalar =
        { Sekiller.Kare6, Sekiller.Arti6, Sekiller.Elmas6, Sekiller.Merdiven6, Sekiller.Simit6 };

    public static Bolum Uret(int cozulen, Random rastgele)
    {
        TahtaSekli[] havuz = cozulen < KolayAdet ? Kolaylar : Ortalar;
        TahtaSekli sekil = havuz[rastgele.Next(havuz.Length)];
        Bolum aday = null;
        for (int i = 0; i < EnFazlaDeneme; i++)
        {
            aday = new Bolum(sekil, rastgele.Next());
            if (UygunMu(aday))
                return aday;
        }
        return aday;
    }

    private static bool UygunMu(Bolum aday)
    {
        try
        {
            return BulmacaDenetcisi.UygunMu(aday.BulmacaUret(), EnAzZorluk, false);
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }
}
