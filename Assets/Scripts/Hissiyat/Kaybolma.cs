using UnityEngine;

public class Kaybolma : MonoBehaviour
{
    private const float Sure = 0.16f;
    private const float SonBuyukluk = 0.82f;

    private CanvasGroup grup;
    private float gecen;

    public static void Baslat(GameObject hedef)
    {
        hedef.AddComponent<Kaybolma>();
    }

    private void Awake()
    {
        grup = gameObject.AddComponent<CanvasGroup>();
        grup.blocksRaycasts = false;
    }

    private void Update()
    {
        gecen += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(gecen / Sure);
        grup.alpha = 1f - t;
        transform.localScale = Vector3.one * Mathf.Lerp(1f, SonBuyukluk, t * t);
        if (t >= 1f)
            Destroy(gameObject);
    }
}
