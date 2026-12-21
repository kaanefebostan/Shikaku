using System.Collections.Generic;
using UnityEngine;

public class DikdortgenCizici
{
    private const float Bosluk = 8f;

    private readonly RectTransform katman;
    private readonly IzgaraOlcusu olcu;
    private readonly Bulmaca bulmaca;

    public DikdortgenCizici(RectTransform tahta, IzgaraOlcusu olcu, Bulmaca bulmaca)
    {
        this.olcu = olcu;
        this.bulmaca = bulmaca;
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
        var zemin = ArayuzKurucu.Resim("Dogru", katman, SekilUretici.Dolu(), Renkler.Saydam(Renkler.Dogru, 0.35f));
        olcu.Yerlestir(zemin.rectTransform, d, Bosluk);

        var kenar = ArayuzKurucu.Resim("Kenar", zemin.transform, SekilUretici.Cerceve(), Renkler.Saydam(Color.white, 0.55f));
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
