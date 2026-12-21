using System.Collections.Generic;
using UnityEngine;

public class SayiCizici
{
    private readonly Bulmaca bulmaca;
    private readonly Dictionary<Ipucu, SayiGorunumu> gorunumler = new Dictionary<Ipucu, SayiGorunumu>();
    private readonly HashSet<Ipucu> kapaliSayilar = new HashSet<Ipucu>();

    public SayiCizici(RectTransform tahta, IzgaraOlcusu olcu, Bulmaca bulmaca)
    {
        this.bulmaca = bulmaca;
        RectTransform katman = ArayuzKurucu.Kutu("Sayilar", tahta);
        ArayuzKurucu.Doldur(katman);

        foreach (Ipucu ipucu in bulmaca.Ipuclari)
            gorunumler.Add(ipucu, new SayiGorunumu(katman, olcu, ipucu));
    }

    public void Yenile(IReadOnlyList<Dikdortgen> dikdortgenler)
    {
        kapaliSayilar.Clear();
        foreach (Dikdortgen d in dikdortgenler)
        {
            if (bulmaca.DogruMu(d))
                kapaliSayilar.UnionWith(bulmaca.Icindekiler(d));
        }
        VurguyuKaldir();
    }

    public void Vurgula(Dikdortgen alan)
    {
        foreach (var cift in gorunumler)
            cift.Value.Goster(kapaliSayilar.Contains(cift.Key), alan.Icerir(cift.Key.X, cift.Key.Y));
    }

    public void VurguyuKaldir()
    {
        foreach (var cift in gorunumler)
            cift.Value.Goster(kapaliSayilar.Contains(cift.Key), false);
    }
}
