using System;
using System.Collections.Generic;

public class Bulmaca
{
    public readonly TahtaSekli Sekil;
    public readonly IReadOnlyList<Ipucu> Ipuclari;
    public readonly IReadOnlyList<Duvar> Duvarlar;

    private readonly HashSet<Ipucu> acilanlar = new HashSet<Ipucu>();

    public int Boyut => Sekil.Boyut;

    public Bulmaca(TahtaSekli sekil, List<Ipucu> ipuclari, IReadOnlyList<Duvar> duvarlar = null)
    {
        Sekil = sekil;
        Ipuclari = ipuclari;
        Duvarlar = duvarlar ?? new List<Duvar>();
    }

    public static Bulmaca Satirlardan(params string[] satirlar)
    {
        var ipuclari = new List<Ipucu>();
        for (int y = 0; y < satirlar.Length; y++)
        {
            string[] hucreler = satirlar[y].Split(' ');
            if (hucreler.Length != satirlar.Length)
                throw new ArgumentException("Bulmaca kare olmali. Hatali satir: " + y);

            for (int x = 0; x < hucreler.Length; x++)
            {
                if (hucreler[x] != ".")
                    ipuclari.Add(new Ipucu(x, y, int.Parse(hucreler[x])));
            }
        }
        return new Bulmaca(TahtaSekli.Kare(satirlar.Length), ipuclari);
    }

    public bool GizliMi(Ipucu ipucu)
    {
        return ipucu.Gizli && !acilanlar.Contains(ipucu);
    }

    public void Ac(Ipucu ipucu)
    {
        acilanlar.Add(ipucu);
    }

    public List<Ipucu> Icindekiler(Dikdortgen alan)
    {
        var sonuc = new List<Ipucu>();
        foreach (Ipucu ipucu in Ipuclari)
        {
            if (alan.Icerir(ipucu.X, ipucu.Y))
                sonuc.Add(ipucu);
        }
        return sonuc;
    }

    public bool DuvarKeser(Dikdortgen alan)
    {
        foreach (Duvar duvar in Duvarlar)
        {
            if (duvar.Keser(alan))
                return true;
        }
        return false;
    }

    public bool DogruMu(Dikdortgen alan)
    {
        if (!Sekil.Sigar(alan) || DuvarKeser(alan))
            return false;

        List<Ipucu> icindekiler = Icindekiler(alan);
        if (icindekiler.Count != 1)
            return false;

        Ipucu ipucu = icindekiler[0];
        return (GizliMi(ipucu) || ipucu.Sayi == alan.Alan) && (!ipucu.Kare || alan.KareMi);
    }
}
