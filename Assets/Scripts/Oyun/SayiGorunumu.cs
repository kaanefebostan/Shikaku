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
    private const float HalkaCapi = 0.7f;
    private const float ParlamaCapi = 0.9f;
    private const float VurguBuyuklugu = 1.12f;

    private readonly Ipucu ipucu;
    private readonly float hucreBoyu;
    private readonly RectTransform kap;
    private readonly Image zemin;
    private readonly Image cerceve;
    private readonly Image halkaZemini;
    private readonly Image halka;
    private readonly AcilmaEfekti acilma;
    private readonly Esneme esneme;
    private readonly TextMeshProUGUI yazi;
    private bool gizli;
    private int sonAlan = -1;
    private bool sonVurgu;
    private bool sonGizli;

    public RectTransform Kok => kap;

    public SayiGorunumu(RectTransform katman, IzgaraOlcusu olcu, Ipucu ipucu)
    {
        this.ipucu = ipucu;
        hucreBoyu = olcu.HucreBoyu;
        gizli = ipucu.Gizli;

        kap = ArayuzKurucu.Kutu("Sayi " + ipucu.X + "," + ipucu.Y, katman);
        olcu.Yerlestir(kap, new Dikdortgen(ipucu.X, ipucu.Y, 1, 1), 0f);
        RectTransform icerik = ArayuzKurucu.Kutu("Icerik", kap);
        ArayuzKurucu.Doldur(icerik);
        esneme = icerik.gameObject.AddComponent<Esneme>();
        esneme.enabled = false;

        if (ipucu.Gizli)
        {
            var parlama = Daire("Parlama", icerik, SekilUretici.Daire(), Renkler.Gizli, ParlamaCapi);
            acilma = icerik.gameObject.AddComponent<AcilmaEfekti>();
            acilma.Kur(parlama, hucreBoyu * ParlamaCapi);

            halkaZemini = Daire("HalkaZemini", icerik, SekilUretici.Halka(), Renkler.GizliHalka, HalkaCapi);
            halka = Daire("Halka", icerik, SekilUretici.Halka(), Renkler.Gizli, HalkaCapi);
            halka.type = Image.Type.Filled;
            halka.fillMethod = Image.FillMethod.Radial360;
            halka.fillOrigin = (int)Image.Origin360.Top;
            halka.fillClockwise = true;
            halka.fillAmount = 0f;
        }

        zemin = ipucu.Kare
            ? ArayuzKurucu.Resim("Zemin", icerik, SekilUretici.Dolu(), Renkler.SayiZemini)
            : Daire("Zemin", icerik, SekilUretici.Daire(), Renkler.SayiZemini, DaireCapi);
        ArayuzKurucu.Ortala(zemin.rectTransform, 0f, 0f, hucreBoyu * DaireCapi, hucreBoyu * DaireCapi);

        if (ipucu.Kare)
        {
            cerceve = ArayuzKurucu.Resim("Cerceve", icerik, SekilUretici.Cerceve(), Renkler.KareSayi);
            cerceve.pixelsPerUnitMultiplier = CerceveInceltme;
        }

        yazi = ArayuzKurucu.Yazi("Yazi", icerik, "", hucreBoyu * NormalYazi, Renkler.Yazi);
        yazi.fontStyle = FontStyles.Bold;
        ArayuzKurucu.Doldur(yazi.rectTransform);

        Goster(0, false);
    }

    public void HalkayiDoldur(float oran)
    {
        if (halka != null)
            halka.fillAmount = oran;
    }

    public void Salla()
    {
        esneme.Basla();
    }

    public void Ac()
    {
        gizli = false;
        halka.enabled = false;
        halkaZemini.enabled = false;
        acilma.Basla();
    }

    public void Goster(int kaplayanAlan, bool vurgulu)
    {
        if (kaplayanAlan == sonAlan && vurgulu == sonVurgu && gizli == sonGizli)
            return;

        sonAlan = kaplayanAlan;
        sonVurgu = vurgulu;
        sonGizli = gizli;
        bool kapali = kaplayanAlan > 0;
        bool parlak = vurgulu && !kapali;
        zemin.enabled = kapali;
        if (halka != null)
        {
            halka.enabled = gizli && !kapali;
            halkaZemini.enabled = gizli && !kapali;
        }

        yazi.text = !gizli ? ipucu.Sayi.ToString() : kapali ? kaplayanAlan.ToString() : "?";
        yazi.fontSize = hucreBoyu * (kapali ? KapaliYazi : ipucu.Kare ? KareYazisi : NormalYazi);
        yazi.color = parlak ? Renkler.Dogru : kapali ? (ipucu.Gizli ? Renkler.Gizli : Color.white) : AnaRenk();
        kap.localScale = Vector3.one * (parlak ? VurguBuyuklugu : 1f);

        if (cerceve == null)
            return;

        float boy = hucreBoyu * (kapali ? KapaliCerceveBoyu : CerceveBoyu);
        ArayuzKurucu.Ortala(cerceve.rectTransform, 0f, 0f, boy, boy);
        cerceve.color = parlak ? Renkler.Dogru : Renkler.KareSayi;
    }

    private Color AnaRenk()
    {
        return ipucu.Kare ? Renkler.KareSayi : ipucu.Gizli ? Renkler.Gizli : Renkler.Yazi;
    }

    private Image Daire(string ad, Transform ust, Sprite sekil, Color renk, float cap)
    {
        var resim = ArayuzKurucu.Resim(ad, ust, sekil, renk);
        resim.type = Image.Type.Simple;
        ArayuzKurucu.Ortala(resim.rectTransform, 0f, 0f, hucreBoyu * cap, hucreBoyu * cap);
        return resim;
    }
}
