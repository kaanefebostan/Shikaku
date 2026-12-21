using UnityEngine;

public class Esneme : MonoBehaviour
{
    private const float Sure = 0.6f;
    private const float Guc = 0.14f;
    private const float Sonumleme = 7f;
    private const float Hiz = 28f;

    private float gecen;

    public void Basla()
    {
        gecen = 0f;
        enabled = true;
        Uygula();
    }

    private void Update()
    {
        gecen += Time.deltaTime;
        if (gecen >= Sure)
        {
            transform.localScale = Vector3.one;
            enabled = false;
            return;
        }
        Uygula();
    }

    private void Uygula()
    {
        float fark = Guc * Mathf.Exp(-gecen * Sonumleme) * Mathf.Cos(gecen * Hiz);
        transform.localScale = new Vector3(1f + fark, 1f - fark, 1f);
    }
}
