using System;
using UnityEngine;

public class GunlukButonu
{
    private readonly IkiSatirliButon buton;

    public GunlukButonu(Transform ust, float y, float en, float boy, Action basildi)
    {
        buton = new IkiSatirliButon("GunlukButonu", ust, "Günlük bulmaca", y, en, boy, () =>
        {
            if (GunlukKaydi.Acik)
                basildi();
            else
                buton.Esnet();
        });
    }

    public void Yenile(DateTime simdi)
    {
        if (!GunlukKaydi.Acik)
        {
            buton.Yaz(false, GunlukBulmaca.AcilisBolumu + ". bölümü bitirince açılır", Renkler.SolukYazi);
            return;
        }

        int bugun = GunlukBulmaca.Gun(simdi);
        int seri = GunlukKaydi.Seri(bugun);
        Color renk = seri > 0 ? Renkler.Seri : Renkler.SolukYazi;
        if (GunlukKaydi.CozulduMu(bugun))
            buton.Yaz(true, "Bugün çözüldü  ·  " + seri + " günlük seri", renk);
        else if (seri > 0)
            buton.Yaz(true, seri + " günlük seri, bugün de çöz!", renk);
        else
            buton.Yaz(true, "Her gün yeni bir bulmaca", renk);
    }
}
