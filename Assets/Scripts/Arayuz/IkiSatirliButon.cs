using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IkiSatirliButon
{
    private readonly TextMeshProUGUI baslik;
    private readonly TextMeshProUGUI durum;
    private readonly Esneme durumEsnemesi;

    public IkiSatirliButon(string ad, Transform ust, string baslikMetni, float y, float en, float boy, Action basildi)
    {
        Button buton = ArayuzKurucu.Buton(ad, ust, Renkler.Panel);
        ArayuzKurucu.Ortala((RectTransform)buton.transform, 0f, y, en, boy);
        buton.onClick.AddListener(() => basildi());

        baslik = ArayuzKurucu.Yazi("Yazi", buton.transform, baslikMetni, 56f, Renkler.Yazi);
        ArayuzKurucu.Ortala(baslik.rectTransform, 0f, 22f, en, 70f);

        durum = ArayuzKurucu.Yazi("Durum", buton.transform, "", 34f, Renkler.SolukYazi);
        ArayuzKurucu.Ortala(durum.rectTransform, 0f, -36f, en, 50f);
        durumEsnemesi = durum.gameObject.AddComponent<Esneme>();
        durumEsnemesi.enabled = false;
    }

    public void Yaz(bool acik, string durumMetni, Color durumRengi)
    {
        baslik.color = acik ? Renkler.Yazi : Renkler.SolukYazi;
        durum.text = durumMetni;
        durum.color = durumRengi;
    }

    public void Esnet()
    {
        durumEsnemesi.Basla();
    }
}
