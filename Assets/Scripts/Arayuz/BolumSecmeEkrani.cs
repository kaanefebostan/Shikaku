using System;
using UnityEngine;

public class BolumSecmeEkrani
{
    private const int EnUstSira = 8;
    private const int Sutun = 4;
    private const float Aralik = 30f;
    private const int KilitliAdet = 8;

    private readonly GameObject tuval;
    private readonly KaydirmaliAlan alan;

    public bool Acik => tuval.activeSelf;

    public event Action<int> BolumSecildi;
    public event Action Kapandi;

    public BolumSecmeEkrani()
    {
        tuval = TamEkran.Kur("BolumlerTuvali", "Bölümler", EnUstSira, "BolumlerGeri", Kapat);
        alan = new KaydirmaliAlan(tuval.transform, TamEkran.AlanY, TamEkran.AlanEni, TamEkran.AlanBoyu);
        GuvenliAlan.Uygula(tuval.transform);
        tuval.SetActive(false);
    }

    public void Ac()
    {
        int enIleri = IlerlemeKaydi.EnIleri;
        int adet = enIleri + 1 + KilitliAdet;
        float adim = BolumKutusu.Boyut + Aralik;
        alan.Temizle((adet + Sutun - 1) / Sutun * adim);

        for (int sira = 0; sira < adet; sira++)
        {
            int secilen = sira;
            float x = (sira % Sutun - (Sutun - 1) / 2f) * adim;
            float y = -(sira / Sutun) * adim - BolumKutusu.Boyut / 2f;
            BolumKutusu.Kur(alan.Icerik, new Vector2(x, y), sira, sira <= enIleri, sira == enIleri,
                IlerlemeKaydi.BittiMi(sira), YildizKaydi.Al(sira), () => BolumSecildi?.Invoke(secilen));
        }

        tuval.SetActive(true);
        alan.Odakla(enIleri / Sutun * adim + BolumKutusu.Boyut / 2f);
    }

    public void Kapat()
    {
        tuval.SetActive(false);
        alan.Temizle(0f);
        Kapandi?.Invoke();
    }
}
