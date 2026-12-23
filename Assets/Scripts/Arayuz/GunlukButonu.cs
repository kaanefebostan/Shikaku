using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GunlukButonu
{
    private const float En = 800f;
    private const float Boy = 150f;

    private readonly TextMeshProUGUI durum;

    public GunlukButonu(Transform ust, float y, Action basildi)
    {
        Button buton = ArayuzKurucu.Buton("GunlukButonu", ust, Renkler.Panel);
        ArayuzKurucu.Ortala((RectTransform)buton.transform, 0f, y, En, Boy);
        buton.onClick.AddListener(() => basildi());

        var baslik = ArayuzKurucu.Yazi("Yazi", buton.transform, "Günlük bulmaca", 56f, Renkler.Yazi);
        ArayuzKurucu.Ortala(baslik.rectTransform, 0f, 22f, En, 70f);

        durum = ArayuzKurucu.Yazi("Durum", buton.transform, "", 34f, Renkler.SolukYazi);
        ArayuzKurucu.Ortala(durum.rectTransform, 0f, -36f, En, 50f);
    }

    public void Yenile(DateTime simdi)
    {
        int bugun = GunlukBulmaca.Gun(simdi);
        int seri = GunlukKaydi.Seri(bugun);
        bool cozuldu = GunlukKaydi.CozulduMu(bugun);

        if (cozuldu)
            durum.text = "Bugün çözüldü  ·  " + seri + " günlük seri";
        else if (seri > 0)
            durum.text = seri + " günlük seri, bugün de çöz!";
        else
            durum.text = "Her gün yeni bir bulmaca";
        durum.color = seri > 0 ? Renkler.Seri : Renkler.SolukYazi;
    }
}
