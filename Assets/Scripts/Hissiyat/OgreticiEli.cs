using UnityEngine;
using UnityEngine.UI;

public class OgreticiEli : MonoBehaviour
{
    private const float ElBoyu = 190f;
    private const float KutuBoslugu = 8f;
    private const float IlkBekleme = 0.9f;
    private const float Belirme = 0.3f;
    private const float Basma = 0.15f;
    private const float Kayma = 0.9f;
    private const float Tutma = 0.35f;
    private const float Kaybolma = 0.35f;
    private const float Ara = 0.5f;
    private const float BasiliBuyukluk = 0.86f;
    private const float KutuSaydamligi = 0.8f;

    private IzgaraOlcusu olcu;
    private RectTransform el;
    private CanvasGroup elGrubu;
    private RectTransform kutu;
    private CanvasGroup kutuGrubu;
    private Vector2 basKonum;
    private Vector2 sonKonum;
    private Vector2 basKutuKonum;
    private Vector2 sonKutuKonum;
    private Vector2 basKutuOlcu;
    private Vector2 sonKutuOlcu;
    private float zaman;

    public static OgreticiEli Kur(RectTransform tahta, IzgaraOlcusu olcu)
    {
        RectTransform katman = ArayuzKurucu.Kutu("Ogretici", tahta);
        ArayuzKurucu.Doldur(katman);
        ArayuzKurucu.AltTuval(katman);
        var ogretici = katman.gameObject.AddComponent<OgreticiEli>();
        ogretici.olcu = olcu;
        ogretici.Olustur(katman);
        ogretici.gameObject.SetActive(false);
        return ogretici;
    }

    public void Goster(Dikdortgen hedef)
    {
        var bas = new Dikdortgen(hedef.X, hedef.Y, 1, 1);
        var son = new Dikdortgen(hedef.X + hedef.En - 1, hedef.Y + hedef.Boy - 1, 1, 1);
        basKonum = olcu.Konum(bas);
        sonKonum = olcu.Konum(son);
        basKutuKonum = olcu.Konum(bas);
        sonKutuKonum = olcu.Konum(hedef);
        basKutuOlcu = olcu.Olcu(bas, KutuBoslugu);
        sonKutuOlcu = olcu.Olcu(hedef, KutuBoslugu);
        zaman = -IlkBekleme;
        gameObject.SetActive(true);
        Uygula();
    }

    public void Gizle()
    {
        gameObject.SetActive(false);
    }

    private void Olustur(RectTransform katman)
    {
        var kutuResmi = ArayuzKurucu.Resim("OrnekSecim", katman, SekilUretici.Cerceve(), Renkler.Saydam(Renkler.Secim, KutuSaydamligi));
        kutu = kutuResmi.rectTransform;
        SolUsteBagla(kutu, new Vector2(0.5f, 0.5f));
        kutuGrubu = kutu.gameObject.AddComponent<CanvasGroup>();
        kutuGrubu.blocksRaycasts = false;

        var elResmi = ArayuzKurucu.Resim("El", katman, ElIkonu.Al(), Color.white);
        elResmi.type = Image.Type.Simple;
        el = elResmi.rectTransform;
        SolUsteBagla(el, ElIkonu.UcNoktasi);
        el.sizeDelta = new Vector2(ElBoyu, ElBoyu);
        var golge = elResmi.gameObject.AddComponent<Outline>();
        golge.effectColor = Renkler.ArkaPlan;
        golge.effectDistance = new Vector2(4f, -4f);
        elGrubu = el.gameObject.AddComponent<CanvasGroup>();
        elGrubu.blocksRaycasts = false;
    }

    private static void SolUsteBagla(RectTransform kutu, Vector2 pivot)
    {
        kutu.anchorMin = new Vector2(0f, 1f);
        kutu.anchorMax = new Vector2(0f, 1f);
        kutu.pivot = pivot;
    }

    private void Update()
    {
        zaman += Time.unscaledDeltaTime;
        if (zaman > Belirme + Basma + Kayma + Tutma + Kaybolma + Ara)
            zaman = 0f;
        Uygula();
    }

    private void Uygula()
    {
        float t = Mathf.Max(zaman, 0f);
        float belirme = zaman < 0f ? 0f : Mathf.Clamp01(t / Belirme);
        float basma = Mathf.Clamp01((t - Belirme) / Basma);
        float kayma = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - Belirme - Basma) / Kayma));
        float birakma = Mathf.Clamp01((t - Belirme - Basma - Kayma - Tutma) / Kaybolma);

        el.anchoredPosition = Vector2.Lerp(basKonum, sonKonum, kayma);
        el.localScale = Vector3.one * Mathf.Lerp(1f, BasiliBuyukluk, basma - birakma);
        elGrubu.alpha = belirme * (1f - birakma);

        kutu.anchoredPosition = Vector2.Lerp(basKutuKonum, sonKutuKonum, kayma);
        kutu.sizeDelta = Vector2.Lerp(basKutuOlcu, sonKutuOlcu, kayma);
        kutuGrubu.alpha = basma * (1f - birakma);
    }
}
