using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DikdortgenCizici
{
    private readonly RectTransform katman;
    private readonly IzgaraOlcusu olcu;
    private readonly Bulmaca bulmaca;
    private readonly BolumResmi resim;
    private readonly Dictionary<Dikdortgen, DikdortgenGorunumu> gorunumler =
        new Dictionary<Dikdortgen, DikdortgenGorunumu>();

    public DikdortgenCizici(RectTransform tahta, IzgaraOlcusu olcu, Bulmaca bulmaca, BolumResmi resim)
    {
        this.olcu = olcu;
        this.bulmaca = bulmaca;
        this.resim = resim;
        katman = ArayuzKurucu.Kutu("Dikdortgenler", tahta);
        ArayuzKurucu.Doldur(katman);
        ArayuzKurucu.AltTuval(katman);
    }

    public DikdortgenGorunumu Gorunum(Dikdortgen d)
    {
        return gorunumler[d];
    }

    public void Yenile(IReadOnlyList<Dikdortgen> dikdortgenler)
    {
        foreach (Dikdortgen eski in gorunumler.Keys.Except(dikdortgenler).ToList())
        {
            gorunumler[eski].Sil();
            gorunumler.Remove(eski);
        }

        foreach (Dikdortgen d in dikdortgenler)
        {
            if (!gorunumler.ContainsKey(d))
                gorunumler.Add(d, new DikdortgenGorunumu(katman, olcu, d, bulmaca.DogruMu(d), resim));
        }
    }
}
