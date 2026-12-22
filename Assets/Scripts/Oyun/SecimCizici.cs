using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SecimCizici
{
    private const float Bosluk = 5f;
    private const float EtiketEni = 220f;
    private const float EtiketBoyu = 68f;

    private readonly RectTransform katman;
    private readonly IzgaraOlcusu olcu;
    private readonly Bulmaca bulmaca;
    private readonly Image zemin;
    private readonly Image kenar;
    private readonly RectTransform etiket;
    private readonly TextMeshProUGUI etiketYazisi;
    private readonly YumusakKutu zeminKutu;
    private readonly YumusakKutu kenarKutu;
    private readonly YumusakKutu etiketKutu;

    public SecimCizici(RectTransform tahta, IzgaraOlcusu olcu, Bulmaca bulmaca)
    {
        this.olcu = olcu;
        this.bulmaca = bulmaca;

        katman = ArayuzKurucu.Kutu("Secim", tahta);
        ArayuzKurucu.Doldur(katman);
        ArayuzKurucu.AltTuval(katman);

        zemin = ArayuzKurucu.Resim("Zemin", katman, SekilUretici.Dolu(), Color.white);
        kenar = ArayuzKurucu.Resim("Kenar", katman, SekilUretici.Cerceve(), Color.white);

        etiket = ArayuzKurucu.Resim("Etiket", katman, SekilUretici.Dolu(), Renkler.EtiketZemini).rectTransform;
        etiketYazisi = ArayuzKurucu.Yazi("Yazi", etiket, "", 42f, Color.white);
        ArayuzKurucu.Doldur(etiketYazisi.rectTransform);

        var ilkAlan = new Dikdortgen(0, 0, 1, 1);
        olcu.Yerlestir(zemin.rectTransform, ilkAlan, Bosluk);
        olcu.Yerlestir(kenar.rectTransform, ilkAlan, Bosluk);
        etiket.anchorMin = new Vector2(0f, 1f);
        etiket.anchorMax = new Vector2(0f, 1f);
        zeminKutu = zemin.gameObject.AddComponent<YumusakKutu>();
        kenarKutu = kenar.gameObject.AddComponent<YumusakKutu>();
        etiketKutu = etiket.gameObject.AddComponent<YumusakKutu>();

        Gizle();
    }

    public void Goster(Dikdortgen secim)
    {
        bool ilk = !katman.gameObject.activeSelf;
        katman.gameObject.SetActive(true);

        Color renk = bulmaca.DogruMu(secim) ? Renkler.Dogru : Renkler.Secim;
        zemin.color = Renkler.Saydam(renk, 0.22f);
        kenar.color = renk;
        zeminKutu.Git(olcu.Konum(secim), olcu.Olcu(secim, Bosluk), ilk);
        kenarKutu.Git(olcu.Konum(secim), olcu.Olcu(secim, Bosluk), ilk);

        EtiketiYerlestir(secim, ilk);
        EtiketiYaz(secim);
    }

    public void Gizle()
    {
        katman.gameObject.SetActive(false);
    }

    private void EtiketiYerlestir(Dikdortgen secim, bool ilk)
    {
        float x = (secim.X + secim.En / 2f) * olcu.HucreBoyu;
        float y = secim.Y * olcu.HucreBoyu - EtiketBoyu / 2f;

        var konum = new Vector2(Mathf.Clamp(x, EtiketEni / 2f, olcu.TahtaBoyu - EtiketEni / 2f), -y);
        etiketKutu.Git(konum, new Vector2(EtiketEni, EtiketBoyu), ilk);
    }

    private void EtiketiYaz(Dikdortgen secim)
    {
        List<Ipucu> icindekiler = bulmaca.Icindekiler(secim);

        if (icindekiler.Count == 0)
        {
            etiketYazisi.text = secim.Alan.ToString();
            etiketYazisi.color = Color.white;
            return;
        }

        if (icindekiler.Count > 1)
        {
            etiketYazisi.text = "çok sayı";
            etiketYazisi.color = Renkler.Hata;
            return;
        }

        Ipucu ipucu = icindekiler[0];
        if (ipucu.Kare && !secim.KareMi && secim.Alan >= ipucu.Sayi)
        {
            etiketYazisi.text = "kare olmalı";
            etiketYazisi.color = Renkler.Hata;
            return;
        }

        int hedef = ipucu.Sayi;
        etiketYazisi.text = secim.Alan + " / " + hedef;
        etiketYazisi.color = secim.Alan == hedef ? Renkler.Dogru
            : secim.Alan > hedef ? Renkler.Hata
            : Color.white;
    }
}
