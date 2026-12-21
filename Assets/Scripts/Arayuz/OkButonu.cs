using UnityEngine;
using UnityEngine.UI;

public static class OkButonu
{
    private const float Boyut = 170f;
    private const float KolBoyu = 62f;
    private const float KolKalinligi = 18f;
    private const float KolAcisi = 45f;
    private const float KolKaymasi = 20f;

    public static Button Kur(string ad, Transform ust, bool saga)
    {
        return Kur(ad, ust, saga, Boyut, Renkler.BosKare);
    }

    public static Button Kur(string ad, Transform ust, bool saga, float boyut, Color zemin)
    {
        Button buton = ArayuzKurucu.Buton(ad, ust, zemin);
        buton.gameObject.AddComponent<CanvasGroup>();
        ((RectTransform)buton.transform).sizeDelta = new Vector2(boyut, boyut);

        float olcek = boyut / Boyut;
        float yon = saga ? 1f : -1f;
        Kol(buton.transform, KolKaymasi * olcek, yon * -KolAcisi, olcek);
        Kol(buton.transform, -KolKaymasi * olcek, yon * KolAcisi, olcek);
        return buton;
    }

    private static void Kol(Transform ust, float y, float aci, float olcek)
    {
        var kol = ArayuzKurucu.Resim("Kol", ust, SekilUretici.Dolu(), Renkler.Yazi);
        ArayuzKurucu.Ortala(kol.rectTransform, 0f, y, KolBoyu * olcek, KolKalinligi * olcek);
        kol.rectTransform.localEulerAngles = new Vector3(0f, 0f, aci);
    }
}
