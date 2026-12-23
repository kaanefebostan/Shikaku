using System;
using UnityEngine;

public class MeydanButonu
{
    private readonly IkiSatirliButon buton;

    public MeydanButonu(Transform ust, float y, float en, float boy, Action basildi)
    {
        buton = new IkiSatirliButon("MeydanButonu", ust, "Zamana karşı", y, en, boy, () =>
        {
            if (MeydanKaydi.Acik)
                basildi();
            else
                buton.Esnet();
        });
    }

    public void Yenile()
    {
        if (!MeydanKaydi.Acik)
            buton.Yaz(false, MeydanKaydi.AcilisBolumu + ". bölümü bitirince açılır", Renkler.SolukYazi);
        else if (MeydanKaydi.EnIyi > 0)
            buton.Yaz(true, "En iyi: 3 dakikada " + MeydanKaydi.EnIyi + " bulmaca", Renkler.Seri);
        else
            buton.Yaz(true, "3 dakikada kaç bulmaca çözersin?", Renkler.SolukYazi);
    }
}
