using UnityEngine;

public class BolumResmi
{
    private const int HucrePikseli = 16;

    private readonly int boyut;
    private readonly bool gecici;

    public Texture2D Doku { get; }

    public BolumResmi(Texture2D hazirResim, Bolum bolum)
    {
        boyut = bolum.Sekil.Boyut;
        gecici = hazirResim == null;
        Doku = gecici ? YerTutucuResim.Uret(boyut, bolum.Seed) : hazirResim;

        int beklenen = boyut * HucrePikseli;
        if (Doku.width != beklenen || Doku.height != beklenen)
            Debug.LogWarning(Doku.name + " " + beklenen + "x" + beklenen + " olmali, ama "
                + Doku.width + "x" + Doku.height + ".");
    }

    public Rect Parca(Dikdortgen d)
    {
        float hucre = 1f / boyut;
        return new Rect(
            d.X * hucre,
            1f - (d.Y + d.Boy) * hucre,
            d.En * hucre,
            d.Boy * hucre);
    }

    public void Temizle()
    {
        if (gecici)
            Object.Destroy(Doku);
    }
}
