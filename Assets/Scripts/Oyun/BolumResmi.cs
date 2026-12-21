using UnityEngine;

public class BolumResmi
{
    private const int HucrePikseli = 16;

    private readonly int boyut;
    private readonly bool gecici;
    private readonly Color32[] pikseller;

    public Texture2D Doku { get; }

    public BolumResmi(Texture2D hazirResim, Bolum bolum)
    {
        boyut = bolum.Sekil.Boyut;
        gecici = hazirResim == null;
        Doku = gecici ? YerTutucuResim.Uret(boyut, bolum.Seed) : hazirResim;

        pikseller = ResimOkuyucu.PikselleriOku(Doku);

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

    public Color32 RastgeleRenk(Dikdortgen d, System.Random rastgele)
    {
        Rect parca = Parca(d);
        int x = (int)((parca.x + rastgele.NextDouble() * parca.width) * Doku.width);
        int y = (int)((parca.y + rastgele.NextDouble() * parca.height) * Doku.height);
        x = Mathf.Clamp(x, 0, Doku.width - 1);
        y = Mathf.Clamp(y, 0, Doku.height - 1);
        return pikseller[y * Doku.width + x];
    }

    public void Temizle()
    {
        if (gecici)
            Object.Destroy(Doku);
    }
}
