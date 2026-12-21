using System.Collections.Generic;

public class SeriSayaci
{
    private readonly HashSet<Dikdortgen> sayilanlar = new HashSet<Dikdortgen>();

    public int Seri { get; private set; }
    public int ToplamDogru => sayilanlar.Count;

    public bool DogruHamle(Dikdortgen d)
    {
        if (!sayilanlar.Add(d))
            return false;

        Seri++;
        return true;
    }

    public void Sifirla()
    {
        Seri = 0;
    }
}
