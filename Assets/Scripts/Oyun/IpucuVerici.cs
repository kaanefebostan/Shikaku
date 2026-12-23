using System.Collections.Generic;

public class IpucuVerici
{
    private readonly Bulmaca bulmaca;
    private readonly TahtaDurumu durum;
    private readonly IpucuGosterimi gosterim;
    private readonly List<Dikdortgen> cozum;

    public IpucuVerici(Bulmaca bulmaca, TahtaDurumu durum, IpucuGosterimi gosterim)
    {
        this.bulmaca = bulmaca;
        this.durum = durum;
        this.gosterim = gosterim;
        cozum = Cozucu.IlkCozum(bulmaca) ?? new List<Dikdortgen>();
    }

    public bool Sonraki(out IpucuHamlesi hamle)
    {
        return IpucuBulucu.Bul(bulmaca, cozum, durum.Dikdortgenler, out hamle);
    }

    public bool Ver()
    {
        if (!Sonraki(out IpucuHamlesi hamle))
            return false;

        gosterim.Goster(hamle);
        return true;
    }

    public void Gizle()
    {
        gosterim.Gizle();
    }
}
