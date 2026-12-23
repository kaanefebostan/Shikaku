using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AyarlarEkrani
{
    private const int EnUstSira = 10;
    private const float KartEni = 940f;
    private const float KartBoyu = 1700f;
    private const float IcEn = KartEni - 120f;
    private const float IlkSatirY = 180f;
    private const float SatirAraligi = 118f;
    private const float SatirBoyu = 110f;
    private const float DeneEni = 200f;
    private const float DeneX = 30f;
    private const float AnahtarX = IcEn / 2f - 75f;
    private const float PasifSaydamlik = 0.35f;

    private static readonly (string ad, TitresimTuru tur)[] Turler =
    {
        ("Tık", TitresimTuru.Tik),
        ("Eşleşme", TitresimTuru.Eslesme),
        ("Doğru", TitresimTuru.Dogru),
        ("Yanlış", TitresimTuru.Yanlis),
        ("Bitiş", TitresimTuru.Bitis)
    };

    private readonly GameObject tuval;
    private readonly Titresim titresim;
    private readonly SiddetGostergesi gosterge;
    private readonly Button azalt;
    private readonly Button artir;
    private readonly AcmaAnahtari[] anahtarlar = new AcmaAnahtari[Turler.Length];
    private readonly TextMeshProUGUI[] turYazilari = new TextMeshProUGUI[Turler.Length];
    private int seviye;
    private AcmaAnahtari sesAnahtari;
    private TextMeshProUGUI sesYazisi;
    private AcmaAnahtari renkAnahtari;
    private TextMeshProUGUI renkYazisi;
    private Image tamamZemini;
    private TextMeshProUGUI tamamYazisi;

    public event Action Kapandi;

    public AyarlarEkrani(Titresim titresim)
    {
        this.titresim = titresim;
        Canvas kanvas = ArayuzKurucu.Tuval("AyarlarTuvali");
        kanvas.sortingOrder = EnUstSira;
        tuval = kanvas.gameObject;

        var karartma = ArayuzKurucu.Resim("Karartma", tuval.transform, null, Renkler.Karartma);
        karartma.raycastTarget = true;
        ArayuzKurucu.Doldur(karartma.rectTransform);

        Transform kart = ArayuzKurucu.Resim("Kart", tuval.transform, SekilUretici.Dolu(), Renkler.Panel).transform;
        ArayuzKurucu.Ortala((RectTransform)kart, 0f, 0f, KartEni, KartBoyu);

        Yazi(kart, "Ayarlar", 76f, Renkler.Yazi, 0f, 720f, IcEn, TextAlignmentOptions.Center);
        Yazi(kart, "Titreşim şiddeti", 48f, Renkler.Yazi, 0f, 600f, IcEn, TextAlignmentOptions.Center);

        gosterge = new SiddetGostergesi(kart, 460f);
        azalt = OkButonu.Kur("SiddetAzalt", kart, false);
        ((RectTransform)azalt.transform).anchoredPosition = new Vector2(-IcEn / 2f + 85f, 460f);
        azalt.onClick.AddListener(() => SeviyeDegistir(-1));
        artir = OkButonu.Kur("SiddetArtir", kart, true);
        ((RectTransform)artir.transform).anchoredPosition = new Vector2(IcEn / 2f - 85f, 460f);
        artir.onClick.AddListener(() => SeviyeDegistir(1));

        Yazi(kart, "Titreşimler", 48f, Renkler.Yazi, 0f, 290f, IcEn, TextAlignmentOptions.Center);
        for (int i = 0; i < Turler.Length; i++)
            SatirKur(kart, i, IlkSatirY - i * SatirAraligi);
        SesSatiriKur(kart, IlkSatirY - Turler.Length * SatirAraligi);
        RenkSatiriKur(kart, IlkSatirY - (Turler.Length + 1) * SatirAraligi);

        Yazi(kart, NotMetni(), 30f, Renkler.SolukYazi, 0f, -640f, IcEn, TextAlignmentOptions.Center)
            .rectTransform.sizeDelta = new Vector2(IcEn, 100f);

        Button tamam = ArayuzKurucu.Buton("Tamam", kart, Renkler.Dogru);
        ArayuzKurucu.Ortala((RectTransform)tamam.transform, 0f, -755f, 520f, 140f);
        tamamZemini = tamam.image;
        tamamYazisi = ArayuzKurucu.Yazi("Yazi", tamam.transform, "Tamam", 60f, Renkler.ButonYazisi);
        ArayuzKurucu.Doldur(tamamYazisi.rectTransform);
        tamam.onClick.AddListener(Kapat);

        tuval.SetActive(false);
    }

    public void Ac()
    {
        seviye = Mathf.RoundToInt(titresim.Siddet * SiddetGostergesi.ParcaSayisi);
        for (int i = 0; i < Turler.Length; i++)
            TuruGoster(i, titresim.TurAcik(Turler[i].tur));
        SesiGoster(AyarKaydi.SesAcik);
        RenkiGoster(Renkler.RenkKoru);
        Yenile();
        tuval.SetActive(true);
    }

    public bool Acik => tuval.activeSelf;

    public void Kapat()
    {
        tuval.SetActive(false);
        Kapandi?.Invoke();
    }

    private void SatirKur(Transform kart, int sira, float y)
    {
        TitresimTuru tur = Turler[sira].tur;
        turYazilari[sira] = Yazi(kart, Turler[sira].ad, 46f, Renkler.Yazi, -IcEn / 4f - 60f, y, IcEn / 2f - 120f,
            TextAlignmentOptions.Left);

        Button dene = ArayuzKurucu.Buton("Dene " + tur, kart, Renkler.BosKare);
        ArayuzKurucu.Ortala((RectTransform)dene.transform, DeneX, y, DeneEni, SatirBoyu);
        ArayuzKurucu.Doldur(ArayuzKurucu.Yazi("Yazi", dene.transform, "Dene", 42f, Renkler.Yazi).rectTransform);
        dene.onClick.AddListener(() => titresim.Dene(tur));

        anahtarlar[sira] = new AcmaAnahtari("Anahtar " + tur, kart, AnahtarX, y);
        anahtarlar[sira].Degisti += acik =>
        {
            titresim.TuruAyarla(tur, acik);
            AyarKaydi.TuruKaydet(tur, acik);
            TuruGoster(sira, acik);
            if (acik)
                titresim.Titret(tur);
        };
    }

    private void SesSatiriKur(Transform kart, float y)
    {
        sesYazisi = Yazi(kart, "Ses", 46f, Renkler.Yazi, -IcEn / 4f - 60f, y, IcEn / 2f - 120f, TextAlignmentOptions.Left);
        sesAnahtari = new AcmaAnahtari("Anahtar Ses", kart, AnahtarX, y);
        sesAnahtari.Degisti += acik =>
        {
            AyarKaydi.SesAcik = acik;
            SesiGoster(acik);
            if (acik)
                titresim.Titret(TitresimTuru.Dogru);
        };
    }

    private void RenkSatiriKur(Transform kart, float y)
    {
        renkYazisi = Yazi(kart, "Renk körü modu", 46f, Renkler.Yazi, -IcEn / 4f + 40f, y, IcEn / 2f + 80f, TextAlignmentOptions.Left);
        renkAnahtari = new AcmaAnahtari("Anahtar Renk", kart, AnahtarX, y);
        renkAnahtari.Degisti += acik =>
        {
            AyarKaydi.RenkKoru = acik;
            Renkler.RenkKoru = acik;
            RenkleriYenile();
        };
    }

    private void RenkleriYenile()
    {
        for (int i = 0; i < Turler.Length; i++)
            TuruGoster(i, anahtarlar[i].Acik);
        SesiGoster(sesAnahtari.Acik);
        RenkiGoster(Renkler.RenkKoru);
        Yenile();
        tamamZemini.color = Renkler.Dogru;
        tamamYazisi.color = Renkler.ButonYazisi;
    }

    private void RenkiGoster(bool acik)
    {
        renkAnahtari.Ayarla(acik);
        renkYazisi.color = acik ? Renkler.Yazi : Renkler.SolukYazi;
    }

    private void SesiGoster(bool acik)
    {
        sesAnahtari.Ayarla(acik);
        sesYazisi.color = acik ? Renkler.Yazi : Renkler.SolukYazi;
    }

    private void TuruGoster(int sira, bool acik)
    {
        anahtarlar[sira].Ayarla(acik);
        turYazilari[sira].color = acik ? Renkler.Yazi : Renkler.SolukYazi;
    }

    private void SeviyeDegistir(int fark)
    {
        int yeni = Mathf.Clamp(seviye + fark, 0, SiddetGostergesi.ParcaSayisi);
        if (yeni == seviye)
            return;

        seviye = yeni;
        titresim.Siddet = (float)seviye / SiddetGostergesi.ParcaSayisi;
        AyarKaydi.TitresimSiddeti = titresim.Siddet;
        Yenile();
        titresim.Dene(TitresimTuru.Dogru);
    }

    private void Yenile()
    {
        gosterge.Goster(seviye);
        Etkin(azalt, seviye > 0);
        Etkin(artir, seviye < SiddetGostergesi.ParcaSayisi);
    }

    private static void Etkin(Button buton, bool etkin)
    {
        buton.interactable = etkin;
        buton.GetComponent<CanvasGroup>().alpha = etkin ? 1f : PasifSaydamlik;
    }

    private static TextMeshProUGUI Yazi(Transform ust, string metin, float boyut, Color renk, float x, float y, float en,
        TextAlignmentOptions hiza)
    {
        var yazi = ArayuzKurucu.Yazi("Yazi", ust, metin, boyut, renk);
        yazi.alignment = hiza;
        ArayuzKurucu.Ortala(yazi.rectTransform, x, y, en, 90f);
        return yazi;
    }

    private string NotMetni()
    {
        if (Application.isEditor)
            return "Bilgisayarda titreşim yok. Sarı etiket, telefonun titreyeceği anı ve gücü gösterir.";
        if (!titresim.TelefondaVar)
            return "Bu cihazda titreşim yok.";
        return titresim.GucAyarlanabilir
            ? "Telefonun titreşim gücünü destekliyor."
            : "Bu telefonda güç ayarı yok. Şiddet, titreşimin süresini değiştirir.";
    }
}
