using System;

public class MeydanAkisi
{
    private readonly OyunEkrani ekran;
    private readonly Titresim titresim;
    private readonly MeydanSonucKarti kart;
    private MeydanOkumasi okuma;

    public event Action TekrarBasildi;
    public event Action MenuBasildi;

    public bool Aktif => okuma != null;
    public bool Bitti => okuma != null && okuma.Bitti;
    public Bolum Bolum => okuma.Bolum;
    public string Baslik => "Bulmaca " + (okuma.Cozulen + 1);

    public MeydanAkisi(OyunEkrani ekran, Titresim titresim)
    {
        this.ekran = ekran;
        this.titresim = titresim;
        kart = new MeydanSonucKarti(ekran.Kok);
        kart.TekrarBasildi += () => TekrarBasildi?.Invoke();
        kart.MenuBasildi += () => MenuBasildi?.Invoke();
    }

    public Bolum Basla()
    {
        okuma = new MeydanOkumasi(Environment.TickCount);
        return okuma.Sonraki();
    }

    public void Birak()
    {
        okuma = null;
        kart.Gizle();
    }

    public void KartiGizle()
    {
        kart.Gizle();
    }

    public bool Ilerle(float gecen)
    {
        okuma.Ilerle(gecen);
        ekran.GeriSayimGoster(okuma.Kalan);
        if (!okuma.Bitti)
            return false;

        bool yeniRekor = MeydanKaydi.Dene(okuma.Cozulen);
        kart.Goster(okuma.Cozulen, MeydanKaydi.EnIyi, yeniRekor);
        titresim.Titret(TitresimTuru.Bitis);
        return true;
    }

    public void Cozuldu()
    {
        okuma.Cozuldu();
        okuma.Sonraki();
    }
}
