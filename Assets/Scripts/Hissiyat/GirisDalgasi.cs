using System.Collections.Generic;
using UnityEngine;

public class GirisDalgasi : MonoBehaviour
{
    private const float HucreArasi = 0.03f;
    private const float Sure = 0.3f;
    private const float SayiGecikmesi = 0.15f;
    private const float Tasma = 1.70158f;

    private readonly List<(Transform parca, float baslangic)> parcalar = new List<(Transform, float)>();
    private float gecen;
    private float bitis;

    public void Oynat(List<(RectTransform kutu, int sira)> hucreler, List<(RectTransform kutu, int sira)> sayilar)
    {
        parcalar.Clear();
        bitis = 0f;
        Ekle(hucreler, 0f);
        Ekle(sayilar, SayiGecikmesi);
        gecen = 0f;
        enabled = true;
        Uygula();
    }

    private void Ekle(List<(RectTransform kutu, int sira)> liste, float gecikme)
    {
        foreach (var (kutu, sira) in liste)
        {
            float baslangic = gecikme + sira * HucreArasi;
            parcalar.Add((kutu, baslangic));
            bitis = Mathf.Max(bitis, baslangic + Sure);
        }
    }

    private void Update()
    {
        gecen += Time.deltaTime;
        Uygula();
        if (gecen < bitis)
            return;

        foreach (var (parca, _) in parcalar)
        {
            if (parca != null)
                parca.localScale = Vector3.one;
        }
        parcalar.Clear();
        bitis = 0f;
        enabled = false;
    }

    private void Uygula()
    {
        foreach (var (parca, baslangic) in parcalar)
        {
            if (parca == null)
                continue;
            float t = Mathf.Clamp01((gecen - baslangic) / Sure);
            parca.localScale = Vector3.one * Egri(t);
        }
    }

    private static float Egri(float t)
    {
        if (t <= 0f)
            return 0f;
        float u = t - 1f;
        return 1f + (Tasma + 1f) * u * u * u + Tasma * u * u;
    }
}
