using UnityEngine;

public class YuzenYazi : MonoBehaviour
{
    private const float Sure = 0.9f;
    private const float YukselmeHizi = 150f;

    private RectTransform kutu;
    private CanvasGroup grup;
    private float gecen;

    private void Awake()
    {
        kutu = (RectTransform)transform;
        grup = gameObject.AddComponent<CanvasGroup>();
        grup.blocksRaycasts = false;
    }

    private void Update()
    {
        gecen += Time.deltaTime;
        if (gecen >= Sure)
        {
            Destroy(gameObject);
            return;
        }
        kutu.anchoredPosition += Vector2.up * (YukselmeHizi * Time.deltaTime);
        grup.alpha = 1f - gecen / Sure;
    }
}
