using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButonHissi : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private const float BasiliOlcek = 0.9f;
    private const float InmeHizi = 30f;
    private const float YaySuresi = 0.45f;
    private const float YayGucu = 0.1f;
    private const float YaySonumu = 8f;
    private const float YayHizi = 30f;

    public static event Action Basildi;

    private Button buton;
    private bool basili;
    private float yayGecen = YaySuresi;

    private void Awake()
    {
        buton = GetComponent<Button>();
        buton.onClick.AddListener(() => Basildi?.Invoke());
    }

    public void OnPointerDown(PointerEventData veri)
    {
        if (buton.interactable)
            basili = true;
    }

    public void OnPointerUp(PointerEventData veri)
    {
        Birak();
    }

    public void OnPointerExit(PointerEventData veri)
    {
        Birak();
    }

    private void OnDisable()
    {
        basili = false;
        yayGecen = YaySuresi;
        transform.localScale = Vector3.one;
    }

    private void Birak()
    {
        if (!basili)
            return;

        basili = false;
        yayGecen = 0f;
    }

    private void Update()
    {
        if (basili)
        {
            float olcek = Mathf.Lerp(transform.localScale.x, BasiliOlcek, Time.unscaledDeltaTime * InmeHizi);
            transform.localScale = Vector3.one * olcek;
            return;
        }

        if (yayGecen >= YaySuresi)
            return;

        yayGecen += Time.unscaledDeltaTime;
        float yay = yayGecen >= YaySuresi
            ? 0f
            : YayGucu * Mathf.Exp(-yayGecen * YaySonumu) * Mathf.Cos(yayGecen * YayHizi);
        transform.localScale = Vector3.one * (1f + yay);
    }
}
