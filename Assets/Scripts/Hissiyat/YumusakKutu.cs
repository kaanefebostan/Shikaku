using UnityEngine;

public class YumusakKutu : MonoBehaviour
{
    private const float Hiz = 38f;
    private const float Yeterli = 0.2f;

    private RectTransform kutu;
    private Vector2 hedefKonum;
    private Vector2 hedefBoyut;

    public void Git(Vector2 konum, Vector2 boyut, bool anlik)
    {
        if (kutu == null)
            kutu = (RectTransform)transform;

        hedefKonum = konum;
        hedefBoyut = boyut;
        if (anlik)
        {
            kutu.anchoredPosition = konum;
            kutu.sizeDelta = boyut;
        }
        enabled = !anlik;
    }

    private void Update()
    {
        float t = 1f - Mathf.Exp(-Hiz * Time.unscaledDeltaTime);
        kutu.anchoredPosition = Vector2.Lerp(kutu.anchoredPosition, hedefKonum, t);
        kutu.sizeDelta = Vector2.Lerp(kutu.sizeDelta, hedefBoyut, t);

        bool vardi = (kutu.anchoredPosition - hedefKonum).sqrMagnitude < Yeterli * Yeterli
            && (kutu.sizeDelta - hedefBoyut).sqrMagnitude < Yeterli * Yeterli;
        if (!vardi)
            return;

        kutu.anchoredPosition = hedefKonum;
        kutu.sizeDelta = hedefBoyut;
        enabled = false;
    }
}
