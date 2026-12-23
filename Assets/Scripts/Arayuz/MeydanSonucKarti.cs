using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MeydanSonucKarti
{
    private const float KartEni = 880f;
    private const float KartBoyu = 980f;

    private readonly GameObject alan;
    private readonly Esneme esneme;
    private readonly TextMeshProUGUI sayi;
    private readonly TextMeshProUGUI enIyi;

    public event Action TekrarBasildi;
    public event Action MenuBasildi;

    public MeydanSonucKarti(Transform kok)
    {
        RectTransform kutu = ArayuzKurucu.Kutu("MeydanSonucKarti", kok);
        ArayuzKurucu.Doldur(kutu);
        alan = kutu.gameObject;

        var karartma = ArayuzKurucu.Resim("Karartma", kutu, null, Renkler.Karartma);
        karartma.raycastTarget = true;
        ArayuzKurucu.Doldur(karartma.rectTransform);

        RectTransform kart = ArayuzKurucu.Resim("Kart", kutu, SekilUretici.Dolu(), Renkler.Panel).rectTransform;
        ArayuzKurucu.Ortala(kart, 0f, 0f, KartEni, KartBoyu);
        esneme = kart.gameObject.AddComponent<Esneme>();
        esneme.enabled = false;

        Yazi(kart, "Süre bitti!", 80f, Renkler.Seri, 360f, 120f);
        sayi = Yazi(kart, "0", 200f, Renkler.Yazi, 170f, 230f);
        Yazi(kart, "bulmaca çözdün", 52f, Renkler.SolukYazi, 20f, 80f);
        enIyi = Yazi(kart, "", 48f, Renkler.SolukYazi, -90f, 80f);

        Buton(kart, "TekrarButonu", "Tekrar", Renkler.Dogru, Renkler.ButonYazisi, -250f, 170f, () => TekrarBasildi?.Invoke());
        Buton(kart, "MeydanMenuButonu", "Menüye dön", Renkler.BosKare, Renkler.Yazi, -400f, 110f, () => MenuBasildi?.Invoke());

        alan.SetActive(false);
    }

    public void Goster(int cozulen, int enIyiSkor, bool yeniRekor)
    {
        alan.transform.SetAsLastSibling();
        alan.SetActive(true);
        esneme.Basla();
        sayi.text = cozulen.ToString();
        enIyi.text = yeniRekor ? "Yeni rekor!" : "En iyi: " + enIyiSkor;
        enIyi.color = yeniRekor ? Renkler.Seri : Renkler.SolukYazi;
    }

    public void Gizle()
    {
        alan.SetActive(false);
    }

    private static TextMeshProUGUI Yazi(Transform ust, string metin, float boyut, Color renk, float y, float boy)
    {
        var yazi = ArayuzKurucu.Yazi("Yazi", ust, metin, boyut, renk);
        ArayuzKurucu.Ortala(yazi.rectTransform, 0f, y, KartEni - 100f, boy);
        return yazi;
    }

    private static void Buton(Transform ust, string ad, string metin, Color zemin, Color yaziRengi, float y, float boy,
        Action basildi)
    {
        Button buton = ArayuzKurucu.Buton(ad, ust, zemin);
        ArayuzKurucu.Ortala((RectTransform)buton.transform, 0f, y, 520f, boy);
        var yazi = ArayuzKurucu.Yazi("Yazi", buton.transform, metin, boy > 150f ? 60f : 50f, yaziRengi);
        ArayuzKurucu.Doldur(yazi.rectTransform);
        buton.onClick.AddListener(() => basildi());
    }
}
