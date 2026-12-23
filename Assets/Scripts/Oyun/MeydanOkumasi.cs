using System;

public class MeydanOkumasi
{
    public const float ToplamSure = 180f;

    private readonly Random rastgele;

    public int Cozulen { get; private set; }
    public float Kalan { get; private set; } = ToplamSure;
    public bool Bitti => Kalan <= 0f;
    public Bolum Bolum { get; private set; }

    public MeydanOkumasi(int seed)
    {
        rastgele = new Random(seed);
    }

    public Bolum Sonraki()
    {
        Bolum = MeydanUretici.Uret(Cozulen, rastgele);
        return Bolum;
    }

    public void Ilerle(float gecen)
    {
        Kalan = Math.Max(0f, Kalan - gecen);
    }

    public void Cozuldu()
    {
        Cozulen++;
    }
}
