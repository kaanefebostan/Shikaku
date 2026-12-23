using System.Collections.Generic;

public static class DuvarYerlestirici
{
    private const int EnFazlaDuvar = 6;
    private const int EnUzunDuvar = 3;

    public static Bulmaca Yerlestir(Bulmaca bulmaca, List<Dikdortgen> cozum, RastgeleUretec rastgele)
    {
        var duvarlar = new List<Duvar>();
        for (int i = 0; i < EnFazlaDuvar; i++)
        {
            var aday = new Bulmaca(bulmaca.Sekil, new List<Ipucu>(bulmaca.Ipuclari), duvarlar);
            List<List<Dikdortgen>> cozumler = Cozucu.Cozumler(aday, 2);
            List<Dikdortgen> baska = cozumler.Find(c => !AyniMi(c, cozum));
            if (baska == null)
                return i == 0 ? null : aday;

            List<Duvar> secenekler = Kesenler(baska, cozum);
            if (secenekler.Count == 0)
                return null;
            duvarlar = new List<Duvar>(duvarlar);
            Uzat(duvarlar, rastgele.Sec(secenekler), cozum);
        }
        return null;
    }

    private static List<Duvar> Kesenler(List<Dikdortgen> baska, List<Dikdortgen> cozum)
    {
        var sonuc = new List<Duvar>();
        foreach (Dikdortgen d in baska)
        {
            if (cozum.Contains(d))
                continue;

            for (int y = d.Y; y < d.Y + d.Boy; y++)
            {
                for (int x = d.X; x < d.X + d.En; x++)
                {
                    if (x + 1 < d.X + d.En && Ayri(cozum, x, y, x + 1, y))
                        sonuc.Add(new Duvar(x, y, true));
                    if (y + 1 < d.Y + d.Boy && Ayri(cozum, x, y, x, y + 1))
                        sonuc.Add(new Duvar(x, y, false));
                }
            }
        }
        return sonuc;
    }

    private static void Uzat(List<Duvar> duvarlar, Duvar ilk, List<Dikdortgen> cozum)
    {
        duvarlar.Add(ilk);
        int adet = 1;
        foreach (int yon in new[] { 1, -1 })
        {
            for (int adim = 1; adet < EnUzunDuvar; adim++)
            {
                var yeni = ilk.Dikey
                    ? new Duvar(ilk.X, ilk.Y + yon * adim, true)
                    : new Duvar(ilk.X + yon * adim, ilk.Y, false);
                if (duvarlar.Contains(yeni) || !SinirMi(cozum, yeni))
                    break;
                duvarlar.Add(yeni);
                adet++;
            }
        }
    }

    private static bool SinirMi(List<Dikdortgen> cozum, Duvar duvar)
    {
        return duvar.Dikey
            ? Ayri(cozum, duvar.X, duvar.Y, duvar.X + 1, duvar.Y)
            : Ayri(cozum, duvar.X, duvar.Y, duvar.X, duvar.Y + 1);
    }

    private static bool Ayri(List<Dikdortgen> cozum, int x1, int y1, int x2, int y2)
    {
        int birinci = cozum.FindIndex(d => d.Icerir(x1, y1));
        int ikinci = cozum.FindIndex(d => d.Icerir(x2, y2));
        return birinci >= 0 && ikinci >= 0 && birinci != ikinci;
    }

    private static bool AyniMi(List<Dikdortgen> a, List<Dikdortgen> b)
    {
        if (a.Count != b.Count)
            return false;
        foreach (Dikdortgen d in a)
        {
            if (!b.Contains(d))
                return false;
        }
        return true;
    }
}
