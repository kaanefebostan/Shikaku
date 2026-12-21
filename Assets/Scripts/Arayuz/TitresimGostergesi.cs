using TMPro;
using UnityEngine;

public class TitresimGostergesi : MonoBehaviour
{
    private const float SonmeSuresi = 0.45f;
    private const float OlcekArtisi = 0.5f;
    private const float EnKucukOlcek = 0.85f;
    private const float EnAzGorunurluk = 0.35f;
    private const int EnUstSira = 20;

    private CanvasGroup grup;
    private TextMeshProUGUI yazi;
    private float baslangicGorunurlugu;
    private float gecen;

    public static TitresimGostergesi Kur(Transform ust, Titresim titresim)
    {
        var zemin = ArayuzKurucu.Resim("TitresimGostergesi", ust, SekilUretici.Dolu(), Renkler.Seri);
        ArayuzKurucu.Ortala(zemin.rectTransform, -330f, 580f, 280f, 64f);

        var kanvas = zemin.gameObject.AddComponent<Canvas>();
        kanvas.overrideSorting = true;
        kanvas.sortingOrder = EnUstSira;

        var gosterge = zemin.gameObject.AddComponent<TitresimGostergesi>();
        gosterge.grup = zemin.gameObject.AddComponent<CanvasGroup>();
        gosterge.grup.alpha = 0f;
        gosterge.yazi = ArayuzKurucu.Yazi("Yazi", zemin.transform, "", 34f, Renkler.OynaYazisi);
        ArayuzKurucu.Doldur(gosterge.yazi.rectTransform);
        titresim.Titredi += gosterge.Goster;
        return gosterge;
    }

    private void Goster(TitresimTuru tur, float siddet)
    {
        yazi.text = Metin(tur);
        baslangicGorunurlugu = EnAzGorunurluk + (1f - EnAzGorunurluk) * siddet;
        transform.localScale = Vector3.one * (EnKucukOlcek + OlcekArtisi * siddet);
        gecen = 0f;
        grup.alpha = baslangicGorunurlugu;
    }

    private void Update()
    {
        if (grup.alpha <= 0f)
            return;

        gecen += Time.deltaTime;
        grup.alpha = baslangicGorunurlugu * Mathf.Clamp01(1f - gecen / SonmeSuresi);
    }

    private static string Metin(TitresimTuru tur)
    {
        switch (tur)
        {
            case TitresimTuru.Tik: return "tık";
            case TitresimTuru.Eslesme: return "tık!";
            case TitresimTuru.Dogru: return "titreşim";
            case TitresimTuru.Yanlis: return "bzz bzz";
            default: return "titreşim serisi";
        }
    }
}
