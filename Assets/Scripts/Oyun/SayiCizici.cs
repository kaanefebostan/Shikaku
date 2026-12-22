using System.Collections.Generic;
using UnityEngine;

public class SayiCizici
{
    private readonly Bulmaca bulmaca;
    private readonly Dictionary<Ipucu, SayiGorunumu> gorunumler = new Dictionary<Ipucu, SayiGorunumu>();
    private readonly Dictionary<Ipucu, int> kaplayanAlanlar = new Dictionary<Ipucu, int>();

    public SayiCizici(RectTransform tahta, IzgaraOlcusu olcu, Bulmaca bulmaca)
    {
        this.bulmaca = bulmaca;
        RectTransform katman = ArayuzKurucu.Kutu("Sayilar", tahta);
        ArayuzKurucu.AltTuval(katman);
        ArayuzKurucu.Doldur(katman);

        foreach (Ipucu ipucu in bulmaca.Ipuclari)
            gorunumler.Add(ipucu, new SayiGorunumu(katman, olcu, ipucu));
    }

    public void Yenile(IReadOnlyList<Dikdortgen> dikdortgenler)
    {
        kaplayanAlanlar.Clear();
        foreach (Dikdortgen d in dikdortgenler)
        {
            if (!bulmaca.DogruMu(d))
                continue;

            foreach (Ipucu ipucu in bulmaca.Icindekiler(d))
                kaplayanAlanlar[ipucu] = d.Alan;
        }
        VurguyuKaldir();
    }

    public List<(RectTransform kutu, int sira)> GirisParcalari()
    {
        var liste = new List<(RectTransform, int)>();
        foreach (var cift in gorunumler)
            liste.Add((cift.Value.Kok, cift.Key.X + cift.Key.Y));
        return liste;
    }

    public void HalkalariDoldur(GizliSayilar gizliler, int dogruAdedi)
    {
        foreach (var cift in gorunumler)
        {
            if (bulmaca.GizliMi(cift.Key))
                cift.Value.HalkayiDoldur(gizliler.Doluluk(cift.Key, dogruAdedi));
        }
    }

    public void Ac(Ipucu ipucu)
    {
        gorunumler[ipucu].Ac();
    }

    public void Salla(Ipucu ipucu)
    {
        gorunumler[ipucu].Salla();
    }

    public void Vurgula(Dikdortgen alan)
    {
        foreach (var cift in gorunumler)
            cift.Value.Goster(KaplayanAlan(cift.Key), alan.Icerir(cift.Key.X, cift.Key.Y));
    }

    public void VurguyuKaldir()
    {
        foreach (var cift in gorunumler)
            cift.Value.Goster(KaplayanAlan(cift.Key), false);
    }

    private int KaplayanAlan(Ipucu ipucu)
    {
        return kaplayanAlanlar.TryGetValue(ipucu, out int alan) ? alan : 0;
    }
}
