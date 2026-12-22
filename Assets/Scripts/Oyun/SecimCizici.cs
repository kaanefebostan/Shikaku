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

        Gizle();
    }

    public void Goster(Dikdortgen secim)
    {
        katman.gameObject.SetActive(true);

        Color renk = bulmaca.DogruMu(secim) ? Renkler.Dogru : Renkler.Secim;
        zemin.color = Renkler.Saydam(renk, 0.22f);
        kenar.color = renk;
        olcu.Yerlestir(zemin.rectTransform, secim, Bosluk);
        olcu.Yerlestir(kenar.rectTransform, secim, Bosluk);

        EtiketiYerlestir(secim);
        EtiketiYaz(secim);
    }

    public void Gizle()
    {
        katman.gameObject.SetActive(false);
    }

    private void EtiketiYerlestir(Dikdortgen secim)
    {
        float x = (secim.X + secim.En / 2f) * olcu.HucreBoyu;
        float y = secim.Y * olcu.HucreBoyu - EtiketBoyu / 2f;

        etiket.anchorMin = new Vector2(0f, 1f);
        etiket.anchorMax = new Vector2(0f, 1f);
        etiket.sizeDelta = new Vector2(EtiketEni, EtiketBoyu);
        etiket.anchoredPosition = new Vector2(
            Mathf.Clamp(x, EtiketEni / 2f, olcu.TahtaBoyu - EtiketEni / 2f),
            -y);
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
