using System.Collections.Generic;

public static class BulmacaDenetcisi
{
    private const int EnKucukSayi = 2;
    private const int CozumSiniri = 2;
    private const int IsaretsizKareKenari = 2;

    public static bool UygunMu(Bulmaca bulmaca, int enAzZorluk, bool isaretsizKareGerekli = true)
    {
        foreach (Ipucu ipucu in bulmaca.Ipuclari)
        {
            if (ipucu.Sayi < EnKucukSayi)
                return false;
        }

        if (MantikOlcer.Zorluk(bulmaca, out List<Dikdortgen> cozum) < enAzZorluk)
            return false;

        if (isaretsizKareGerekli && !IsaretsizKareVar(bulmaca, cozum))
            return false;

        return KareGerekli(bulmaca) && GizlilerAcilir(bulmaca) && AcilincaTekCozum(bulmaca);
    }

    public static bool IsaretsizKareVar(Bulmaca bulmaca, List<Dikdortgen> cozum)
    {
        foreach (Dikdortgen d in cozum)
        {
            Ipucu ipucu = bulmaca.Icindekiler(d)[0];
            if (d.KareMi && d.En == IsaretsizKareKenari && !ipucu.Kare && !ipucu.Gizli)
                return true;
        }
        return false;
    }

    private static bool KareGerekli(Bulmaca bulmaca)
    {
        bool kareVar = false;
        var kareSiz = new List<Ipucu>();
        foreach (Ipucu ip in bulmaca.Ipuclari)
        {
            kareVar |= ip.Kare;
            kareSiz.Add(new Ipucu(ip.X, ip.Y, ip.Sayi, false, ip.Gizli));
        }

        if (!kareVar)
            return true;
        return Cozucu.CozumSay(new Bulmaca(bulmaca.Sekil, kareSiz, bulmaca.Duvarlar), CozumSiniri) == CozumSiniri;
    }

    private static bool GizlilerAcilir(Bulmaca bulmaca)
    {
        var gizliler = new GizliSayilar(bulmaca);
        int sayiAdedi = bulmaca.Ipuclari.Count;
        int gizliAdedi = 0;
        foreach (Ipucu ip in bulmaca.Ipuclari)
        {
            if (ip.Gizli)
                gizliAdedi++;
        }

        int sira = 0;
        foreach (Ipucu ip in bulmaca.Ipuclari)
        {
            if (!ip.Gizli)
                continue;
            int ulasilabilir = sayiAdedi - gizliAdedi + sira;
            if (gizliler.Doluluk(ip, ulasilabilir) < 1f)
                return false;
            sira++;
        }
        return true;
    }

    private static bool AcilincaTekCozum(Bulmaca bulmaca)
    {
        var kopya = new Bulmaca(bulmaca.Sekil, new List<Ipucu>(bulmaca.Ipuclari), bulmaca.Duvarlar);
        foreach (Ipucu ip in kopya.Ipuclari)
            kopya.Ac(ip);
        return Cozucu.CozumSay(kopya, CozumSiniri) == 1;
    }
}
