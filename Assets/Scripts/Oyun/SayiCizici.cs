using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SayiCizici
{
    private const float VurguBuyuklugu = 1.12f;

    private readonly Dictionary<Ipucu, TextMeshProUGUI> yazilar = new Dictionary<Ipucu, TextMeshProUGUI>();

    public SayiCizici(RectTransform tahta, IzgaraOlcusu olcu, Bulmaca bulmaca)
    {
        RectTransform katman = ArayuzKurucu.Kutu("Sayilar", tahta);
        ArayuzKurucu.Doldur(katman);

        foreach (Ipucu ipucu in bulmaca.Ipuclari)
        {
            var yazi = ArayuzKurucu.Yazi(
                "Sayi " + ipucu.X + "," + ipucu.Y,
                katman,
                ipucu.Sayi.ToString(),
                olcu.HucreBoyu * 0.48f,
                Renkler.Yazi);
            yazi.fontStyle = FontStyles.Bold;
            olcu.Yerlestir(yazi.rectTransform, new Dikdortgen(ipucu.X, ipucu.Y, 1, 1), 0f);
            yazilar.Add(ipucu, yazi);
        }
    }

    public void Vurgula(Dikdortgen alan)
    {
        foreach (var cift in yazilar)
            Boya(cift.Value, alan.Icerir(cift.Key.X, cift.Key.Y));
    }

    public void VurguyuKaldir()
    {
        foreach (var cift in yazilar)
            Boya(cift.Value, false);
    }

    private static void Boya(TextMeshProUGUI yazi, bool vurgulu)
    {
        yazi.color = vurgulu ? Renkler.Dogru : Renkler.Yazi;
        yazi.rectTransform.localScale = Vector3.one * (vurgulu ? VurguBuyuklugu : 1f);
    }
}
