using UnityEngine;

public class OgreticiAkisi
{
    private readonly Bulmaca bulmaca;
    private readonly IpucuVerici ipucuVerici;
    private OgreticiEli el;

    public OgreticiAkisi(RectTransform tahta, IzgaraOlcusu olcu, Bulmaca bulmaca, IpucuVerici ipucuVerici)
    {
        this.bulmaca = bulmaca;
        this.ipucuVerici = ipucuVerici;
        el = OgreticiEli.Kur(tahta, olcu);
    }

    public static bool GerekliMi(int sira)
    {
        return sira == 0 && !IlerlemeKaydi.OgreticiGoruldu && !IlerlemeKaydi.BittiMi(0);
    }

    public void Surdur()
    {
        if (el == null)
            return;

        if (ipucuVerici.Sonraki(out IpucuHamlesi hamle) && !hamle.Sil)
            el.Goster(hamle.Alan);
        else
            el.Gizle();
    }

    public void Duraklat()
    {
        if (el != null)
            el.Gizle();
    }

    public void HamleYapildi(Dikdortgen yeni)
    {
        if (el == null || !bulmaca.DogruMu(yeni))
            return;

        IlerlemeKaydi.OgreticiGoruldu = true;
        Object.Destroy(el.gameObject);
        el = null;
    }
}
