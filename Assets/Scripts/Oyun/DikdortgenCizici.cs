using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DikdortgenCizici
{
    private const float Bosluk = 8f;

    private readonly RectTransform katman;
    private readonly IzgaraOlcusu olcu;
    private readonly Bulmaca bulmaca;
    private readonly BolumResmi resim;

    public DikdortgenCizici(RectTransform tahta, IzgaraOlcusu olcu, Bulmaca bulmaca, BolumResmi resim)
    {
        this.olcu = olcu;
        this.bulmaca = bulmaca;
        this.resim = resim;
        katman = ArayuzKurucu.Kutu("Dikdortgenler", tahta);
        ArayuzKurucu.Doldur(katman);
    }

    public void Yenile(IReadOnlyList<Dikdortgen> dikdortgenler)
    {
        foreach (Transform eski in katman)
            Object.Destroy(eski.gameObject);

        foreach (Dikdortgen d in dikdortgenler)
        {
            if (bulmaca.DogruMu(d))
                DogruCiz(d);
            else
                YanlisCiz(d);
        }
    }

    private void DogruCiz(Dikdortgen d)
    {
        RectTransform kap = ArayuzKurucu.Kutu("Dogru", katman);
        olcu.Yerlestir(kap, d, Bosluk);

        var maske = ArayuzKurucu.Resim("Maske", kap, SekilUretici.Dolu(), Color.white);
        ArayuzKurucu.Doldur(maske.rectTransform);
        maske.gameObject.AddComponent<Mask>().showMaskGraphic = false;

        var parca = ArayuzKurucu.Kutu("Resim", maske.transform).gameObject.AddComponent<RawImage>();
        parca.texture = resim.Doku;
        parca.uvRect = resim.Parca(d);
        parca.raycastTarget = false;
        ArayuzKurucu.Doldur(parca.rectTransform);
        parca.rectTransform.offsetMin = Vector2.one * -Bosluk;
        parca.rectTransform.offsetMax = Vector2.one * Bosluk;

        var kenar = ArayuzKurucu.Resim("Kenar", kap, SekilUretici.Cerceve(), Renkler.Saydam(Color.white, 0.55f));
        ArayuzKurucu.Doldur(kenar.rectTransform);
    }

    private void YanlisCiz(Dikdortgen d)
    {
        var zemin = ArayuzKurucu.Resim("Yanlis", katman, null, Renkler.Saydam(Renkler.Hata, 0.2f));
        olcu.Yerlestir(zemin.rectTransform, d, Bosluk);

        var kenar = ArayuzKurucu.Kutu("Kenar", zemin.transform).gameObject.AddComponent<KesikCerceve>();
        kenar.color = Renkler.Hata;
        kenar.raycastTarget = false;
        ArayuzKurucu.Doldur(kenar.rectTransform);
    }
}
