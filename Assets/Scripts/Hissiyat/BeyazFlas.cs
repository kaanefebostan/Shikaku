using UnityEngine;
using UnityEngine.UI;

public class BeyazFlas : MonoBehaviour
{
    private const float Sure = 0.35f;
    private const float Parlaklik = 0.55f;

    private Image gorsel;
    private float gecen;

    public void Kur(Image yeniGorsel)
    {
        gorsel = yeniGorsel;
        gorsel.enabled = false;
        enabled = false;
    }

    public void Basla()
    {
        gecen = 0f;
        gorsel.enabled = true;
        enabled = true;
        Uygula();
    }

    private void Update()
    {
        gecen += Time.deltaTime;
        if (gecen >= Sure)
        {
            gorsel.enabled = false;
            enabled = false;
            return;
        }
        Uygula();
    }

    private void Uygula()
    {
        gorsel.color = Renkler.Saydam(Color.white, Parlaklik * (1f - gecen / Sure));
    }
}
