using System.Collections.Generic;
using UnityEngine;

public class DuvarCizici
{
    private const float KalinlikOrani = 0.16f;

    public DuvarCizici(RectTransform tahta, IzgaraOlcusu olcu, Bulmaca bulmaca)
    {
        if (bulmaca.Duvarlar.Count == 0)
            return;

        RectTransform katman = ArayuzKurucu.Kutu("Duvarlar", tahta);
        ArayuzKurucu.Doldur(katman);
        ArayuzKurucu.AltTuval(katman);

        var duvarlar = new HashSet<Duvar>(bulmaca.Duvarlar);
        foreach (Duvar duvar in bulmaca.Duvarlar)
        {
            if (duvarlar.Contains(Onceki(duvar)))
                continue;

            int uzunluk = 1;
            while (duvarlar.Contains(Ileri(duvar, uzunluk)))
                uzunluk++;
            Ciz(katman, olcu.HucreBoyu, duvar, uzunluk);
        }
    }

    private static Duvar Onceki(Duvar d)
    {
        return d.Dikey ? new Duvar(d.X, d.Y - 1, true) : new Duvar(d.X - 1, d.Y, false);
    }

    private static Duvar Ileri(Duvar d, int adim)
    {
        return d.Dikey ? new Duvar(d.X, d.Y + adim, true) : new Duvar(d.X + adim, d.Y, false);
    }

    private static void Ciz(RectTransform katman, float h, Duvar duvar, int uzunluk)
    {
        float kalinlik = h * KalinlikOrani;
        var cizgi = ArayuzKurucu.Resim("Duvar", katman, SekilUretici.Dolu(), Renkler.Duvar);
        cizgi.raycastTarget = false;
        RectTransform rt = cizgi.rectTransform;
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        if (duvar.Dikey)
        {
            rt.anchoredPosition = new Vector2((duvar.X + 1) * h, -(duvar.Y + uzunluk / 2f) * h);
            rt.sizeDelta = new Vector2(kalinlik, uzunluk * h + kalinlik);
        }
        else
        {
            rt.anchoredPosition = new Vector2((duvar.X + uzunluk / 2f) * h, -(duvar.Y + 1) * h);
            rt.sizeDelta = new Vector2(uzunluk * h + kalinlik, kalinlik);
        }
    }
}
