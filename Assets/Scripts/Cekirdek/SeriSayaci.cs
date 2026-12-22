using System.Collections.Generic;

public class SeriSayaci
{
    private readonly HashSet<Ipucu> sayilanlar = new HashSet<Ipucu>();

    public int Seri { get; private set; }
    public int ToplamDogru => sayilanlar.Count;

    public bool DogruHamle(Ipucu ipucu)
    {
        if (!sayilanlar.Add(ipucu))
            return false;

        Seri++;
        return true;
    }

    public void Sifirla()
    {
        Seri = 0;
    }
}
