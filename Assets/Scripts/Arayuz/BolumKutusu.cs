using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class BolumKutusu
{
    public const float Boyut = 220f;

    public static void Kur(RectTransform ust, Vector2 konum, int sira, bool acik, bool siradaki, bool bitti,
        int rekor, Action secildi)
    {
        Color zemin = siradaki ? Renkler.Turuncu : acik ? Renkler.Panel : Renkler.BosKare;
        RectTransform kutu;
        if (acik)
        {
            Button buton = ArayuzKurucu.Buton("Bolum " + (sira + 1), ust, zemin);
            buton.onClick.AddListener(() => secildi());
            kutu = (RectTransform)buton.transform;
        }
        else
        {
            kutu = ArayuzKurucu.Resim("Kilitli " + (sira + 1), ust, SekilUretici.Dolu(), zemin).rectTransform;
        }

        kutu.anchorMin = new Vector2(0.5f, 1f);
        kutu.anchorMax = new Vector2(0.5f, 1f);
        kutu.sizeDelta = new Vector2(Boyut, Boyut);
        kutu.anchoredPosition = konum;

        Color sayiRengi = siradaki ? Renkler.OynaYazisi : acik ? Renkler.Yazi : Renkler.SolukYazi;
        Yazi(kutu, (sira + 1).ToString(), 84f, sayiRengi, 18f);

        if (bitti)
            Yazi(kutu, rekor.ToString(), 32f, Renkler.Seri, -62f);
        else if (siradaki)
            Yazi(kutu, "Sıradaki", 32f, Renkler.OynaYazisi, -62f);
    }

    private static void Yazi(Transform ust, string metin, float boyut, Color renk, float y)
    {
        TextMeshProUGUI yazi = ArayuzKurucu.Yazi("Yazi", ust, metin, boyut, renk);
        ArayuzKurucu.Ortala(yazi.rectTransform, 0f, y, Boyut - 16f, boyut + 16f);
    }
}
