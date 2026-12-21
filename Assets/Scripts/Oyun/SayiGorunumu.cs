using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SayiGorunumu
{
    private const float NormalYazi = 0.48f;
    private const float KapaliYazi = 0.28f;
    private const float DaireCapi = 0.44f;
    private const float VurguBuyuklugu = 1.12f;

    private readonly float hucreBoyu;
    private readonly RectTransform kap;
    private readonly Image daire;
    private readonly TextMeshProUGUI yazi;

    public SayiGorunumu(RectTransform katman, IzgaraOlcusu olcu, Ipucu ipucu)
    {
        hucreBoyu = olcu.HucreBoyu;

        kap = ArayuzKurucu.Kutu("Sayi " + ipucu.X + "," + ipucu.Y, katman);
        olcu.Yerlestir(kap, new Dikdortgen(ipucu.X, ipucu.Y, 1, 1), 0f);

        daire = ArayuzKurucu.Resim("Daire", kap, SekilUretici.Daire(), Renkler.SayiZemini);
        daire.type = Image.Type.Simple;
        ArayuzKurucu.Ortala(daire.rectTransform, 0f, 0f, hucreBoyu * DaireCapi, hucreBoyu * DaireCapi);

        yazi = ArayuzKurucu.Yazi("Yazi", kap, ipucu.Sayi.ToString(), hucreBoyu * NormalYazi, Renkler.Yazi);
        yazi.fontStyle = FontStyles.Bold;
        ArayuzKurucu.Doldur(yazi.rectTransform);

        Goster(false, false);
    }

    public void Goster(bool kapali, bool vurgulu)
    {
        bool parlak = vurgulu && !kapali;
        daire.enabled = kapali;
        yazi.fontSize = hucreBoyu * (kapali ? KapaliYazi : NormalYazi);
        yazi.color = parlak ? Renkler.Dogru : kapali ? Color.white : Renkler.Yazi;
        kap.localScale = Vector3.one * (parlak ? VurguBuyuklugu : 1f);
    }
}
