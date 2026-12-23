using UnityEngine;
using UnityEngine.InputSystem;

public class OyunYoneticisi : MonoBehaviour
{
    private const int EnAzKareHizi = 60;
    private const int EnFazlaKareHizi = 120;
    private const float MeydanAraSuresi = 0.6f;

    [SerializeField, Min(1)] private int baslangicBolumu = 1;
    [SerializeField] private Sprite oynaButonu;
    [SerializeField] private Sprite ayarlarIkonu;
    [SerializeField] private Texture2D[] bolumResimleri = new Texture2D[0];
    [SerializeField] private Texture2D[] posterResimleri = new Texture2D[0];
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
    private bool posterAcildi;
    private MeydanAkisi meydan;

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

        menu = new MenuGecisleri(oynaButonu, HazirResim, PosterResmi);
        menu.OynaBasildi += OyunuBaslat;
        menu.GunlukBasildi += GunlukuOyna;
        menu.MeydanBasildi += MeydanBaslat;
        menu.BolumSecildi += SecilenBolumuOyna;
        menu.PencereDegisti += GirisiAyarla;
        BolumHazirlayici.ArkadaHazirla(IlerlemeKaydi.EnIleri);
        if (GunlukKaydi.Acik)
            BolumHazirlayici.ArkadaHazirla(GunlukBulmaca.Sira(GunlukBulmaca.Gun(System.DateTime.Now)));
    }

    private void OyunuBaslat()
    {
        menu.OyunaGec();
        if (ekran != null && !Gunluk && !meydan.Aktif)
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
        if (ekran != null && bolumSirasi == sira && !bolumBitti && !meydan.Aktif)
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
        meydan = new MeydanAkisi(ekran, titresim);
        meydan.TekrarBasildi += MeydanBaslat;
        meydan.MenuBasildi += MenuyeDon;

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
            ZamaniIlerlet(Time.deltaTime);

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
        bitisKarti.PosterIcin(posterAcildi ? Temalar.Ad(Temalar.Grup(bolumSirasi)) : null);
    }

    private void BastanBasla()
    {
        if (bolumBitti || menu.PencereAcik)
            return;

        titresim.Titret(TitresimTuru.Tik);
        if (meydan.Aktif)
            MeydanYukle();
        else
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
        meydan.Birak();
        bolumSirasi = sira;
        Bolum bolum = BolumListesi.Al(sira);
        TahtayiKur(bolum, Gunluk ? "Günlük" : "Bölüm " + (sira + 1), HazirResim(sira), OgreticiAkisi.GerekliMi(sira));
        if (!Gunluk)
            BolumHazirlayici.ArkadaHazirla(sira + 1);
    }

    private void MeydanBaslat()
    {
        menu.OyunaGec();
        if (ekran == null)
            EkraniKur();
        else
            ekran.Goster();
        meydan.Basla();
        MeydanYukle();
    }

    private void MeydanYukle()
    {
        TahtayiKur(meydan.Bolum, meydan.Baslik, null, false);
        ekran.IpucuGoster(false);
        meydan.Ilerle(0f);
    }

    private void MeydanSonraki()
    {
        if (meydan.Aktif && !meydan.Bitti)
            MeydanYukle();
    }

    private void ZamaniIlerlet(float gecen)
    {
        if (!meydan.Aktif)
            sayac.Ilerle(gecen);
        else if (meydan.Ilerle(gecen))
        {
            bolumBitti = true;
            GirisiAyarla();
        }
    }

    private void TahtayiKur(Bolum bolum, string baslik, Texture2D doku, bool ogretici)
    {
        kutlama.Durdur();
        CancelInvoke(nameof(MeydanSonraki));
        bulmaca = bolum.BulmacaUret();
        var durum = new TahtaDurumu(bulmaca);
        ekran.BolumuHazirla(baslik, YildizHesabi.HedefSure(bulmaca.Sekil.HucreSayisi));
        sayac.Sifirla();
        bitisKarti.Gizle();
        meydan.KartiGizle();

        resim?.Temizle();
        resim = new BolumResmi(doku, bolum);
        sahne = new BolumSahnesi(ekran.Tahta, bulmaca, durum, resim, ogretici, sallanma, titresim);
        hamleler = new HamleIsleyici(bulmaca, durum, sahne, sayac, titresim);
        hamleler.Bitti += BolumBitti;
        girisDalgasi.Oynat(sahne.Izgara.Hucreler, sahne.Sayilar.GirisParcalari());

        bolumBitti = false;
        kutlamaBitti = false;
        kontrol.Kur(sahne.Olcu, bulmaca.Sekil, durum);
        menu.KuralKartiGoster(bolum);
        sahne.Ogretici?.Surdur();
    }

    private Texture2D HazirResim(int sira)
    {
        return sira < bolumResimleri.Length ? bolumResimleri[sira] : null;
    }

    private Texture2D PosterResmi(int grup)
    {
        return grup < posterResimleri.Length ? posterResimleri[grup] : null;
    }

    private void BolumBitti()
    {
        if (meydan.Aktif)
        {
            bolumBitti = true;
            GirisiAyarla();
            meydan.Cozuldu();
            titresim.Titret(TitresimTuru.Bitis);
            Invoke(nameof(MeydanSonraki), MeydanAraSuresi);
            return;
        }

        bitisPuani = sayac.Bitir(bulmaca.Sekil.HucreSayisi);
        eskiRekor = RekorKaydi.Al(bolumSirasi);
        yeniRekor = RekorKaydi.Dene(bolumSirasi, bitisPuani.Toplam);
        bool posterVardi = TemaKaydi.TamamMi(Temalar.Grup(bolumSirasi));
        if (Gunluk)
            GunlukKaydi.Bitir(GunlukBulmaca.SiradanGun(bolumSirasi));
        else
            IlerlemeKaydi.Bitir(bolumSirasi);
        posterAcildi = !Gunluk && !posterVardi && TemaKaydi.TamamMi(Temalar.Grup(bolumSirasi));
        Yildizlar kazanilan = YildizHesabi.Hesapla(bitisPuani.Hatasiz, sayac.Sure, bulmaca.Sekil.HucreSayisi);
        yeniYildizlar = YildizKaydi.Ekle(bolumSirasi, kazanilan);
        sahipYildizlar = YildizKaydi.Al(bolumSirasi);
        bolumBitti = true;
        GirisiAyarla();
        kutlama.Oynat(sahne.BitisResmi, sahne.IsikDalgasi, KutlamaBitti);
    }
}
