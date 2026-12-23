using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PosterEkrani
{
    private const int EnUstSira = 10;
    private const float PosterEni = 1000f;

    private readonly GameObject tuval;
    private readonly RectTransform alan;
    private readonly TextMeshProUGUI ad;

    public bool Acik => tuval.activeSelf;

    public PosterEkrani()
    {
        tuval = TamEkran.Kur("PosterTuvali", "Poster", EnUstSira, "PosterGeri", Kapat);
        alan = ArayuzKurucu.Kutu("PosterAlani", tuval.transform);
        ArayuzKurucu.Ortala(alan, 0f, 80f, PosterEni, PosterEni / PosterGorunumu.Oran);
        ad = ArayuzKurucu.Yazi("TemaAdi", tuval.transform, "", 64f, Renkler.Seri);
        ArayuzKurucu.Ortala(ad.rectTransform, 0f, -260f, PosterEni, 100f);
        GuvenliAlan.Uygula(tuval.transform);
        tuval.SetActive(false);
    }

    public void Ac(string temaAdi, Texture2D poster, IReadOnlyList<Texture2D> resimler)
    {
        foreach (Transform eski in alan)
            Object.Destroy(eski.gameObject);
        ad.text = temaAdi + " posteri";
        tuval.SetActive(true);
        PosterGorunumu.Kur(alan, poster, resimler);
    }

    public void Kapat()
    {
        tuval.SetActive(false);
    }
}
