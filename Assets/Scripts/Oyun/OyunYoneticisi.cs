using UnityEngine;

public class OyunYoneticisi : MonoBehaviour
{
    [SerializeField, Min(1)] private int baslangicBolumu = 1;
    [SerializeField] private Sprite oynaButonu;
    [SerializeField] private Texture2D[] bolumResimleri = new Texture2D[0];

    private int bolumSirasi;
    private Bulmaca bulmaca;
    private TahtaDurumu durum;
    private SeriSayaci seri;
    private BolumResmi resim;
    private BaslangicEkrani baslangic;
    private OyunEkrani ekran;
    private DikdortgenCizici dikdortgenCizici;
    private SayiCizici sayiCizici;
    private SecimCizici secimCizici;
    private BitisResmi bitisResmi;
    private IsikDalgasi isikDalgasi;
    private BitisKutlamasi kutlama;
    private TahtaKontrol kontrol;
    private Sallanma sallanma;
    private HamleEfektleri efektler;

    private bool SonBolum => bolumSirasi == BolumListesi.Hepsi.Count - 1;

    private void Start()
    {
        baslangic = new BaslangicEkrani(oynaButonu);
        baslangic.OynaBasildi += OyunuBaslat;
    }

    private void OyunuBaslat()
    {
        baslangic.Gizle();

        ekran = new OyunEkrani();
        ekran.DevamEdildi += SonrakiBolum;

        sallanma = ekran.Tahta.gameObject.AddComponent<Sallanma>();
        kutlama = ekran.Tahta.gameObject.AddComponent<BitisKutlamasi>();
        kutlama.Kur(sallanma, new Konfeti(ekran.Tahta.parent));

        kontrol = ekran.Tahta.gameObject.AddComponent<TahtaKontrol>();
        kontrol.SecimBasladi += YanlislariKaldir;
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
        Bolum bolum = BolumListesi.Hepsi[sira];
        bulmaca = bolum.BulmacaUret();
        durum = new TahtaDurumu(bulmaca);
        seri = new SeriSayaci();
        ekran.BolumuHazirla(sira + 1, BolumListesi.Hepsi.Count);

        resim?.Temizle();
        resim = new BolumResmi(HazirResim(sira), bolum);

        var olcu = new IzgaraOlcusu(ekran.Tahta, bulmaca.Boyut);
        new IzgaraCizici(ekran.Tahta, olcu, bulmaca.Sekil);
        dikdortgenCizici = new DikdortgenCizici(ekran.Tahta, olcu, bulmaca, resim);
        sayiCizici = new SayiCizici(ekran.Tahta, olcu, bulmaca);
        secimCizici = new SecimCizici(ekran.Tahta, olcu, bulmaca);
        bitisResmi = new BitisResmi(ekran.Tahta, bulmaca.Sekil, resim);
        isikDalgasi = ArayuzKurucu.Kutu("IsikDalgasi", ekran.Tahta).gameObject.AddComponent<IsikDalgasi>();
        isikDalgasi.Kur(bulmaca.Sekil);
        ArayuzKurucu.Doldur(isikDalgasi.rectTransform);
        efektler = new HamleEfektleri(
            sallanma,
            new ParcacikSacici(ekran.Tahta, olcu, resim),
            new SeriYazisi(ekran.Tahta, olcu));

        kontrol.Kur(olcu, bulmaca.Sekil, durum);
        kontrol.enabled = true;
    }

    private Texture2D HazirResim(int sira)
    {
        return sira < bolumResimleri.Length ? bolumResimleri[sira] : null;
    }

    private void TahtayiYenile()
    {
        dikdortgenCizici.Yenile(durum.Dikdortgenler);
        sayiCizici.Yenile(durum.Dikdortgenler);
    }

    private void YanlislariKaldir()
    {
        if (durum.YanlislariSil())
            TahtayiYenile();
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
            seri.Sifirla();
            TahtayiYenile();
            return;
        }

        var tekHucre = new Dikdortgen(hucre.x, hucre.y, 1, 1);
        if (bulmaca.DogruMu(tekHucre))
            Yerlestir(tekHucre);
    }

    private void EfektOynat(Dikdortgen yeni)
    {
        DikdortgenGorunumu gorunum = dikdortgenCizici.Gorunum(yeni);
        if (bulmaca.DogruMu(yeni))
        {
            bool seriBuyudu = seri.DogruHamle(yeni);
            efektler.Dogru(gorunum, yeni, seri.Seri, seriBuyudu);
        }
        else
        {
            seri.Sifirla();
            efektler.Yanlis(gorunum);
        }
    }

    private void Yerlestir(Dikdortgen yeni)
    {
        durum.Yerlestir(yeni);
        TahtayiYenile();
        EfektOynat(yeni);

        if (durum.BittiMi())
        {
            kontrol.enabled = false;
            kutlama.Oynat(bitisResmi, isikDalgasi, () => ekran.KazanmayiGoster(SonBolum));
        }
    }
}
