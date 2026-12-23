using System.Collections.Generic;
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
    private TahtaDurumu durum;
    private SeriSayaci seri;
    private GizliSayilar gizliler;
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
    private Titresim titresim;
    private int sonAlan;
    private bool sonDogru;
    private bool bolumBitti;
    private AyarlarEkrani ayarlar;
    private YeniKuralKarti kuralKarti;
    private bool kutlamaBitti;
    private Sallanma sallanma;
    private HamleEfektleri efektler;
    private GirisDalgasi girisDalgasi;
    private BolumSayaci sayac;
    private BitisKarti bitisKarti;
    private BitisPuani bitisPuani;
    private int eskiRekor;
    private bool yeniRekor;
    private Yildizlar sahipYildizlar;
    private Yildizlar yeniYildizlar;
    private AlbumEkrani album;
    private BolumSecmeEkrani bolumler;
    private IpucuVerici ipucuVerici;
    private OgreticiAkisi ogretici;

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

        baslangic = new BaslangicEkrani(oynaButonu);
        baslangic.OynaBasildi += OyunuBaslat;
        baslangic.AlbumBasildi += AlbumuAc;
        BolumHazirlayici.ArkadaHazirla(IlerlemeKaydi.EnIleri);
        album = new AlbumEkrani(HazirResim);
        album.BolumSecildi += SecilenBolumuOyna;
        album.Kapandi += PencereKapandi;
        bolumler = new BolumSecmeEkrani();
        bolumler.BolumSecildi += SecilenBolumuOyna;
        bolumler.Kapandi += PencereKapandi;
        baslangic.BolumlerBasildi += bolumler.Ac;
        baslangic.GunlukBasildi += GunlukuOyna;
        BolumHazirlayici.ArkadaHazirla(GunlukBulmaca.Sira(GunlukBulmaca.Gun(System.DateTime.Now)));
    }

    private void OyunuBaslat()
    {
        baslangic.Gizle();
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
            baslangic.Gizle();
            ekran.Goster();
            return;
        }

        SecilenBolumuOyna(sira);
    }

    private void AlbumuAc()
    {
        if (kontrol != null)
            kontrol.enabled = false;
        album.Ac();
    }

    private void PencereKapandi()
    {
        if (kontrol != null && !bolumBitti && !kuralKarti.Acik && !ayarlar.Acik)
            kontrol.enabled = true;
    }

    private void SecilenBolumuOyna(int sira)
    {
        album.Kapat();
        bolumler.Kapat();
        baslangic.Gizle();
        if (ekran == null)
            EkraniKur();
        else
            ekran.Goster();
        BolumuYukle(sira);
    }

    private void EkraniKur()
    {
        ekran = new OyunEkrani(ayarlarIkonu);
        ekran.AyarlarAcildi += AyarlariAc;
        ekran.GeriBasildi += MenuyeDon;
        ekran.BastanBasildi += BastanBasla;
        ekran.IpucuBasildi += IpucuIste;
        sayac = new BolumSayaci(ekran);

        ayarlar = new AyarlarEkrani(titresim);
        ayarlar.Kapandi += AyarlarKapandi;
        kuralKarti = new YeniKuralKarti(titresim);
        kuralKarti.Kapandi += KuralKartiKapandi;
        if (Application.isEditor)
            TitresimGostergesi.Kur(ekran.Tahta.parent, titresim);

        sallanma = ekran.Tahta.gameObject.AddComponent<Sallanma>();
        girisDalgasi = ekran.Tahta.gameObject.AddComponent<GirisDalgasi>();
        kutlama = ekran.Tahta.gameObject.AddComponent<BitisKutlamasi>();
        kutlama.Kur(sallanma, new Konfeti(ekran.Tahta.parent), titresim);
        bitisKarti = BitisKarti.Kur(ekran.Kok, titresim);
        bitisKarti.DevamEdildi += SonrakiBolum;
        bitisKarti.AlbumAcildi += AlbumuAc;

        kontrol = ekran.Tahta.gameObject.AddComponent<TahtaKontrol>();
        kontrol.SecimBasladi += SecimBasladi;
        kontrol.SecimDegisti += SecimiGoster;
        kontrol.SecimKapandi += SecimiGizle;
        kontrol.SecimBitti += Yerlestir;
        kontrol.HucreyeDokunuldu += HucreyeDokun;

    }

    private void Update()
    {
        if (sayac != null && kontrol.enabled && ekran.Gorunur)
            sayac.Ilerle(Time.deltaTime);

        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (album.Acik)
            album.Kapat();
        else if (bolumler.Acik)
            bolumler.Kapat();
        else if (ayarlar != null && ayarlar.Acik)
            ayarlar.Kapat();
        else if (kuralKarti != null && kuralKarti.Acik)
            kuralKarti.Kapat();
        else if (ekran != null && ekran.Gorunur)
            MenuyeDon();
    }

    private void MenuyeDon()
    {
        ekran.Gizle();
        baslangic.Goster();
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

    private void AyarlariAc()
    {
        kontrol.enabled = false;
        ayarlar.Ac();
    }

    private void AyarlarKapandi()
    {
        kontrol.enabled = !bolumBitti;
    }

    private void KuralKartiKapandi()
    {
        kontrol.enabled = !bolumBitti;
    }

    private void BastanBasla()
    {
        if (bolumBitti || ayarlar.Acik || kuralKarti.Acik)
            return;

        titresim.Titret(TitresimTuru.Tik);
        BolumuYukle(bolumSirasi);
    }

    private void IpucuIste()
    {
        if (bolumBitti || !kontrol.enabled)
            return;

        if (!ipucuVerici.Ver())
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
        durum = new TahtaDurumu(bulmaca);
        seri = new SeriSayaci();
        gizliler = new GizliSayilar(bulmaca);
        ekran.BolumuHazirla(Gunluk ? "Günlük" : "Bölüm " + (sira + 1), YildizHesabi.HedefSure(bulmaca.Sekil.HucreSayisi));
        sayac.Sifirla();
        bitisKarti.Gizle();

        resim?.Temizle();
        resim = new BolumResmi(HazirResim(sira), bolum);

        var olcu = new IzgaraOlcusu(ekran.Tahta, bulmaca.Boyut);
        var izgara = new IzgaraCizici(ekran.Tahta, olcu, bulmaca.Sekil);
        dikdortgenCizici = new DikdortgenCizici(ekran.Tahta, olcu, bulmaca, resim);
        ipucuVerici = new IpucuVerici(bulmaca, durum, new IpucuGosterimi(ekran.Tahta, olcu));
        sayiCizici = new SayiCizici(ekran.Tahta, olcu, bulmaca);
        sayiCizici.HalkalariDoldur(gizliler, 0);
        girisDalgasi.Oynat(izgara.Hucreler, sayiCizici.GirisParcalari());
        secimCizici = new SecimCizici(ekran.Tahta, olcu, bulmaca);
        ogretici = OgreticiAkisi.GerekliMi(sira) ? new OgreticiAkisi(ekran.Tahta, olcu, bulmaca, ipucuVerici) : null;
        bitisResmi = new BitisResmi(ekran.Tahta, bulmaca.Sekil, resim);
        isikDalgasi = ArayuzKurucu.Kutu("IsikDalgasi", ekran.Tahta).gameObject.AddComponent<IsikDalgasi>();
        isikDalgasi.Kur(bulmaca.Sekil);
        ArayuzKurucu.Doldur(isikDalgasi.rectTransform);
        efektler = new HamleEfektleri(
            sallanma,
            new ParcacikSacici(ekran.Tahta, olcu, resim),
            new SeriYazisi(ekran.Tahta, olcu),
            titresim);

        bolumBitti = false;
        kutlamaBitti = false;
        kontrol.Kur(olcu, bulmaca.Sekil, durum);
        kontrol.enabled = true;
        if (kuralKarti.Goster(bolum))
            kontrol.enabled = false;
        ogretici?.Surdur();
        if (!Gunluk)
            BolumHazirlayici.ArkadaHazirla(sira + 1);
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

    private void SecimBasladi()
    {
        ogretici?.Duraklat();
        sayac.Baslat();
        sonAlan = 0;
        sonDogru = false;
        if (durum.YanlislariSil())
            TahtayiYenile();
    }

    private void SecimiGoster(Dikdortgen secim)
    {
        secimCizici.Goster(secim);
        AlanTitresimi(secim);
        if (bulmaca.DogruMu(secim))
            sayiCizici.Vurgula(secim);
        else
            sayiCizici.VurguyuKaldir();
    }

    private void AlanTitresimi(Dikdortgen secim)
    {
        bool dogru = bulmaca.DogruMu(secim);
        if (secim.Alan == sonAlan && dogru == sonDogru)
            return;

        sonAlan = secim.Alan;
        sonDogru = dogru;
        titresim.Titret(dogru ? TitresimTuru.Eslesme : TitresimTuru.Tik);
    }

    private void SecimiGizle()
    {
        secimCizici.Gizle();
        sayiCizici.VurguyuKaldir();
        ogretici?.Surdur();
    }

    private void HucreyeDokun(Vector2Int hucre)
    {
        ipucuVerici.Gizle();
        sayac.Baslat();
        if (durum.HucredekiniSil(hucre.x, hucre.y))
        {
            titresim.Titret(TitresimTuru.Tik);
            seri.Sifirla();
            TahtayiYenile();
            return;
        }

        var tekHucre = new Dikdortgen(hucre.x, hucre.y, 1, 1);
        List<Ipucu> hucredekiler = bulmaca.Icindekiler(tekHucre);
        if (hucredekiler.Count == 1 && bulmaca.GizliMi(hucredekiler[0]))
        {
            titresim.Titret(TitresimTuru.Tik);
            sayiCizici.Salla(hucredekiler[0]);
            return;
        }

        if (durum.CizilebilirMi(tekHucre) && bulmaca.DogruMu(tekHucre))
            Yerlestir(tekHucre);
    }

    private void EfektOynat(Dikdortgen yeni)
    {
        DikdortgenGorunumu gorunum = dikdortgenCizici.Gorunum(yeni);
        if (bulmaca.DogruMu(yeni))
        {
            bool seriBuyudu = seri.DogruHamle(bulmaca.Icindekiler(yeni)[0]);
            efektler.Dogru(gorunum, yeni, seri.Seri, seriBuyudu);
            if (seriBuyudu)
                efektler.PuanGoster(yeni, sayac.Dogru(yeni.Alan, seri.Seri));
        }
        else
        {
            seri.Sifirla();
            efektler.Yanlis(gorunum);
            efektler.PuanGoster(yeni, -sayac.Yanlis());
        }
    }

    private void GizlileriIlerlet()
    {
        sayiCizici.HalkalariDoldur(gizliler, seri.ToplamDogru);
        foreach (Ipucu ipucu in gizliler.Ilerle(seri.ToplamDogru))
        {
            sayiCizici.Ac(ipucu);
            efektler.GizliAcildi(ipucu);
        }
        sayiCizici.Yenile(durum.Dikdortgenler);
    }

    private void TumGizlileriAc()
    {
        foreach (Ipucu ipucu in gizliler.Ilerle(int.MaxValue))
            sayiCizici.Ac(ipucu);
        sayiCizici.Yenile(durum.Dikdortgenler);
    }

    private void Yerlestir(Dikdortgen yeni)
    {
        ipucuVerici.Gizle();
        ogretici?.HamleYapildi(yeni);
        durum.Yerlestir(yeni);
        TahtayiYenile();
        EfektOynat(yeni);
        GizlileriIlerlet();

        if (durum.BittiMi())
        {
            TumGizlileriAc();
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
            kontrol.enabled = false;
            kutlama.Oynat(bitisResmi, isikDalgasi, KutlamaBitti);
        }
    }
}
