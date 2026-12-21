using System.Collections.Generic;

public class RastgeleUretec
{
    private uint durum;

    public RastgeleUretec(int seed)
    {
        durum = unchecked((uint)seed);
    }

    public double Sonraki()
    {
        unchecked
        {
            durum += 0x6D2B79F5u;
            uint t = (durum ^ (durum >> 15)) * (1u | durum);
            t = (t + (t ^ (t >> 7)) * (61u | t)) ^ t;
            return (t ^ (t >> 14)) / 4294967296.0;
        }
    }

    public int Sayi(int ustSinir)
    {
        return (int)(Sonraki() * ustSinir);
    }

    public T Sec<T>(IReadOnlyList<T> liste)
    {
        return liste[Sayi(liste.Count)];
    }
}
