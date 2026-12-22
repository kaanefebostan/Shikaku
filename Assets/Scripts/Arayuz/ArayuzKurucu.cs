using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class ArayuzKurucu
{
    public static Canvas Tuval(string ad)
    {
        var obje = new GameObject(ad, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var tuval = obje.GetComponent<Canvas>();
        tuval.renderMode = RenderMode.ScreenSpaceOverlay;

        var olcek = obje.GetComponent<CanvasScaler>();
        olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        olcek.referenceResolution = new Vector2(1080f, 1920f);
        olcek.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        return tuval;
    }

    public static RectTransform Kutu(string ad, Transform ust)
    {
        var obje = new GameObject(ad, typeof(RectTransform));
        var kutu = (RectTransform)obje.transform;
        kutu.SetParent(ust, false);
        return kutu;
    }

    public static Image Resim(string ad, Transform ust, Sprite sekil, Color renk)
    {
        var resim = Kutu(ad, ust).gameObject.AddComponent<Image>();
        resim.sprite = sekil;
        resim.type = Image.Type.Sliced;
        resim.color = renk;
        resim.raycastTarget = false;
        return resim;
    }

    public static void OlaySistemi()
    {
        if (EventSystem.current == null)
            new GameObject("OlaySistemi", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    public static Button Buton(string ad, Transform ust, Color renk)
    {
        Image zemin = Resim(ad, ust, SekilUretici.Dolu(), renk);
        zemin.raycastTarget = true;
        var buton = zemin.gameObject.AddComponent<Button>();
        ColorBlock renkler = buton.colors;
        renkler.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        renkler.fadeDuration = 0.05f;
        buton.colors = renkler;
        zemin.gameObject.AddComponent<ButonHissi>();
        return buton;
    }

    public static TextMeshProUGUI Yazi(string ad, Transform ust, string metin, float boyut, Color renk)
    {
        var yazi = Kutu(ad, ust).gameObject.AddComponent<TextMeshProUGUI>();
        yazi.text = metin;
        yazi.fontSize = boyut;
        yazi.color = renk;
        yazi.alignment = TextAlignmentOptions.Center;
        yazi.raycastTarget = false;
        return yazi;
    }

    public static void AltTuval(Component kutu)
    {
        kutu.gameObject.AddComponent<Canvas>();
    }

    public static void Doldur(RectTransform kutu)
    {
        kutu.anchorMin = Vector2.zero;
        kutu.anchorMax = Vector2.one;
        kutu.offsetMin = Vector2.zero;
        kutu.offsetMax = Vector2.zero;
    }

    public static void Ortala(RectTransform kutu, float x, float y, float en, float boy)
    {
        kutu.anchoredPosition = new Vector2(x, y);
        kutu.sizeDelta = new Vector2(en, boy);
    }
}
