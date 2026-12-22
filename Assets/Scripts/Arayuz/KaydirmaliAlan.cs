using UnityEngine;
using UnityEngine.UI;

public class KaydirmaliAlan
{
    public readonly RectTransform Icerik;
    private readonly ScrollRect kaydirma;
    private readonly float gorunumBoyu;

    public KaydirmaliAlan(Transform ust, float y, float en, float boy)
    {
        gorunumBoyu = boy;
        var gorunum = ArayuzKurucu.Resim("Gorunum", ust, null, Color.clear);
        gorunum.raycastTarget = true;
        ArayuzKurucu.Ortala(gorunum.rectTransform, 0f, y, en, boy);
        gorunum.gameObject.AddComponent<RectMask2D>();

        Icerik = ArayuzKurucu.Kutu("Icerik", gorunum.transform);
        Icerik.anchorMin = new Vector2(0f, 1f);
        Icerik.anchorMax = new Vector2(1f, 1f);
        Icerik.pivot = new Vector2(0.5f, 1f);
        Icerik.anchoredPosition = Vector2.zero;

        kaydirma = gorunum.gameObject.AddComponent<ScrollRect>();
        kaydirma.viewport = gorunum.rectTransform;
        kaydirma.content = Icerik;
        kaydirma.horizontal = false;
        kaydirma.movementType = ScrollRect.MovementType.Elastic;
    }

    public void Temizle(float yeniBoy)
    {
        foreach (Transform eski in Icerik)
            Object.Destroy(eski.gameObject);
        Icerik.sizeDelta = new Vector2(0f, yeniBoy);
    }

    public void Odakla(float y)
    {
        float fazlalik = Icerik.sizeDelta.y - gorunumBoyu;
        Icerik.anchoredPosition = new Vector2(0f, Mathf.Clamp(y - gorunumBoyu / 2f, 0f, Mathf.Max(0f, fazlalik)));
        kaydirma.velocity = Vector2.zero;
    }
}
