using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SayiGorunumu
{
    private const float NormalYazi = 0.48f;
    private const float KareYazisi = 0.4f;
    private const float KapaliYazi = 0.28f;
    private const float DaireCapi = 0.44f;
    private const float CerceveBoyu = 0.62f;
    private const float KapaliCerceveBoyu = 0.46f;
    private const float CerceveInceltme = 2f;
    private const float VurguBuyuklugu = 1.12f;

    private readonly float hucreBoyu;
    private readonly bool kare;
    private readonly RectTransform kap;
    private readonly Image zemin;
    private readonly Image cerceve;
    private readonly TextMeshProUGUI yazi;

    public SayiGorunumu(RectTransform katman, IzgaraOlcusu olcu, Ipucu ipucu)
    {
        hucreBoyu = olcu.HucreBoyu;
        kare = ipucu.Kare;

        kap = ArayuzKurucu.Kutu("Sayi " + ipucu.X + "," + ipucu.Y, katman);
        olcu.Yerlestir(kap, new Dikdortgen(ipucu.X, ipucu.Y, 1, 1), 0f);

        zemin = ArayuzKurucu.Resim("Zemin", kap, kare ? SekilUretici.Dolu() : SekilUretici.Daire(), Renkler.SayiZemini);
        if (!kare)
            zemin.type = Image.Type.Simple;
        ArayuzKurucu.Ortala(zemin.rectTransform, 0f, 0f, hucreBoyu * DaireCapi, hucreBoyu * DaireCapi);

        if (kare)
        {
            cerceve = ArayuzKurucu.Resim("Cerceve", kap, SekilUretici.Cerceve(), Renkler.KareSayi);
            cerceve.pixelsPerUnitMultiplier = CerceveInceltme;
        }

        yazi = ArayuzKurucu.Yazi("Yazi", kap, ipucu.Sayi.ToString(), hucreBoyu * NormalYazi, Renkler.Yazi);
        yazi.fontStyle = FontStyles.Bold;
        ArayuzKurucu.Doldur(yazi.rectTransform);

        Goster(false, false);
    }

    public void Goster(bool kapali, bool vurgulu)
    {
        bool parlak = vurgulu && !kapali;
        zemin.enabled = kapali;
        yazi.fontSize = hucreBoyu * (kapali ? KapaliYazi : kare ? KareYazisi : NormalYazi);
        yazi.color = parlak ? Renkler.Dogru : kapali ? Color.white : kare ? Renkler.KareSayi : Renkler.Yazi;
        kap.localScale = Vector3.one * (parlak ? VurguBuyuklugu : 1f);

        if (cerceve == null)
            return;

        float boy = hucreBoyu * (kapali ? KapaliCerceveBoyu : CerceveBoyu);
        ArayuzKurucu.Ortala(cerceve.rectTransform, 0f, 0f, boy, boy);
        cerceve.color = parlak ? Renkler.Dogru : Renkler.KareSayi;
    }
}
