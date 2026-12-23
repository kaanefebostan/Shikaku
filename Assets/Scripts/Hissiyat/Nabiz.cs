using UnityEngine;

public class Nabiz : MonoBehaviour
{
    private const float Hiz = 5f;
    private const float EnAz = 0.35f;
    private const float Sure = 6f;

    private CanvasGroup grup;
    private float gecen;

    private void Awake()
    {
        grup = gameObject.AddComponent<CanvasGroup>();
        grup.blocksRaycasts = false;
        grup.interactable = false;
    }

    private void Update()
    {
        gecen += Time.unscaledDeltaTime;
        float dalga = 0.5f + 0.5f * Mathf.Cos(gecen * Hiz);
        grup.alpha = Mathf.Lerp(EnAz, 1f, dalga);
        if (gecen < Sure)
            return;

        enabled = false;
        Kaybolma.Baslat(gameObject);
    }
}
