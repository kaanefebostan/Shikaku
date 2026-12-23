using UnityEngine;
using UnityEngine.UI;

public class DokunmaHalkasi : MonoBehaviour
{
    private const float Sure = 0.5f;
    private const float BasBuyukluk = 0.25f;
    private const float SonBuyukluk = 1f;
    private const float BasSaydamlik = 0.9f;

    private Image resim;
    private float gecen;

    public static void Olustur(RectTransform ust, Vector2 konum, float boyut)
    {
        var resim = ArayuzKurucu.Resim("DokunmaHalkasi", ust, SekilUretici.Halka(), Color.white);
        resim.type = Image.Type.Simple;
        RectTransform kutu = resim.rectTransform;
        kutu.anchorMin = new Vector2(0f, 1f);
        kutu.anchorMax = new Vector2(0f, 1f);
        kutu.pivot = new Vector2(0.5f, 0.5f);
        kutu.anchoredPosition = konum;
        kutu.sizeDelta = new Vector2(boyut, boyut);
        kutu.SetAsFirstSibling();
        resim.gameObject.AddComponent<DokunmaHalkasi>().resim = resim;
    }

    private void Update()
    {
        gecen += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(gecen / Sure);
        float yavaslayan = 1f - (1f - t) * (1f - t);
        transform.localScale = Vector3.one * Mathf.Lerp(BasBuyukluk, SonBuyukluk, yavaslayan);
        resim.color = new Color(1f, 1f, 1f, BasSaydamlik * (1f - t));
        if (t >= 1f)
            Destroy(gameObject);
    }
}
