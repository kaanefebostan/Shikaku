using System;
using UnityEngine;
using UnityEngine.UI;

public class AcmaAnahtari
{
    private const float En = 150f;
    private const float Boy = 84f;
    private const float TopBoyu = 64f;
    private const float TopKaymasi = (En - Boy) / 2f;
    private const float KoseKucultme = 0.5f;

    private readonly Image zemin;
    private readonly RectTransform top;

    public bool Acik { get; private set; }

    public event Action<bool> Degisti;

    public AcmaAnahtari(string ad, Transform ust, float x, float y)
    {
        Button buton = ArayuzKurucu.Buton(ad, ust, Renkler.BosKare);
        zemin = buton.GetComponent<Image>();
        zemin.pixelsPerUnitMultiplier = KoseKucultme;
        ArayuzKurucu.Ortala(zemin.rectTransform, x, y, En, Boy);

        var topResmi = ArayuzKurucu.Resim("Top", buton.transform, SekilUretici.Daire(), Color.white);
        topResmi.type = Image.Type.Simple;
        top = topResmi.rectTransform;
        ArayuzKurucu.Ortala(top, 0f, 0f, TopBoyu, TopBoyu);

        buton.onClick.AddListener(() =>
        {
            Ayarla(!Acik);
            Degisti?.Invoke(Acik);
        });
    }

    public void Ayarla(bool acik)
    {
        Acik = acik;
        zemin.color = acik ? Renkler.Dogru : Renkler.BosKare;
        top.anchoredPosition = new Vector2(acik ? TopKaymasi : -TopKaymasi, 0f);
    }
}
