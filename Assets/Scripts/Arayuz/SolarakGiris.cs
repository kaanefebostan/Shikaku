using UnityEngine;

public class SolarakGiris : MonoBehaviour
{
    private const float Sure = 0.2f;

    private CanvasGroup grup;
    private float gecen;

    public static void Ekle(GameObject tuval)
    {
        tuval.AddComponent<SolarakGiris>();
    }

    private void Awake()
    {
        grup = gameObject.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        gecen = 0f;
        grup.alpha = 0f;
    }

    private void Update()
    {
        if (gecen >= Sure)
            return;

        gecen += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(gecen / Sure);
        grup.alpha = 1f - (1f - t) * (1f - t);
    }
}
