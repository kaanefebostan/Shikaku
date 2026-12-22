using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class YildizSirasi
{
    private const float YildizBoyu = 120f;
    private const float Aralik = 230f;
    private const float EtiketKaymasi = -108f;
    private const float ParlamaBuyuklugu = 1.5f;
    private const float Bekleme = 0.2f;
    private static readonly Yildizlar[] Sira = { Yildizlar.Bitti, Yildizlar.Hatasiz, Yildizlar.Hizli };

    private readonly Image[] yildizlar = new Image[YildizHesabi.YildizSayisi];
    private readonly Image[] parlamalar = new Image[YildizHesabi.YildizSayisi];
    private readonly Esneme[] esnemeler = new Esneme[YildizHesabi.YildizSayisi];
    private readonly TextMeshProUGUI[] etiketler = new TextMeshProUGUI[YildizHesabi.YildizSayisi];

    public YildizSirasi(Transform ust, float y)
    {
        for (int i = 0; i < Sira.Length; i++)
        {
            float x = (i - 1) * Aralik;
            RectTransform kutu = ArayuzKurucu.Kutu("Yildiz" + i, ust);
            ArayuzKurucu.Ortala(kutu, x, y, YildizBoyu, YildizBoyu);
            esnemeler[i] = kutu.gameObject.AddComponent<Esneme>();
            esnemeler[i].enabled = false;

            parlamalar[i] = ArayuzKurucu.Resim("Parlama", kutu, YildizSekli.Al(), Renkler.Saydam(Renkler.Seri, 0.3f));
            ArayuzKurucu.Ortala(parlamalar[i].rectTransform, 0f, 0f, YildizBoyu * ParlamaBuyuklugu, YildizBoyu * ParlamaBuyuklugu);

            yildizlar[i] = ArayuzKurucu.Resim("Sekil", kutu, YildizSekli.Al(), Renkler.BosKare);
            ArayuzKurucu.Doldur(yildizlar[i].rectTransform);

            etiketler[i] = ArayuzKurucu.Yazi("Etiket", ust, "", 30f, Renkler.SolukYazi);
            ArayuzKurucu.Ortala(etiketler[i].rectTransform, x, y + EtiketKaymasi, Aralik, 44f);
        }
    }

    public void Hazirla(int hedefSure)
    {
        etiketler[0].text = "Bitir";
        etiketler[1].text = "Hatasız";
        etiketler[2].text = SureBicimi.Yaz(hedefSure) + " altı";
        for (int i = 0; i < Sira.Length; i++)
        {
            yildizlar[i].color = Renkler.BosKare;
            parlamalar[i].enabled = false;
            etiketler[i].color = Renkler.SolukYazi;
        }
    }

    public IEnumerator Doldur(Yildizlar sahip, Yildizlar yeni, Titresim titresim)
    {
        for (int i = 0; i < Sira.Length; i++)
        {
            if ((sahip & Sira[i]) == 0)
                continue;

            yield return new WaitForSeconds(Bekleme);
            yildizlar[i].color = Renkler.Seri;
            etiketler[i].color = Renkler.Yazi;
            esnemeler[i].Basla();

            bool yeniMi = (yeni & Sira[i]) != 0;
            parlamalar[i].enabled = yeniMi;
            titresim.Titret(yeniMi ? TitresimTuru.Eslesme : TitresimTuru.Tik);
        }
    }
}
