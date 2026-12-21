using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SiddetGostergesi
{
    public const int ParcaSayisi = 10;

    private const float ParcaEni = 34f;
    private const float ParcaBoyu = 44f;
    private const float ParcaAraligi = 8f;
    private const float KoseKucultme = 4f;

    private readonly Image[] parcalar = new Image[ParcaSayisi];
    private readonly TextMeshProUGUI yazi;

    public SiddetGostergesi(Transform ust, float y)
    {
        yazi = ArayuzKurucu.Yazi("SiddetYazisi", ust, "", 60f, Renkler.Dogru);
        ArayuzKurucu.Ortala(yazi.rectTransform, 0f, y + 50f, 440f, 90f);

        float toplamEn = ParcaSayisi * ParcaEni + (ParcaSayisi - 1) * ParcaAraligi;
        for (int i = 0; i < ParcaSayisi; i++)
        {
            parcalar[i] = ArayuzKurucu.Resim("Parca " + i, ust, SekilUretici.Dolu(), Renkler.BosKare);
            parcalar[i].pixelsPerUnitMultiplier = KoseKucultme;
            float x = -toplamEn / 2f + ParcaEni / 2f + i * (ParcaEni + ParcaAraligi);
            ArayuzKurucu.Ortala(parcalar[i].rectTransform, x, y - 45f, ParcaEni, ParcaBoyu);
        }
    }

    public void Goster(int seviye)
    {
        int yuzde = seviye * 100 / ParcaSayisi;
        yazi.text = seviye == 0 ? "Kapalı"
            : yuzde < 35 ? "Hafif %" + yuzde
            : yuzde < 70 ? "Orta %" + yuzde
            : "Güçlü %" + yuzde;
        yazi.color = seviye == 0 ? Renkler.SolukYazi : Renkler.Dogru;

        for (int i = 0; i < ParcaSayisi; i++)
            parcalar[i].color = i < seviye ? Renkler.Dogru : Renkler.BosKare;
    }
}
