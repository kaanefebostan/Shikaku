using UnityEngine;

public class Sallanma : MonoBehaviour
{
    private const float KalanOran = 0.86f;
    private const float KareHizi = 60f;
    private const float EnKucukSiddet = 0.5f;

    private readonly System.Random rastgele = new System.Random();
    private RectTransform kutu;
    private Vector2 merkez;
    private float siddet;

    private void Awake()
    {
        kutu = (RectTransform)transform;
        merkez = kutu.anchoredPosition;
        enabled = false;
    }

    public void Salla(float yeniSiddet)
    {
        siddet = yeniSiddet;
        enabled = true;
    }

    private void Update()
    {
        siddet *= Mathf.Pow(KalanOran, Time.deltaTime * KareHizi);
        if (siddet < EnKucukSiddet)
        {
            kutu.anchoredPosition = merkez;
            enabled = false;
            return;
        }
        kutu.anchoredPosition = merkez + new Vector2(Sapma(), Sapma());
    }

    private float Sapma()
    {
        return ((float)rastgele.NextDouble() - 0.5f) * siddet;
    }
}
