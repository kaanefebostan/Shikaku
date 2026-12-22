using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class AlbumKutusu
{
    public const float En = 300f;
    public const float Boy = 390f;
    private const float ResimBoyu = 250f;
    private const float ResimY = 50f;

    public static void Kur(RectTransform ust, Vector2 konum, int bolumSirasi, TahtaSekli sekil, Texture2D resim,
        bool bitti, int rekor, Action secildi)
    {
        Button buton = ArayuzKurucu.Buton("Album " + (bolumSirasi + 1), ust, Renkler.Panel);
        var kutu = (RectTransform)buton.transform;
        kutu.anchorMin = new Vector2(0.5f, 1f);
        kutu.anchorMax = new Vector2(0.5f, 1f);
        kutu.sizeDelta = new Vector2(En, Boy);
        kutu.anchoredPosition = konum;
        buton.onClick.AddListener(() => secildi());

        var gorsel = ArayuzKurucu.Kutu("Resim", kutu).gameObject.AddComponent<SekilliResim>();
        gorsel.raycastTarget = false;
        ArayuzKurucu.Ortala(gorsel.rectTransform, 0f, ResimY, ResimBoyu, ResimBoyu);
        gorsel.Kur(bitti ? resim : null, BitisResmi.HucreParcalari(sekil));
        gorsel.color = bitti ? Color.white : Renkler.BosKare;

        if (!bitti)
            Yazi(kutu, "?", 110f, Renkler.SolukYazi, ResimY);

        Yazi(kutu, "Bölüm " + (bolumSirasi + 1), 38f, bitti ? Renkler.Yazi : Renkler.SolukYazi, -122f);
        Yazi(kutu, bitti ? "Rekor " + rekor : "Sıradaki", 30f, bitti ? Renkler.Seri : Renkler.SolukYazi, -162f);
    }

    private static void Yazi(Transform ust, string metin, float boyut, Color renk, float y)
    {
        TextMeshProUGUI yazi = ArayuzKurucu.Yazi("Yazi", ust, metin, boyut, renk);
        ArayuzKurucu.Ortala(yazi.rectTransform, 0f, y, En - 20f, boyut + 20f);
    }
}
