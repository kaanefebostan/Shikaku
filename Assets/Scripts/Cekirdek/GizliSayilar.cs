using System;
using System.Collections.Generic;

public class GizliSayilar
{
    private const int EnAzEsik = 2;
    private const double TemelOran = 0.35;
    private const double SiraOrani = 0.2;

    private readonly Bulmaca bulmaca;
    private readonly Dictionary<Ipucu, int> esikler = new Dictionary<Ipucu, int>();

    public GizliSayilar(Bulmaca bulmaca)
    {
        this.bulmaca = bulmaca;
        int sira = 0;
        int sayiAdedi = bulmaca.Ipuclari.Count;
        foreach (Ipucu ipucu in bulmaca.Ipuclari)
        {
            if (!ipucu.Gizli)
                continue;

            double oran = TemelOran + SiraOrani * sira;
            esikler[ipucu] = Math.Max(EnAzEsik, (int)Math.Round(sayiAdedi * oran, MidpointRounding.AwayFromZero));
            sira++;
        }
    }

    public float Doluluk(Ipucu ipucu, int dogruAdedi)
    {
        return Math.Min(1f, (float)dogruAdedi / esikler[ipucu]);
    }

    public List<Ipucu> Ilerle(int dogruAdedi)
    {
        var acilanlar = new List<Ipucu>();
        foreach (var cift in esikler)
        {
            if (bulmaca.GizliMi(cift.Key) && dogruAdedi >= cift.Value)
            {
                bulmaca.Ac(cift.Key);
                acilanlar.Add(cift.Key);
            }
        }
        return acilanlar;
    }
}
