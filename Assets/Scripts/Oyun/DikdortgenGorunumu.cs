using UnityEngine;
using UnityEngine.UI;

public class DikdortgenGorunumu
{
    private const float Bosluk = 8f;
    private const float CarpiOrani = 0.42f;
    private const float EnBuyukCarpi = 84f;
    private const float CarpiKalinligi = 0.17f;

    private readonly RectTransform kap;
    private readonly Esneme esneme;
    private BeyazFlas flas;

    public DikdortgenGorunumu(RectTransform katman, IzgaraOlcusu olcu, Dikdortgen d, bool dogru, BolumResmi resim)
    {
        kap = ArayuzKurucu.Kutu(dogru ? "Dogru" : "Yanlis", katman);
        olcu.Yerlestir(kap, d, Bosluk);
        esneme = kap.gameObject.AddComponent<Esneme>();

        if (dogru)
            DogruKur(d, resim);
        else
            YanlisKur(olcu.Olcu(d, Bosluk));
    }

    public void Canlandir()
    {
        esneme.Basla();
        if (flas != null)
            flas.Basla();
    }

    public void Sil()
    {
        esneme.enabled = false;
        Kaybolma.Baslat(kap.gameObject);
    }

    private void DogruKur(Dikdortgen d, BolumResmi resim)
    {
        var mozaik = ArayuzKurucu.Resim("Mozaik", kap, SekilUretici.Dolu(), resim.BaskinRenk(d));
        ArayuzKurucu.Doldur(mozaik.rectTransform);

        var isik = ArayuzKurucu.Resim("Flas", mozaik.transform, SekilUretici.Dolu(), Color.white);
        ArayuzKurucu.Doldur(isik.rectTransform);
        flas = isik.gameObject.AddComponent<BeyazFlas>();
        flas.Kur(isik);

        var kenar = ArayuzKurucu.Resim("Kenar", kap, SekilUretici.Cerceve(), Renkler.Saydam(Color.white, 0.55f));
        ArayuzKurucu.Doldur(kenar.rectTransform);
    }

    private void YanlisKur(Vector2 boyut)
    {
        var zemin = ArayuzKurucu.Resim("Zemin", kap, null, Renkler.Saydam(Renkler.Hata, 0.2f));
        ArayuzKurucu.Doldur(zemin.rectTransform);

        var kenar = ArayuzKurucu.Kutu("Kenar", kap).gameObject.AddComponent<KesikCerceve>();
        kenar.color = Renkler.Hata;
        kenar.raycastTarget = false;
        ArayuzKurucu.Doldur(kenar.rectTransform);

        float kol = Mathf.Min(Mathf.Min(boyut.x, boyut.y) * CarpiOrani, EnBuyukCarpi);
        CarpiKolu(kol, 45f);
        CarpiKolu(kol, -45f);
    }

    private void CarpiKolu(float uzunluk, float aci)
    {
        var kol = ArayuzKurucu.Resim("Carpi", kap, SekilUretici.Dolu(), Renkler.Hata);
        ArayuzKurucu.Ortala(kol.rectTransform, 0f, 0f, uzunluk, uzunluk * CarpiKalinligi);
        kol.rectTransform.localEulerAngles = new Vector3(0f, 0f, aci);
    }
}
