using TMPro;
using UnityEngine;

public class OyunEkrani
{
    private const float TahtaBoyu = 1000f;
    private const float PanelBoyu = 1040f;

    private readonly TextMeshProUGUI baslik;
    private readonly TextMeshProUGUI aciklama;

    public RectTransform Tahta { get; }

    public OyunEkrani()
    {
        Transform tuval = ArayuzKurucu.Tuval("Tuval").transform;

        var arkaPlan = ArayuzKurucu.Resim("ArkaPlan", tuval, null, Renkler.ArkaPlan);
        ArayuzKurucu.Doldur(arkaPlan.rectTransform);

        var panel = ArayuzKurucu.Resim("Panel", tuval, SekilUretici.Dolu(), Renkler.Panel);
        ArayuzKurucu.Ortala(panel.rectTransform, 0f, 0f, PanelBoyu, PanelBoyu);

        Tahta = ArayuzKurucu.Kutu("Tahta", tuval);
        ArayuzKurucu.Ortala(Tahta, 0f, 0f, TahtaBoyu, TahtaBoyu);

        baslik = ArayuzKurucu.Yazi("Baslik", tuval, "Bölüm 1", 80f, Renkler.Yazi);
        ArayuzKurucu.Ortala(baslik.rectTransform, 0f, 640f, 1000f, 120f);

        aciklama = ArayuzKurucu.Yazi(
            "Aciklama",
            tuval,
            "Parmağını sürükleyip dikdörtgen çiz. İçinde tek sayı olsun, alanı o sayıya eşit olsun. Silmek için dokun.",
            40f,
            Renkler.SolukYazi);
        ArayuzKurucu.Ortala(aciklama.rectTransform, 0f, -660f, 960f, 200f);
    }

    public void KazanmayiGoster()
    {
        baslik.text = "Tebrikler!";
        baslik.color = Renkler.Dogru;
        aciklama.text = "Bulmacayı çözdün.";
    }
}
