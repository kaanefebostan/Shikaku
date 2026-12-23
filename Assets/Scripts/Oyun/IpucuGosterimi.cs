using UnityEngine;

public class IpucuGosterimi
{
    private const float Bosluk = 4f;
    private const float DolguSaydamligi = 0.28f;

    private readonly RectTransform katman;
    private readonly IzgaraOlcusu olcu;
    private GameObject kutu;

    public IpucuGosterimi(RectTransform tahta, IzgaraOlcusu olcu)
    {
        this.olcu = olcu;
        katman = ArayuzKurucu.Kutu("Ipucu", tahta);
        ArayuzKurucu.Doldur(katman);
        ArayuzKurucu.AltTuval(katman);
    }

    public void Goster(IpucuHamlesi hamle)
    {
        Gizle();
        Color renk = hamle.Sil ? Renkler.Hata : Renkler.Seri;
        RectTransform kap = ArayuzKurucu.Kutu("IpucuKutusu", katman);
        olcu.Yerlestir(kap, hamle.Alan, Bosluk);

        var dolgu = ArayuzKurucu.Resim("Dolgu", kap, SekilUretici.Dolu(), Renkler.Saydam(renk, DolguSaydamligi));
        ArayuzKurucu.Doldur(dolgu.rectTransform);
        var kenar = ArayuzKurucu.Resim("Kenar", kap, SekilUretici.Cerceve(), renk);
        ArayuzKurucu.Doldur(kenar.rectTransform);

        kap.gameObject.AddComponent<Nabiz>();
        kutu = kap.gameObject;
    }

    public void Gizle()
    {
        if (kutu != null)
            Object.Destroy(kutu);
        kutu = null;
    }
}
