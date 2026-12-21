using System;
using System.Linq;

public class TahtaSekli
{
    private const char DoluIsareti = '#';

    private readonly bool[,] hucreler;

    public string Ad { get; }
    public int Boyut { get; }
    public int HucreSayisi { get; }

    public TahtaSekli(string ad, params string[] satirlar)
    {
        Ad = ad;
        Boyut = satirlar.Length;
        hucreler = new bool[Boyut, Boyut];

        for (int y = 0; y < Boyut; y++)
        {
            if (satirlar[y].Length != Boyut)
                throw new ArgumentException(ad + " seklinde hatali satir: " + y);

            for (int x = 0; x < Boyut; x++)
            {
                hucreler[x, y] = satirlar[y][x] == DoluIsareti;
                if (hucreler[x, y])
                    HucreSayisi++;
            }
        }
    }

    public static TahtaSekli Kare(int boyut)
    {
        string satir = new string(DoluIsareti, boyut);
        return new TahtaSekli("Kare", Enumerable.Repeat(satir, boyut).ToArray());
    }

    public bool Var(int x, int y)
    {
        return x >= 0 && y >= 0 && x < Boyut && y < Boyut && hucreler[x, y];
    }

    public bool Sigar(Dikdortgen d)
    {
        for (int y = d.Y; y < d.Y + d.Boy; y++)
        {
            for (int x = d.X; x < d.X + d.En; x++)
            {
                if (!Var(x, y))
                    return false;
            }
        }
        return true;
    }

    public bool[,] BoslukHaritasi()
    {
        var harita = new bool[Boyut, Boyut];
        for (int y = 0; y < Boyut; y++)
        {
            for (int x = 0; x < Boyut; x++)
                harita[x, y] = !hucreler[x, y];
        }
        return harita;
    }
}
