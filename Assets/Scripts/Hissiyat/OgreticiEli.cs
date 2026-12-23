using UnityEngine;
using UnityEngine.UI;

public class OgreticiEli : MonoBehaviour
{
    private const float ElBoyu = 300f;
    private const float Egim = 18f;
    private const float KutuBoslugu = 8f;
    private const float KutuSaydamligi = 0.85f;
    private const float HalkaBoyu = 170f;
    private const float Havada = 70f;
    private const float BasiliEn = 1.08f;
    private const float BasiliBoy = 0.86f;

    private const float IlkBekleme = 0.9f;
    private const float Giris = 0.35f;
    private const float Inis = 0.22f;
    private const float Basma = 0.12f;
    private const float Kayma = 0.95f;
    private const float Tutma = 0.25f;
    private const float Birakma = 0.12f;
    private const float Cikis = 0.3f;
    private const float Ara = 0.45f;

    private IzgaraOlcusu olcu;
    private RectTransform katman;
    private RectTransform el;
    private CanvasGroup elGrubu;
    private RectTransform kutu;
    private CanvasGroup kutuGrubu;
    private Vector2 basKonum;
    private Vector2 sonKonum;
    private Vector2 basKutuOlcu;
    private Vector2 sonKutuOlcu;
    private Vector2 sonKutuKonum;
    private float zaman;
    private float oncekiZaman;

    private static float Dongu => Giris + Inis + Basma + Kayma + Tutma + Birakma + Cikis + Ara;

    public static OgreticiEli Kur(RectTransform tahta, IzgaraOlcusu olcu)
    {
        RectTransform katman = ArayuzKurucu.Kutu("Ogretici", tahta);
        ArayuzKurucu.Doldur(katman);
        ArayuzKurucu.AltTuval(katman);
        var ogretici = katman.gameObject.AddComponent<OgreticiEli>();
        ogretici.olcu = olcu;
        ogretici.katman = katman;
        ogretici.Olustur();
        ogretici.gameObject.SetActive(false);
        return ogretici;
    }

    public void Goster(Dikdortgen hedef)
    {
        var bas = new Dikdortgen(hedef.X, hedef.Y, 1, 1);
        var son = new Dikdortgen(hedef.X + hedef.En - 1, hedef.Y + hedef.Boy - 1, 1, 1);
        basKonum = olcu.Konum(bas);
        sonKonum = olcu.Konum(son);
        sonKutuKonum = olcu.Konum(hedef);
        basKutuOlcu = olcu.Olcu(bas, KutuBoslugu);
        sonKutuOlcu = olcu.Olcu(hedef, KutuBoslugu);
        zaman = -IlkBekleme;
        oncekiZaman = zaman;
        gameObject.SetActive(true);
        Uygula();
    }

    public void Gizle()
    {
        gameObject.SetActive(false);
    }

    private void Olustur()
    {
        var kutuResmi = ArayuzKurucu.Resim("OrnekSecim", katman, SekilUretici.Cerceve(),
            Renkler.Saydam(Renkler.Secim, KutuSaydamligi));
        kutu = kutuResmi.rectTransform;
        SolUsteBagla(kutu, new Vector2(0.5f, 0.5f));
        kutuGrubu = kutu.gameObject.AddComponent<CanvasGroup>();
        kutuGrubu.blocksRaycasts = false;

        var elResmi = ArayuzKurucu.Resim("El", katman, ElIkonu.Al(), Color.white);
        elResmi.type = Image.Type.Simple;
        el = elResmi.rectTransform;
        SolUsteBagla(el, ElIkonu.UcNoktasi);
        el.sizeDelta = new Vector2(ElBoyu, ElBoyu);
        el.localEulerAngles = new Vector3(0f, 0f, Egim);
        elGrubu = el.gameObject.AddComponent<CanvasGroup>();
        elGrubu.blocksRaycasts = false;
    }

    private static void SolUsteBagla(RectTransform hedef, Vector2 pivot)
    {
        hedef.anchorMin = new Vector2(0f, 1f);
        hedef.anchorMax = new Vector2(0f, 1f);
        hedef.pivot = pivot;
    }

    private void Update()
    {
        oncekiZaman = zaman;
        zaman += Time.unscaledDeltaTime;
        if (zaman > Dongu)
        {
            zaman -= Dongu;
            oncekiZaman = zaman;
        }
        HalkalariKontrolEt();
        Uygula();
    }

    private void HalkalariKontrolEt()
    {
        float basmaAni = Giris + Inis;
        float birakmaAni = Giris + Inis + Basma + Kayma + Tutma;
        if (oncekiZaman < basmaAni && zaman >= basmaAni)
            DokunmaHalkasi.Olustur(katman, basKonum, HalkaBoyu);
        if (oncekiZaman < birakmaAni && zaman >= birakmaAni)
            DokunmaHalkasi.Olustur(katman, sonKonum, HalkaBoyu);
    }

    private void Uygula()
    {
        float t = zaman;
        float giris = Asama(ref t, Giris);
        float inis = Asama(ref t, Inis);
        float basma = Asama(ref t, Basma);
        float kayma = Asama(ref t, Kayma);
        Asama(ref t, Tutma);
        float birakma = Asama(ref t, Birakma);
        float cikis = Asama(ref t, Cikis);

        float tasma = zaman < 0f ? 0f : GeriTasma(giris);
        float kaymaYumusak = Mathf.SmoothStep(0f, 1f, kayma);
        float yukseklik = Havada * (1f - YumusakInis(inis)) + Havada * cikis * cikis;
        Vector2 konum = Vector2.Lerp(basKonum, sonKonum, kaymaYumusak);
        el.anchoredPosition = konum + new Vector2(0f, yukseklik);

        float ezilme = basma - birakma;
        float en = Mathf.Lerp(1f, BasiliEn, ezilme) * tasma;
        float boy = Mathf.Lerp(1f, BasiliBoy, ezilme) * tasma;
        el.localScale = new Vector3(en, boy, 1f);
        elGrubu.alpha = (zaman < 0f ? 0f : Mathf.Clamp01(giris * 3f)) * (1f - cikis);

        kutu.anchoredPosition = Vector2.Lerp(basKonum, sonKutuKonum, kaymaYumusak);
        kutu.sizeDelta = Vector2.Lerp(basKutuOlcu, sonKutuOlcu, kaymaYumusak);
        kutuGrubu.alpha = basma * (1f - cikis);
    }

    private static float Asama(ref float kalan, float sure)
    {
        float oran = Mathf.Clamp01(kalan / sure);
        kalan -= sure;
        return oran;
    }

    private static float GeriTasma(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float u = t - 1f;
        return 1f + c3 * u * u * u + c1 * u * u;
    }

    private static float YumusakInis(float t)
    {
        return 1f - (1f - t) * (1f - t);
    }
}
