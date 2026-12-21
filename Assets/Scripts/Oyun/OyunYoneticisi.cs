using UnityEngine;

public class OyunYoneticisi : MonoBehaviour
{
    [SerializeField, Min(1)] private int baslangicBolumu = 1;

    private int bolumSirasi;
    private Bulmaca bulmaca;
    private TahtaDurumu durum;
    private OyunEkrani ekran;
    private DikdortgenCizici dikdortgenCizici;
    private SayiCizici sayiCizici;
    private SecimCizici secimCizici;
    private TahtaKontrol kontrol;

    private bool SonBolum => bolumSirasi == BolumListesi.Hepsi.Count - 1;

    private void Start()
    {
        ekran = new OyunEkrani();
        ekran.DevamEdildi += SonrakiBolum;

        kontrol = ekran.Tahta.gameObject.AddComponent<TahtaKontrol>();
        kontrol.SecimDegisti += SecimiGoster;
        kontrol.SecimKapandi += SecimiGizle;
        kontrol.SecimBitti += Yerlestir;
        kontrol.HucreyeDokunuldu += HucreyeDokun;

        BolumuYukle(Mathf.Clamp(baslangicBolumu - 1, 0, BolumListesi.Hepsi.Count - 1));
    }

    private void SonrakiBolum()
    {
        BolumuYukle(SonBolum ? 0 : bolumSirasi + 1);
    }

    private void BolumuYukle(int sira)
    {
        bolumSirasi = sira;
        bulmaca = BolumListesi.Hepsi[sira].BulmacaUret();
        durum = new TahtaDurumu(bulmaca);
        ekran.BolumuHazirla(sira + 1, BolumListesi.Hepsi.Count);

        var olcu = new IzgaraOlcusu(ekran.Tahta, bulmaca.Boyut);
        new IzgaraCizici(ekran.Tahta, olcu, bulmaca.Sekil);
        dikdortgenCizici = new DikdortgenCizici(ekran.Tahta, olcu, bulmaca);
        sayiCizici = new SayiCizici(ekran.Tahta, olcu, bulmaca);
        secimCizici = new SecimCizici(ekran.Tahta, olcu, bulmaca);

        kontrol.Kur(olcu, bulmaca.Sekil);
        kontrol.enabled = true;
    }

    private void SecimiGoster(Dikdortgen secim)
    {
        secimCizici.Goster(secim);
        if (bulmaca.DogruMu(secim))
            sayiCizici.Vurgula(secim);
        else
            sayiCizici.VurguyuKaldir();
    }

    private void SecimiGizle()
    {
        secimCizici.Gizle();
        sayiCizici.VurguyuKaldir();
    }

    private void HucreyeDokun(Vector2Int hucre)
    {
        if (durum.HucredekiniSil(hucre.x, hucre.y))
        {
            dikdortgenCizici.Yenile(durum.Dikdortgenler);
            return;
        }

        var tekHucre = new Dikdortgen(hucre.x, hucre.y, 1, 1);
        if (bulmaca.DogruMu(tekHucre))
            Yerlestir(tekHucre);
    }

    private void Yerlestir(Dikdortgen yeni)
    {
        durum.Yerlestir(yeni);
        dikdortgenCizici.Yenile(durum.Dikdortgenler);

        if (durum.BittiMi())
        {
            kontrol.enabled = false;
            ekran.KazanmayiGoster(SonBolum);
        }
    }
}
