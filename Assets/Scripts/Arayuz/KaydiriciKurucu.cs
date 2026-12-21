using UnityEngine;
using UnityEngine.UI;

public static class KaydiriciKurucu
{
    private const float RayKalinligi = 18f;
    private const float TutamacBoyu = 64f;

    public static Slider Kur(string ad, Transform ust, float enAz, float enCok)
    {
        RectTransform kok = ArayuzKurucu.Kutu(ad, ust);

        var ray = ArayuzKurucu.Resim("Ray", kok, SekilUretici.Dolu(), Renkler.BosKare);
        Yatay(ray.rectTransform);

        RectTransform dolguAlani = ArayuzKurucu.Kutu("DolguAlani", kok);
        Yatay(dolguAlani);
        var dolgu = ArayuzKurucu.Resim("Dolgu", dolguAlani, SekilUretici.Dolu(), Renkler.Dogru);
        ArayuzKurucu.Doldur(dolgu.rectTransform);

        RectTransform tutamacAlani = ArayuzKurucu.Kutu("TutamacAlani", kok);
        ArayuzKurucu.Doldur(tutamacAlani);
        tutamacAlani.offsetMin = new Vector2(TutamacBoyu / 2f, 0f);
        tutamacAlani.offsetMax = new Vector2(-TutamacBoyu / 2f, 0f);
        var tutamac = ArayuzKurucu.Resim("Tutamac", tutamacAlani, SekilUretici.Daire(), Color.white);
        tutamac.type = Image.Type.Simple;
        tutamac.raycastTarget = true;
        tutamac.rectTransform.sizeDelta = new Vector2(TutamacBoyu, 0f);

        ray.raycastTarget = true;
        var kaydirici = kok.gameObject.AddComponent<Slider>();
        kaydirici.fillRect = dolgu.rectTransform;
        kaydirici.handleRect = tutamac.rectTransform;
        kaydirici.targetGraphic = tutamac;
        kaydirici.direction = Slider.Direction.LeftToRight;
        kaydirici.minValue = enAz;
        kaydirici.maxValue = enCok;
        kaydirici.wholeNumbers = true;
        return kaydirici;
    }

    private static void Yatay(RectTransform kutu)
    {
        kutu.anchorMin = new Vector2(0f, 0.5f);
        kutu.anchorMax = new Vector2(1f, 0.5f);
        kutu.sizeDelta = new Vector2(0f, RayKalinligi);
        kutu.anchoredPosition = Vector2.zero;
    }
}
