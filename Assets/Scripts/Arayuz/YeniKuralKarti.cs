using System;
using System.Collections.Generic;
using UnityEngine;

public class YeniKuralKarti
{
    private const int EnUstSira = 9;
    private const float KartEni = 920f;
    private const float KartBoyu = 1060f;

    private readonly GameObject tuval;
    private readonly RectTransform kart;
    private readonly Esneme esneme;
    private readonly RectTransform ornekAlani;
    private readonly TMPro.TextMeshProUGUI aciklama;
    private readonly Titresim titresim;
    private readonly Queue<KuralTuru> sira = new Queue<KuralTuru>();

    public bool Acik => tuval.activeSelf;

    public event Action Kapandi;

    public YeniKuralKarti(Titresim titresim)
    {
        this.titresim = titresim;
        Canvas kanvas = ArayuzKurucu.Tuval("KuralTuvali");
        kanvas.sortingOrder = EnUstSira;
        tuval = kanvas.gameObject;

        var karartma = ArayuzKurucu.Resim("Karartma", tuval.transform, null, Renkler.Karartma);
        karartma.raycastTarget = true;
        ArayuzKurucu.Doldur(karartma.rectTransform);

        kart = ArayuzKurucu.Resim("Kart", tuval.transform, SekilUretici.Dolu(), Renkler.Panel).rectTransform;
        ArayuzKurucu.Ortala(kart, 0f, 0f, KartEni, KartBoyu);
        esneme = kart.gameObject.AddComponent<Esneme>();
        esneme.enabled = false;

        var baslik = ArayuzKurucu.Yazi("Baslik", kart, "Yeni kural!", 88f, Renkler.Seri);
        ArayuzKurucu.Ortala(baslik.rectTransform, 0f, 390f, KartEni - 100f, 120f);

        ornekAlani = ArayuzKurucu.Kutu("Ornek", kart);
        ArayuzKurucu.Ortala(ornekAlani, 0f, 150f, KartEni - 100f, 260f);

        aciklama = ArayuzKurucu.Yazi("Aciklama", kart, "", 44f, Renkler.Yazi);
        ArayuzKurucu.Ortala(aciklama.rectTransform, 0f, -130f, KartEni - 120f, 230f);

        var tamam = ArayuzKurucu.Buton("Anladim", kart, Renkler.Dogru);
        ArayuzKurucu.Ortala((RectTransform)tamam.transform, 0f, -390f, 520f, 160f);
        ArayuzKurucu.Doldur(ArayuzKurucu.Yazi("Yazi", tamam.transform, "Anladım", 60f, Renkler.ButonYazisi).rectTransform);
        tamam.onClick.AddListener(Kapat);

        tuval.SetActive(false);
    }

    public bool Goster(Bolum bolum)
    {
        sira.Clear();
        if (bolum.KareSayisi > 0 && !KuralKaydi.GorulduMu(KuralTuru.Kare))
            sira.Enqueue(KuralTuru.Kare);
        if (bolum.GizliSayisi > 0 && !KuralKaydi.GorulduMu(KuralTuru.Gizli))
            sira.Enqueue(KuralTuru.Gizli);
        if (bolum.Duvarli && !KuralKaydi.GorulduMu(KuralTuru.Duvar))
            sira.Enqueue(KuralTuru.Duvar);

        if (sira.Count == 0)
            return false;

        SiradakiniAc();
        return true;
    }

    public void Kapat()
    {
        if (sira.Count > 0)
        {
            SiradakiniAc();
            return;
        }

        tuval.SetActive(false);
        Kapandi?.Invoke();
    }

    private void SiradakiniAc()
    {
        KuralTuru kural = sira.Dequeue();
        KuralKaydi.Kaydet(kural);

        foreach (Transform eski in ornekAlani)
            UnityEngine.Object.Destroy(eski.gameObject);
        KuralOrnegi.Kur(ornekAlani, kural);
        aciklama.text = Metin(kural);

        tuval.SetActive(true);
        esneme.Basla();
        titresim.Titret(TitresimTuru.Eslesme);
    }

    private static string Metin(KuralTuru kural)
    {
        switch (kural)
        {
            case KuralTuru.Kare:
                return "Turuncu sayılar <color=#FF9F43>kare</color> ister. 4 yazıyorsa sadece 2×2 olur, 1×4 olmaz.";
            case KuralTuru.Gizli:
                return "Mor <color=#C49BFF>?</color> sayının değeri gizli ve hücresi kilitli. Diğer dikdörtgenleri tamamladıkça halka dolar, dolunca sayı açılır.";
            default:
                return "Kalın <color=#F4E9D0>duvar</color> çizgisinin üstünden hiçbir dikdörtgen geçemez. Duvar her zaman iki dikdörtgenin arasındadır.";
        }
    }
}
