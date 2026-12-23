using UnityEngine;
using UnityEngine.InputSystem;

public class OyunYoneticisi : MonoBehaviour
{
    private const int EnAzKareHizi = 60;
    private const int EnFazlaKareHizi = 120;

    [SerializeField, Min(1)] private int baslangicBolumu = 1;
    [SerializeField] private Sprite oynaButonu;
    [SerializeField] private Sprite ayarlarIkonu;
    [SerializeField] private Texture2D[] bolumResimleri = new Texture2D[0];
    [SerializeField] private AudioClip tikSesi;
    [SerializeField] private AudioClip eslesmeSesi;
    [SerializeField] private AudioClip dogruSesi;
    [SerializeField] private AudioClip yanlisSesi;
    [SerializeField] private AudioClip bitisSesi;

    private int bolumSirasi;
    private Bulmaca bulmaca;
    private BolumResmi resim;
    private BolumSahnesi sahne;
    private HamleIsleyici hamleler;
    private MenuGecisleri menu;
    private OyunEkrani ekran;
    private BitisKutlamasi kutlama;
    private TahtaKontrol kontrol;
    private Titresim titresim;
    private bool bolumBitti;
    private bool kutlamaBitti;
    private Sallanma sallanma;
    private GirisDalgasi girisDalgasi;
    private BolumSayaci sayac;
    private BitisKarti bitisKarti;
    private BitisPuani bitisPuani;
    private int eskiRekor;
    private bool yeniRekor;
    private Yildizlar sahipYildizlar;
    private Yildizlar yeniYildizlar;

    private bool Gunluk => GunlukBulmaca.GunlukMu(bolumSirasi);

    private void Awake()
    {
        Renkler.RenkKoru = AyarKaydi.RenkKoru;
        int ekranHizi = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
        Application.targetFrameRate = Mathf.Clamp(ekranHizi, EnAzKareHizi, EnFazlaKareHizi);
        if (Camera.main != null)
            Camera.main.backgroundColor = Renkler.ArkaPlan;
    }

    private void OnEnable()
    {
        ButonHissi.Basildi += ButonaBasildi;
    }

    private void OnDisable()
    {
        ButonHissi.Basildi -= ButonaBasildi;
    }

    private void ButonaBasildi()
    {
        titresim?.Titret(TitresimTuru.Tik);
    }

    private void Start()
    {
        titresim = new Titresim();
        AyarKaydi.TitresimiYukle(titresim);
        gameObject.AddComponent<SesCalici>().Kur(titresim,
            new[] { tikSesi, eslesmeSesi, dogruSesi, yanlisSesi, bitisSesi });

        menu = new MenuGecisleri(oynaButonu, HazirResim);
        menu.OynaBasildi += OyunuBaslat;
        menu.GunlukBasildi += GunlukuOyna;
        menu.BolumSecildi += SecilenBolumuOyna;
        menu.PencereDegisti += GirisiAyarla;
        BolumHazirlayici.ArkadaHazirla(IlerlemeKaydi.EnIleri);
        BolumHazirlayici.ArkadaHazirla(GunlukBulmaca.Sira(GunlukBulmaca.Gun(System.DateTime.Now)));
    }

    private void OyunuBaslat()
    {
        menu.OyunaGec();
        if (ekran != null && !Gunluk)
        {
            OyunaDon();
            return;
        }

        if (ekran == null)
            EkraniKur();
        else
            ekran.Goster();
        int ilk = baslangicBolumu > 1 ? baslangicBolumu - 1 : IlerlemeKaydi.EnIleri;
        BolumuYukle(Mathf.Max(ilk, 0));
    }

    private void GunlukuOyna()
    {
        int sira = GunlukBulmaca.Sira(GunlukBulmaca.Gun(System.DateTime.Now));
        if (ekran != null && bolumSirasi == sira && !bolumBitti)
        {
            menu.OyunaGec();
            ekran.Goster();
            return;
        }

        SecilenBolumuOyna(sira);
    }

    private void GirisiAyarla()
    {
        if (kontrol != null)
            kontrol.enabled = !bolumBitti && !menu.PencereAcik;
    }

    private void SecilenBolumuOyna(int sira)
    {
        menu.OyunaGec();
        if (ekran == null)
            EkraniKur();
        else
            ekran.Goster();
        BolumuYukle(sira);
    }

    private void EkraniKur()
    {
        ekran = new OyunEkrani(ayarlarIkonu);
        ekran.AyarlarAcildi += menu.AyarlariAc;
        ekran.GeriBasildi += MenuyeDon;
        ekran.BastanBasildi += BastanBasla;
        ekran.IpucuBasildi += IpucuIste;
        sayac = new BolumSayaci(ekran);

        menu.OyunPencereleriniKur(titresim);
        if (Application.isEditor)
            TitresimGostergesi.Kur(ekran.Tahta.parent, titresim);

        sallanma = ekran.Tahta.gameObject.AddComponent<Sallanma>();
        girisDalgasi = ekran.Tahta.gameObject.AddComponent<GirisDalgasi>();
        kutlama = ekran.Tahta.gameObject.AddComponent<BitisKutlamasi>();
        kutlama.Kur(sallanma, new Konfeti(ekran.Tahta.parent), titresim);
        bitisKarti = BitisKarti.Kur(ekran.Kok, titresim);
        bitisKarti.DevamEdildi += SonrakiBolum;
        bitisKarti.AlbumAcildi += menu.AlbumuAc;

        kontrol = ekran.Tahta.gameObject.AddComponent<TahtaKontrol>();
        kontrol.SecimBasladi += () => hamleler.SecimBasladi();
        kontrol.SecimDegisti += secim => hamleler.SecimiGoster(secim);
        kontrol.SecimKapandi += () => hamleler.SecimiGizle();
        kontrol.SecimBitti += secim => hamleler.Yerlestir(secim);
        kontrol.HucreyeDokunuldu += hucre => hamleler.HucreyeDokun(hucre);
    }

    private void Update()
    {
        if (sayac != null && kontrol.enabled && ekran.Gorunur)
            sayac.Ilerle(Time.deltaTime);

        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (!menu.GeriTusu() && ekran != null && ekran.Gorunur)
            MenuyeDon();
    }

    private void MenuyeDon()
    {
        ekran.Gizle();
        menu.MenuyuGoster();
    }

    private void OyunaDon()
    {
        ekran.Goster();
        if (bolumBitti && !kutlamaBitti)
            SonrakiBolum();
    }

    private void KutlamaBitti()
    {
        kutlamaBitti = true;
        ekran.KazanmayiGoster();
        bitisKarti.Goster(bitisPuani, sayac.Sure, eskiRekor, yeniRekor, resim, bulmaca.Sekil,
            sahipYildizlar, yeniYildizlar, YildizHesabi.HedefSure(bulmaca.Sekil.HucreSayisi));
        bitisKarti.GunlukIcin(Gunluk, Gunluk ? GunlukKaydi.Seri(GunlukBulmaca.SiradanGun(bolumSirasi)) : 0);
    }

    private void BastanBasla()
    {
        if (bolumBitti || menu.PencereAcik)
            return;

        titresim.Titret(TitresimTuru.Tik);
        BolumuYukle(bolumSirasi);
    }

    private void IpucuIste()
    {
        if (bolumBitti || !kontrol.enabled)
            return;

        if (!sahne.Ipucu.Ver())
            return;

        sayac.Baslat();
        sayac.IpucuKullan();
        titresim.Titret(TitresimTuru.Eslesme);
    }

    private void SonrakiBolum()
    {
        if (Gunluk)
        {
            MenuyeDon();
            return;
        }

        BolumuYukle(bolumSirasi + 1);
    }

    private void BolumuYukle(int sira)
    {
        kutlama.Durdur();
        bolumSirasi = sira;
        Bolum bolum = BolumListesi.Al(sira);
        bulmaca = bolum.BulmacaUret();
        var durum = new TahtaDurumu(bulmaca);
        ekran.BolumuHazirla(Gunluk ? "Günlük" : "Bölüm " + (sira + 1), YildizHesabi.HedefSure(bulmaca.Sekil.HucreSayisi));
        sayac.Sifirla();
        bitisKarti.Gizle();

        resim?.Temizle();
        resim = new BolumResmi(HazirResim(sira), bolum);
        sahne = new BolumSahnesi(ekran.Tahta, bulmaca, durum, resim, OgreticiAkisi.GerekliMi(sira), sallanma, titresim);
        hamleler = new HamleIsleyici(bulmaca, durum, sahne, sayac, titresim);
        hamleler.Bitti += BolumBitti;
        girisDalgasi.Oynat(sahne.Izgara.Hucreler, sahne.Sayilar.GirisParcalari());

        bolumBitti = false;
        kutlamaBitti = false;
        kontrol.Kur(sahne.Olcu, bulmaca.Sekil, durum);
        menu.KuralKartiGoster(bolum);
        sahne.Ogretici?.Surdur();
        if (!Gunluk)
            BolumHazirlayici.ArkadaHazirla(sira + 1);
    }

    private Texture2D HazirResim(int sira)
    {
        return sira < bolumResimleri.Length ? bolumResimleri[sira] : null;
    }

    private void BolumBitti()
    {
        bitisPuani = sayac.Bitir(bulmaca.Sekil.HucreSayisi);
        eskiRekor = RekorKaydi.Al(bolumSirasi);
        yeniRekor = RekorKaydi.Dene(bolumSirasi, bitisPuani.Toplam);
        if (Gunluk)
            GunlukKaydi.Bitir(GunlukBulmaca.SiradanGun(bolumSirasi));
        else
            IlerlemeKaydi.Bitir(bolumSirasi);
        Yildizlar kazanilan = YildizHesabi.Hesapla(bitisPuani.Hatasiz, sayac.Sure, bulmaca.Sekil.HucreSayisi);
        yeniYildizlar = YildizKaydi.Ekle(bolumSirasi, kazanilan);
        sahipYildizlar = YildizKaydi.Al(bolumSirasi);
        bolumBitti = true;
        GirisiAyarla();
        kutlama.Oynat(sahne.BitisResmi, sahne.IsikDalgasi, KutlamaBitti);
    }
}
