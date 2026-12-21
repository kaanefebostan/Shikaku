using UnityEngine;
using UnityEngine.UI;

public class AcilmaEfekti : MonoBehaviour
{
    private const float Sure = 0.8f;
    private const float ZiplamaGucu = 0.6f;
    private const float Sonumleme = 6f;
    private const float Hiz = 20f;
    private const float ParlamaSuresi = 0.5f;
    private const float ParlamaSaydamligi = 0.5f;

    private Image parlama;
    private float parlamaBoyu;
    private float gecen = Sure;

    public void Kur(Image parlama, float parlamaBoyu)
    {
        this.parlama = parlama;
        this.parlamaBoyu = parlamaBoyu;
        parlama.enabled = false;
    }

    public void Basla()
    {
        gecen = 0f;
        parlama.enabled = true;
        Uygula();
    }

    private void Update()
    {
        if (gecen >= Sure)
            return;

        gecen += Time.deltaTime;
        Uygula();
    }

    private void Uygula()
    {
        bool bitti = gecen >= Sure;
        float olcek = bitti ? 1f : 1f + ZiplamaGucu * Mathf.Exp(-gecen * Sonumleme) * Mathf.Cos(gecen * Hiz);
        transform.localScale = Vector3.one * olcek;

        float oran = Mathf.Clamp01(gecen / ParlamaSuresi);
        parlama.enabled = oran < 1f;
        Color renk = Renkler.Gizli;
        renk.a = ParlamaSaydamligi * (1f - oran);
        parlama.color = renk;
        float boy = parlamaBoyu * (1f + oran) / olcek;
        parlama.rectTransform.sizeDelta = new Vector2(boy, boy);
    }
}
