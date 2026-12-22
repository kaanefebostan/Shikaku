using UnityEngine;

public class Ziplama : MonoBehaviour
{
    private const float Sure = 0.26f;
    private const float Buyukluk = 1.35f;

    private float gecen = Sure;

    public void Basla()
    {
        gecen = 0f;
    }

    private void Update()
    {
        if (gecen >= Sure)
            return;

        gecen = Mathf.Min(gecen + Time.unscaledDeltaTime, Sure);
        float oran = 1f - (1f - gecen / Sure) * (1f - gecen / Sure);
        transform.localScale = Vector3.one * Mathf.Lerp(Buyukluk, 1f, oran);
    }
}
