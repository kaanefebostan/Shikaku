using UnityEngine;

public class SeriYazisi
{
    private const int EnBuyukSeviye = 6;
    private const float TemelBoyut = 56f;
    private const float SeviyeArtisi = 6f;
    private const float AsagiKayma = 40f;
    private const float EnOrani = 4.8f;
    private const float BoyOrani = 1.5f;

    private readonly RectTransform katman;
    private readonly IzgaraOlcusu olcu;
    private GameObject sonYazi;

    public SeriYazisi(RectTransform tahta, IzgaraOlcusu olcu)
    {
        this.olcu = olcu;
        katman = ArayuzKurucu.Kutu("SeriYazilari", tahta);
        ArayuzKurucu.Doldur(katman);
    }

    public void Goster(Dikdortgen d, int seri)
    {
        if (sonYazi != null)
            Object.Destroy(sonYazi);

        float yaziBoyutu = TemelBoyut + SeviyeArtisi * Mathf.Min(seri, EnBuyukSeviye);
        float en = yaziBoyutu * EnOrani;
        float boy = yaziBoyutu * BoyOrani;
        float yatayPay = (olcu.TahtaBoyu - en) / 2f;
        Vector2 merkez = olcu.Merkez(d);

        var zemin = ArayuzKurucu.Resim("Seri", katman, SekilUretici.Dolu(), Renkler.EtiketZemini);
        ArayuzKurucu.Ortala(
            zemin.rectTransform,
            Mathf.Clamp(merkez.x, -yatayPay, yatayPay),
            merkez.y - AsagiKayma,
            en,
            boy);

        string metin = seri == 1 ? "1 doğru!" : seri + " seri!";
        var yazi = ArayuzKurucu.Yazi("Yazi", zemin.transform, metin, yaziBoyutu, Renkler.Seri);
        ArayuzKurucu.Doldur(yazi.rectTransform);
        zemin.gameObject.AddComponent<YuzenYazi>();
        sonYazi = zemin.gameObject;
    }
}
